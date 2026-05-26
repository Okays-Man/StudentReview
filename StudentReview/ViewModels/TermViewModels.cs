using System;
using System.ComponentModel.DataAnnotations;

namespace StudentReview.ViewModels
{
    public class TermListViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class CreateTermViewModel
    {
        [Required(ErrorMessage = "Term Name is required.")]
        [StringLength(50, ErrorMessage = "Term Name must be under 50 characters.")]
        public string Name { get; set; } = string.Empty;
    }

    public class EditTermViewModel
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Term Name is required.")]
        [StringLength(50, ErrorMessage = "Term Name must be under 50 characters.")]
        public string Name { get; set; } = string.Empty;
    }
}