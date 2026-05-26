using System;
using Microsoft.EntityFrameworkCore;
using StudentReview.Models.Entities;

namespace StudentReview.Data
{
    public static class AppDbContextSeedData
    {
        public static void ApplySeedData(this ModelBuilder modelBuilder)
        {
            var classIds = new[]
            {
                Guid.Parse("c1c1c1c1-c1c1-c1c1-c1c1-c1c1c1c1c111"),
                Guid.Parse("c1c1c1c1-c1c1-c1c1-c1c1-c1c1c1c1c222")
            };

            var termIds = new[]
            {
                Guid.Parse("d1d1d1d1-d1d1-d1d1-d1d1-d1d1d1d1d111"),
                Guid.Parse("d1d1d1d1-d1d1-d1d1-d1d1-d1d1d1d1d222"),
                Guid.Parse("d1d1d1d1-d1d1-d1d1-d1d1-d1d1d1d1d333")
            };

            var studentIds = new[]
            {
                Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Guid.Parse("22222222-2222-2222-2222-222222222222"),
                Guid.Parse("33333333-3333-3333-3333-333333333333"),
                Guid.Parse("44444444-4444-4444-4444-444444444444"),
                Guid.Parse("55555555-5555-5555-5555-555555555555")
            };

            var subjectIds = new[]
            {
                Guid.Parse("aaaaaaa1-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                Guid.Parse("bbbbbbb2-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                Guid.Parse("ccccccc3-cccc-cccc-cccc-cccccccccccc"),
                Guid.Parse("ddddddd4-dddd-dddd-dddd-dddddddddddd"),
                Guid.Parse("eeeeeee5-eeee-eeee-eeee-eeeeeeeeeeee")
            };

            modelBuilder.Entity<Class>().HasData(
                new { Id = classIds[0], Name = "Grade 10" },
                new { Id = classIds[1], Name = "Grade 11" }
            );

            modelBuilder.Entity<Term>().HasData(
                new { Id = termIds[0], Name = "First Term" },
                new { Id = termIds[1], Name = "Second Term" },
                new { Id = termIds[2], Name = "Final Term" }
            );

            modelBuilder.Entity<Student>().HasData(
                new { Id = studentIds[0], Name = "Aarav Sharma", RollNumber = "S001", ClassId = classIds[0], GuardianName = "Test Gautam" },
                new { Id = studentIds[1], Name = "Bipana Thapa", RollNumber = "S002", ClassId = classIds[0], GuardianName = "Test Gautam" },
                new { Id = studentIds[2], Name = "Chandra Bahadur", RollNumber = "S003", ClassId = classIds[0], GuardianName = "Test Gautam" },
                new { Id = studentIds[3], Name = "Deepa Rai", RollNumber = "S004", ClassId = classIds[0], GuardianName = "Test Gautam" },
                new { Id = studentIds[4], Name = "Elina Joshi", RollNumber = "S005", ClassId = classIds[0], GuardianName = "Test Gautam" }
            );

            modelBuilder.Entity<Subject>().HasData(
                new { Id = subjectIds[0], Code = "MATH-101", Name = "Mathematics", FullMarks = 100m, PassMarks = 40m },
                new { Id = subjectIds[1], Code = "ENG-102", Name = "English", FullMarks = 100m, PassMarks = 40m },
                new { Id = subjectIds[2], Code = "SCI-103", Name = "Science", FullMarks = 100m, PassMarks = 40m },
                new { Id = subjectIds[3], Code = "NEP-104", Name = "Nepali", FullMarks = 100m, PassMarks = 40m },
                new { Id = subjectIds[4], Code = "COMP-105", Name = "Computer Science", FullMarks = 100m, PassMarks = 40m }
            );

            var resultId = Guid.Parse("f9f8f7f6-f5f4-f3f2-f1f0-000000000000");
            modelBuilder.Entity<Result>().HasData(
                new
                {
                    Id = resultId,
                    StudentId = studentIds[0],
                    TermId = termIds[0],
                    ExamType = StudentReview.Models.Enums.ExamType.Regular,
                    TotalMarksObtained = 430m,
                    Percentage = 86.00m,
                    IsPassed = true,
                    Rank = (int?)1,
                    OverallRemarks = "Excellent academic performance throughout the term.",
                    PublishedAt = new DateTimeOffset(2026, 5, 24, 0, 0, 0, TimeSpan.Zero)
                }
            );

            modelBuilder.Entity<ResultSubjectMarks>().HasData(
                new { Id = Guid.Parse("2dc94d6f-35e6-4344-87d2-85e671245ff6"), ResultId = resultId, SubjectId = subjectIds[0], MarksObtained = 90m, IsPassed = true, SubjectRemarks = "Superb execution in advanced problem-solving." },
                new { Id = Guid.Parse("4c50768a-668a-4c83-a5af-16929f0f01bf"), ResultId = resultId, SubjectId = subjectIds[1], MarksObtained = 82m, IsPassed = true, SubjectRemarks = "Strong writing skills and vocabulary." },
                new { Id = Guid.Parse("60bb8815-09cc-485e-a8f5-3c20bf3cf64b"), ResultId = resultId, SubjectId = subjectIds[2], MarksObtained = 88m, IsPassed = true, SubjectRemarks = "Shows a deep understanding of scientific concepts." },
                new { Id = Guid.Parse("6b1fa22d-7891-4c3f-a7b4-c9e918a42ec3"), ResultId = resultId, SubjectId = subjectIds[3], MarksObtained = 80m, IsPassed = true, SubjectRemarks = "Very good expression and grammar." },
                new { Id = Guid.Parse("7557bf8f-c378-4b90-a56d-dd4ce4fe6df1"), ResultId = resultId, SubjectId = subjectIds[4], MarksObtained = 90m, IsPassed = true, SubjectRemarks = "Highly logical programming approach." }
            );
        }
    }
}