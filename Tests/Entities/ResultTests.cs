using System;
using System.Collections.Generic;
using StudentReview.Models.Entities;
using StudentReview.Models.Enums;
using Xunit;
using FluentAssertions;

namespace StudentReview.Tests.Entities
{
    public class ResultTests
    {
        [Fact]
        public void Recalculate_Should_Calculate_Percentage_And_PassStatus_Correctly()
        {
            var studentId = Guid.NewGuid();
            var termId = Guid.NewGuid();
            var result = new Result(Guid.NewGuid(), studentId, termId, ExamType.Regular);

            var subject1 = new Subject(Guid.NewGuid(), "MATH", "Mathematics", 100m, 40m);
            var subject2 = new Subject(Guid.NewGuid(), "SCI", "Science", 50m, 20m);

            var subjectsDict = new Dictionary<Guid, Subject>
            {
                { subject1.Id, subject1 },
                { subject2.Id, subject2 }
            };

            result.AddOrUpdateSubjectMark(Guid.NewGuid(), subject1, 80m, "Good");
            result.AddOrUpdateSubjectMark(Guid.NewGuid(), subject2, 45m, "Excellent");

            result.Recalculate(subjectsDict);

            result.TotalMarksObtained.Should().Be(125m);
            result.Percentage.Should().Be(125m / 150m * 100);
            result.IsPassed.Should().BeTrue();
        }

        [Fact]
        public void Recalculate_Should_Set_IsPassed_False_If_Any_Subject_Is_Failed()
        {
            var termId = Guid.NewGuid();
            var result = new Result(Guid.NewGuid(), Guid.NewGuid(), termId, ExamType.Regular);

            var subject1 = new Subject(Guid.NewGuid(), "MATH", "Mathematics", 100m, 40m);
            var subject2 = new Subject(Guid.NewGuid(), "SCI", "Science", 100m, 40m);

            var subjectsDict = new Dictionary<Guid, Subject>
            {
                { subject1.Id, subject1 },
                { subject2.Id, subject2 }
            };

            result.AddOrUpdateSubjectMark(Guid.NewGuid(), subject1, 80m, "Good");
            result.AddOrUpdateSubjectMark(Guid.NewGuid(), subject2, 30m, "Failed Science");

            result.Recalculate(subjectsDict);

            result.IsPassed.Should().BeFalse();
        }
    }
}