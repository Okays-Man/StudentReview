namespace StudentReview.Services
{
    public interface IAIService
    {
        Task<(string OverallRemarks, Dictionary<Guid, string> SubjectRemarks)> GenerateReportCardRemarksAsync(
            string studentName,
            decimal totalObtained,
            decimal totalFull,
            decimal percentage,
            bool isPassed,
            IEnumerable<(Guid SubjectId, string SubjectCode, string SubjectName, decimal Marks, decimal FullMarks, decimal PassMarks)> subjects,
            CancellationToken cancellationToken = default);
    }
}