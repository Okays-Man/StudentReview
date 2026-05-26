using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Moq;
using FluentAssertions;
using StudentReview.Caching;
using StudentReview.Data;
using StudentReview.Models.Entities;
using StudentReview.Models.Enums;
using StudentReview.Repositories.Interface;
using StudentReview.Services;
using Xunit;

namespace StudentReview.Tests.Services
{
    public class ResultServiceRankTests
    {
        private readonly Mock<IResultRepository> _resultRepoMock = new();
        private readonly Mock<IStudentRepository> _studentRepoMock = new();
        private readonly Mock<ISubjectRepository> _subjectRepoMock = new();
        private readonly Mock<IUnitOfWork> _uowMock = new();
        private readonly Mock<IAIService> _aiServiceMock = new();
        private readonly Mock<ILogger<ResultService>> _loggerMock = new();
        private readonly Mock<ICacheService> _cacheMock = new();
        private readonly ResultService _resultService;

        public ResultServiceRankTests()
        {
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
        public async Task RecalculateRanksAsync_CallsRepositoryRecalculateRanks()
        {
            var termId = Guid.NewGuid();
            var classId = Guid.NewGuid();

            await _resultService.RecalculateRanksAsync(termId, classId, CancellationToken.None);

            _resultRepoMock.Verify(r => r.RecalculateRanksAsync(termId, classId, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public void EntityResult_UpdateDetails_WithRetakeType_ClearsAcademicRank()
        {
            var result = new Result(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), ExamType.Regular);
            result.SetRank(3);

            result.UpdateDetails(Guid.NewGuid(), ExamType.Retake);

            result.Rank.Should().BeNull();
        }
    }
}