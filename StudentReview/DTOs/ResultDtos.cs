using System;
using System.Collections.Generic;
using StudentReview.Models.Enums;

namespace StudentReview.DTOs
{
    public record ResultDto(
        Guid Id,
        string StudentName,
        string ClassName,
        Guid TermId,
        string TermName,
        ExamType ExamType,
        decimal TotalMarksObtained,
        decimal Percentage,
        bool IsPassed,
        int? Rank,
        string OverallRemarks,
        DateTimeOffset PublishedAt,
        List<ResultSubjectMarkDto> Marks
    );

    public record ResultSubjectMarkDto(
        Guid SubjectId,
        string SubjectName,
        decimal MarksObtained,
        decimal FullMarks,
        bool IsPassed,
        string Remarks
    );

    public record RecentResultDto(
        Guid Id,
        string StudentName,
        string ClassName,
        string TermName,
        decimal Percentage,
        bool IsPassed
    );

    public record CreateResultDto(
        Guid StudentId,
        Guid TermId,
        ExamType ExamType,
        List<CreateResultSubjectMarkDto> SubjectMarks
    );

    public record CreateResultSubjectMarkDto(Guid SubjectId, decimal MarksObtained);

    public record EditResultDto(
        Guid TermId,
        ExamType ExamType,
        List<CreateResultSubjectMarkDto> SubjectMarks
    );

    public record TermDto(Guid Id, string Name);
}

