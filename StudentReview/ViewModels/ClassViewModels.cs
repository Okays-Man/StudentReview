using System;
using System.ComponentModel.DataAnnotations;

namespace StudentReview.ViewModels
{
    public class ClassListViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class CreateClassViewModel
    {
        [Required(ErrorMessage = "Class Name is required.")]
        [StringLength(50, ErrorMessage = "Class Name must be under 50 characters.")]
        public string Name { get; set; } = string.Empty;
    }

    public class EditClassViewModel
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Class Name is required.")]
        [StringLength(50, ErrorMessage = "Class Name must be under 50 characters.")]
        public string Name { get; set; } = string.Empty;
    }
}