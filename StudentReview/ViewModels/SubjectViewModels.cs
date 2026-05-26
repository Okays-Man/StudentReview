using System.ComponentModel.DataAnnotations;

namespace StudentReview.ViewModels
{
    public class SubjectListViewModel
    {
        public Guid Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal FullMarks { get; set; }
        public decimal PassMarks { get; set; }
    }
    public class EditSubjectViewModel
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Subject Code is required.")]
        public string Code { get; set; } = string.Empty;

        [Required(ErrorMessage = "Subject Name is required.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Full Marks value is required.")]
        [Range(10, 200)]
        public decimal FullMarks { get; set; } = 100;

        [Required(ErrorMessage = "Pass Marks value is required.")]
        [Range(5, 100)]
        public decimal PassMarks { get; set; } = 40;
    }
    public class CreateSubjectViewModel
    {
        [Required(ErrorMessage = "Subject Code is required.")]
        public string Code { get; set; } = string.Empty;

        [Required(ErrorMessage = "Subject Name is required.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Full Marks value is required.")]
        [Range(10, 200, ErrorMessage = "Full marks should range between 10 and 200.")]
        public decimal FullMarks { get; set; } = 100;

        [Required(ErrorMessage = "Pass Marks value is required.")]
        [Range(5, 100, ErrorMessage = "Pass marks should range between 5 and 100.")]
        public decimal PassMarks { get; set; } = 40;
    }
}