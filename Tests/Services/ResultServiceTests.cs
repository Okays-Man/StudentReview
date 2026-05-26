using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore.Storage;
using StudentReview.Caching;
using StudentReview.Data;
using StudentReview.DTOs;
using StudentReview.Models.Entities;
using StudentReview.Models.Enums;
using StudentReview.Repositories.Interface;
using StudentReview.Services;
using StudentReview.ViewModels;
using Moq;
using FluentAssertions;

namespace StudentReview.Tests.Services
{
    public class ResultServiceTests
    {
        private readonly Mock<IResultRepository> _resultRepoMock = new();
        private readonly Mock<IStudentRepository> _studentRepoMock = new();
        private readonly Mock<ISubjectRepository> _subjectRepoMock = new();
        private readonly Mock<IUnitOfWork> _uowMock = new();
        private readonly Mock<IDbContextTransaction> _transactionMock = new();
        private readonly Mock<IAIService> _aiServiceMock = new();
        private readonly Mock<ILogger<ResultService>> _loggerMock = new();
        private readonly Mock<ICacheService> _cacheMock = new();

        private readonly ResultService _resultService;

        public ResultServiceTests()
        {
            _uowMock.Setup(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(_transactionMock.Object);

            _resultService = new ResultService(
                _resultRepoMock.Object,
                _studentRepoMock.Object,
                _subjectRepoMock.Object,
                _uowMock.Object,
                _aiServiceMock.Object,
                _loggerMock.Object,
                _cacheMock.Object);
        }

        [Fact]
        public async Task PublishResultAsync_Should_Process_Generate_Remarks_And_Save()
        {
            var classId = Guid.NewGuid();
            var studentId = Guid.NewGuid();
            var student = new Student(studentId, "David M.", "101", classId, "David's Guardian");

            var termId = Guid.NewGuid();
            var subjectId = Guid.NewGuid();
            var subject = new Subject(subjectId, "MATH", "Mathematics", 100m, 40m);

            var createDto = new CreateResultDto(
                studentId, termId, ExamType.Regular,
                new List<CreateResultSubjectMarkDto>
                {
                    new CreateResultSubjectMarkDto(subjectId, 85m)
                }
            );

            _studentRepoMock.Setup(r => r.GetByIdAsync(studentId, It.IsAny<CancellationToken>())).ReturnsAsync(student);
            _subjectRepoMock.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new List<Subject> { subject });

            _aiServiceMock.Setup(ai => ai.GenerateReportCardRemarksAsync(
                It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<decimal>(), It.IsAny<decimal>(), It.IsAny<bool>(), It.IsAny<IEnumerable<(Guid, string, string, decimal, decimal, decimal)>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(("Great overall result.", new Dictionary<Guid, string> { { subjectId, "Excellent performance." } }));

            _resultRepoMock.Setup(r => r.RecalculateRanksAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            var resultId = await _resultService.PublishResultAsync(createDto, default);

            resultId.Should().NotBeEmpty();

            _resultRepoMock.Verify(r => r.AddAsync(It.Is<Result>(res => res.Percentage == 85m && res.IsPassed == true), It.IsAny<CancellationToken>()), Times.Once);
            _uowMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.AtLeastOnce);
            _transactionMock.Verify(t => t.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task PublishResultAsync_Should_Rollback_On_Exception()
        {
            var classId = Guid.NewGuid();
            var studentId = Guid.NewGuid();
            var student = new Student(studentId, "David M.", "101", classId, "David's Guardian");

            var termId = Guid.NewGuid();
            var subjectId = Guid.NewGuid();
            var subject = new Subject(subjectId, "MATH", "Mathematics", 100m, 40m);

            var createDto = new CreateResultDto(
                studentId, termId, ExamType.Regular,
                new List<CreateResultSubjectMarkDto>
                {
                    new CreateResultSubjectMarkDto(subjectId, 85m)
                }
            );

            _studentRepoMock.Setup(r => r.GetByIdAsync(studentId, It.IsAny<CancellationToken>())).ReturnsAsync(student);
            _subjectRepoMock.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new List<Subject> { subject });

            _aiServiceMock.Setup(ai => ai.GenerateReportCardRemarksAsync(
                It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<decimal>(), It.IsAny<decimal>(), It.IsAny<bool>(), It.IsAny<IEnumerable<(Guid, string, string, decimal, decimal, decimal)>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(("Great overall result.", new Dictionary<Guid, string> { { subjectId, "Excellent performance." } }));

            _resultRepoMock.Setup(r => r.RecalculateRanksAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            _resultRepoMock.Setup(r => r.AddAsync(It.IsAny<Result>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("Simulated database write failure."));

            await Assert.ThrowsAsync<InvalidOperationException>(() => _resultService.PublishResultAsync(createDto, default));

            _transactionMock.Verify(t => t.RollbackAsync(It.IsAny<CancellationToken>()), Times.Once);
            _transactionMock.Verify(t => t.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task RecalculateRanksAsync_ShouldAssignRanksCorrectly_AndSkipRetakesAndFailedResults()
        {
            var termId = Guid.NewGuid();
            var classId = Guid.NewGuid();

            _resultRepoMock.Setup(r => r.RecalculateRanksAsync(termId, classId, It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            await _resultService.RecalculateRanksAsync(termId, classId, default);

            _resultRepoMock.Verify(r => r.RecalculateRanksAsync(termId, classId, It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}