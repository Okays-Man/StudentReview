namespace StudentReview.DTOs
{
    public record SubjectDto(Guid Id, string Code, string Name, decimal FullMarks, decimal PassMarks);
    public record CreateSubjectDto(string Code, string Name, decimal FullMarks, decimal PassMarks);
}