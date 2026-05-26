using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace StudentReview.Models.Entities
{
    public class Term
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        [Timestamp]
        public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

        private readonly List<Result> _results = new();
        public virtual IReadOnlyCollection<Result> Results => _results;

        private Term() { }

        public Term(Guid id, string name)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Term name cannot be empty.");
            Id = id;
            Name = name;
        }

        public void UpdateDetails(string name)
        {
            Name = string.IsNullOrWhiteSpace(name) ? throw new ArgumentException("Term name cannot be empty.") : name;
        }
    }
}

