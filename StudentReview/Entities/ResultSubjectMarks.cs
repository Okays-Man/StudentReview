using System.ComponentModel.DataAnnotations;

namespace StudentReview.Models.Entities
{
    public class ResultSubjectMarks
    {
        public Guid Id { get; private set; }
        public Guid ResultId { get; private set; }
        public Guid SubjectId { get; private set; }
        public decimal MarksObtained { get; private set; }
        public bool IsPassed { get; private set; }
        public string SubjectRemarks { get; private set; } = string.Empty;

        [Timestamp]
        public byte[] RowVersion { get; private set; } = Array.Empty<byte>();
        public virtual Result? Result { get; private set; }
        public virtual Subject? Subject { get; private set; }

        private ResultSubjectMarks() { }

        internal ResultSubjectMarks(Guid id, Guid resultId, Guid subjectId, decimal marksObtained, decimal passMarks, string subjectRemarks)
        {
            Id = id;
            ResultId = resultId;
            SubjectId = subjectId;
            UpdateMarks(marksObtained, passMarks, subjectRemarks);
        }

        internal void UpdateMarks(decimal marksObtained, decimal passMarks, string subjectRemarks)
        {
            MarksObtained = marksObtained;
            IsPassed = marksObtained >= passMarks;
            SubjectRemarks = subjectRemarks;
        }
    }
}