using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace StudentReview.Models.Entities
{
    public class Student
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string RollNumber { get; private set; } = string.Empty;
        public Guid ClassId { get; private set; }
        public string GuardianName { get; private set; } = string.Empty;
        public virtual Class? Class { get; private set; }

        [Timestamp]
        public byte[] RowVersion { get; private set; } = Array.Empty<byte>();
        private readonly List<Result> _results = new();
        public virtual IReadOnlyCollection<Result> Results => _results;

        private Student() { }

        public Student(Guid id, string name, string rollNumber, Guid classId, string guardianName)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name cannot be empty.");

            Id = id;
            Name = name;
            RollNumber = rollNumber;
            ClassId = classId;
            GuardianName = guardianName;
        }

        public void UpdateDetails(string name, string rollNumber, Guid classId, string guardianName)
        {
            Name = string.IsNullOrWhiteSpace(name) ? throw new ArgumentException("Name cannot be empty.") : name;
            RollNumber = string.IsNullOrWhiteSpace(rollNumber) ? throw new ArgumentException("RollNumber cannot be empty.") : rollNumber;
            ClassId = classId;
            GuardianName = guardianName;
        }
    }
}