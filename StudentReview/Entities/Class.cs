using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace StudentReview.Models.Entities
{
    public class Class
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; } = string.Empty;

        private readonly List<Student> _students = new();
        [Timestamp]
        public byte[] RowVersion { get; private set; } = Array.Empty<byte>();
        public virtual IReadOnlyCollection<Student> Students => _students;

        private Class() { }

        public Class(Guid id, string name)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Class name cannot be empty.");
            Id = id;
            Name = name;
        }

        public void UpdateDetails(string name)
        {
            Name = string.IsNullOrWhiteSpace(name) ? throw new ArgumentException("Class name cannot be empty.") : name;
        }
    }
}