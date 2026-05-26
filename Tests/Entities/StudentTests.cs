using StudentReview.Models.Entities;

namespace StudentReview.Tests.Entities
{
    public class StudentTests
    {
        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public void Constructor_WithInvalidName_ShouldThrowArgumentException(string? invalidName)
        {
            Action act = () => new Student(Guid.NewGuid(), invalidName!, "S001", Guid.NewGuid(), "Test Guardian");

            act.Should().Throw<ArgumentException>()
               .WithMessage("Name cannot be empty.");
        }

        [Fact]
        public void UpdateDetails_WithValidData_ShouldModifyProperties()
        {
            var student = new Student(Guid.NewGuid(), "Old Name", "S001", Guid.NewGuid(), "Old Guardian");
            var newClassId = Guid.NewGuid();

            student.UpdateDetails("New Name", "S002", newClassId, "New Guardian");

            student.Name.Should().Be("New Name");
            student.RollNumber.Should().Be("S002");
            student.ClassId.Should().Be(newClassId);
            student.GuardianName.Should().Be("New Guardian");
        }
    }
}