using StudentReview.Models.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace StudentReview.Models.Entities
{
    public class Result
    {
        public Guid Id { get; private set; }
        public Guid StudentId { get; private set; }
        public Guid TermId { get; private set; }
        public ExamType ExamType { get; private set; } = ExamType.Regular;
        public decimal TotalMarksObtained { get; private set; }
        public decimal Percentage { get; private set; }
        public bool IsPassed { get; private set; }
        public int? Rank { get; private set; }
        public string OverallRemarks { get; private set; } = string.Empty;
        [Timestamp]
        public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

        public DateTimeOffset PublishedAt { get; private set; }

        public virtual Student? Student { get; private set; }
        public virtual Term? Term { get; private set; }

        private readonly List<ResultSubjectMarks> _subjectMarks = new();
        public virtual IReadOnlyCollection<ResultSubjectMarks> SubjectMarks => _subjectMarks;

        private Result() { }

        public Result(Guid id, Guid studentId, Guid termId, ExamType examType)
        {
            Id = id;
            StudentId = studentId;
            TermId = termId;
            ExamType = examType;
            PublishedAt = DateTimeOffset.UtcNow;
        }

        public void AddOrUpdateSubjectMark(Guid markId, Subject subject, decimal marksObtained, string subjectRemarks)
        {
            if (subject == null) throw new ArgumentNullException(nameof(subject));

            var existingMark = _subjectMarks.FirstOrDefault(sm => sm.SubjectId == subject.Id);
            if (existingMark != null)
            {
                existingMark.UpdateMarks(marksObtained, subject.PassMarks, subjectRemarks);
            }
            else
            {
                _subjectMarks.Add(new ResultSubjectMarks(markId, Id, subject.Id, marksObtained, subject.PassMarks, subjectRemarks));
            }
        }

        public void Recalculate(IReadOnlyDictionary<Guid, Subject> subjectsDict)
        {
            decimal totalObtained = 0;
            decimal totalFull = 0;
            bool overallPass = true;

            foreach (var mark in _subjectMarks)
            {
                var subject = subjectsDict[mark.SubjectId];
                totalObtained += mark.MarksObtained;
                totalFull += subject.FullMarks;

                if (!mark.IsPassed) overallPass = false;
            }

            TotalMarksObtained = totalObtained;
            Percentage = totalFull > 0 ? (totalObtained / totalFull) * 100 : 0;
            IsPassed = overallPass;
        }

        public void UpdateDetails(Guid termId, ExamType examType)
        {
            TermId = termId;
            ExamType = examType;
            if (ExamType == ExamType.Retake)
            {
                Rank = null;
            }
        }

        public void SetOverallRemarks(string remarks)
        {
            OverallRemarks = remarks;
        }

        public void SetRank(int? rank)
        {
            if (ExamType == ExamType.Retake && rank.HasValue) return;
            Rank = rank;
        }
    }
}

