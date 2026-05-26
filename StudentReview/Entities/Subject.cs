using System.ComponentModel.DataAnnotations;

namespace StudentReview.Models.Entities
{
    public class Subject
    {
        public Guid Id { get; private set; }
        public string Code { get; private set; } = string.Empty;
        public string Name { get; private set; } = string.Empty;
        public decimal FullMarks { get; private set; }
        public decimal PassMarks { get; private set; }
        [Timestamp]
        public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

        private readonly List<ResultSubjectMarks> _subjectMarks = new();
        public virtual IReadOnlyCollection<ResultSubjectMarks> SubjectMarks => _subjectMarks;

        private Subject() { }

        public Subject(Guid id, string code, string name, decimal fullMarks, decimal passMarks)
        {
            Id = id;
            Code = code;
            Name = name;
            FullMarks = fullMarks;
            PassMarks = passMarks;
        }

        public void UpdateDetails(string code, string name, decimal fullMarks, decimal passMarks)
        {
            Code = string.IsNullOrWhiteSpace(code) ? throw new ArgumentException("Code cannot be empty.") : code;
            Name = string.IsNullOrWhiteSpace(name) ? throw new ArgumentException("Name cannot be empty.") : name;
            FullMarks = fullMarks;
            PassMarks = passMarks;
        }
    }
}