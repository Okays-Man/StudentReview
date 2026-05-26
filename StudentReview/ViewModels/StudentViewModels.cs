using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace StudentReview.ViewModels
{
    public class StudentListViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string RollNumber { get; set; } = string.Empty;
        public string ClassName { get; set; } = string.Empty;
        public string GuardianName { get; set; } = string.Empty;
    }

    public class EditStudentViewModel
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Student Name is required.")]
        [StringLength(100, ErrorMessage = "Name must be under 100 characters.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Roll Number is required.")]
        [StringLength(20, ErrorMessage = "Roll number cannot exceed 20 characters.")]
        public string RollNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Guardian Name is required.")]
        [StringLength(100, ErrorMessage = "Guardian Name must be under 100 characters.")]
        public string GuardianName { get; set; } = string.Empty;


        [Required(ErrorMessage = "Class selection is required.")]
        public Guid ClassId { get; set; }

        public List<SelectListItem> AvailableClasses { get; set; } = new();
    }

    public class CreateStudentViewModel
    {
        [Required(ErrorMessage = "Student Name is required.")]
        [StringLength(100, ErrorMessage = "Name must be under 100 characters.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Roll Number is required.")]
        [StringLength(20, ErrorMessage = "Roll number cannot exceed 20 characters.")]
        public string RollNumber { get; set; } = string.Empty;
        [Required(ErrorMessage = "Guardian Name is required.")]
        [StringLength(100, ErrorMessage = "Guardian Name must be under 100 characters.")]
        public string GuardianName { get; set; } = string.Empty;


        [Required(ErrorMessage = "Class selection is required.")]
        public Guid ClassId { get; set; }

        public List<SelectListItem> AvailableClasses { get; set; } = new();
    }
}