using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using StudentReview.Models.Enums;

namespace StudentReview.ViewModels
{
    public class ResultListViewModel
    {
        public Guid Id { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string ClassName { get; set; } = string.Empty;
        public string TermName { get; set; } = string.Empty;
        public ExamType ExamType { get; set; }
        public decimal TotalMarks { get; set; }
        public decimal Percentage { get; set; }
        public bool IsPassed { get; set; }
        public int? Rank { get; set; }
    }

    public class CreateResultViewModel
    {
        [Required(ErrorMessage = "Student is required.")]
        public Guid StudentId { get; set; }

        [Required(ErrorMessage = "Term selection is required.")]
        public Guid TermId { get; set; }

        [Required(ErrorMessage = "Exam Type is required.")]
        public ExamType ExamType { get; set; } = ExamType.Regular;

        public List<SubjectMarkEntryViewModel> SubjectEntries { get; set; } = new();
        public List<SelectListItem> AvailableStudents { get; set; } = new();
        public List<SelectListItem> AvailableTerms { get; set; } = new();
    }

    public class EditResultViewModel
    {
        public Guid Id { get; set; }
        public string StudentName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Term selection is required.")]
        public Guid TermId { get; set; }

        [Required(ErrorMessage = "Exam Type is required.")]
        public ExamType ExamType { get; set; }

        public List<SubjectMarkEntryViewModel> SubjectEntries { get; set; } = new();
        public List<SelectListItem> AvailableTerms { get; set; } = new();
    }

    public class SubjectMarkEntryViewModel
    {
        public Guid SubjectId { get; set; }
        public string SubjectName { get; set; } = string.Empty;
        public decimal FullMarks { get; set; }

        [Required(ErrorMessage = "Marks obtained must be provided.")]
        [Range(0, 200, ErrorMessage = "Marks obtained must be between 0 and 200.")]
        public decimal MarksObtained { get; set; }
    }
}