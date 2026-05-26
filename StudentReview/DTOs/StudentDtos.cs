using System;

namespace StudentReview.DTOs
{
    public record StudentDto(Guid Id, string Name, string RollNumber, Guid ClassId, string ClassName, string GuardianName);
    public record CreateStudentDto(string Name, string RollNumber, Guid ClassId, string GuardianName);
    public record ClassDto(Guid Id, string Name);
}