using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using StudentReview.Controllers;
using StudentReview.DTOs;
using StudentReview.Services;
using StudentReview.ViewModels;
using Moq;
using FluentAssertions;

namespace StudentReview.Tests.Controllers
{
    public class StudentControllerTests
    {
        private readonly Mock<IStudentService> _studentServiceMock;
        private readonly StudentController _controller;

        public StudentControllerTests()
        {
            _studentServiceMock = new Mock<IStudentService>();
            _controller = new StudentController(_studentServiceMock.Object);

            var tempData = new TempDataDictionary(new Microsoft.AspNetCore.Http.DefaultHttpContext(), Mock.Of<ITempDataProvider>());
            _controller.TempData = tempData;
        }

        [Fact]
        public async Task Index_ReturnsAViewResult_WithListOfStudents()
        {
            var mockStudents = new List<StudentDto>
            {
                new StudentDto(Guid.NewGuid(), "John Doe", "001", Guid.NewGuid(), "Grade 10", "John's Guardian"),
                new StudentDto(Guid.NewGuid(), "Jane Doe", "002", Guid.NewGuid(), "Grade 10", "Jane's Guardian")
            };

            var pagedStudents = new PagedList<StudentDto>(mockStudents, 2, 1, 10);
            _studentServiceMock.Setup(service => service.GetPagedStudentsAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>())).ReturnsAsync(pagedStudents);

            var result = await _controller.Index();

            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsAssignableFrom<PagedList<StudentListViewModel>>(viewResult.ViewData.Model);
            model.Items.Should().HaveCount(2);
        }

        [Fact]
        public async Task Create_Post_ValidModel_RedirectsToIndex_And_SavesToDatabase()
        {
            var targetClassId = Guid.NewGuid();
            var newStudentVm = new CreateStudentViewModel
            {
                Name = "Mark Smith",
                RollNumber = "003",
                ClassId = targetClassId,
                GuardianName = "Mark's Guardian" 
            };

            var result = await _controller.Create(newStudentVm);

            var redirectToActionResult = Assert.IsType<RedirectToActionResult>(result);
            redirectToActionResult.ActionName.Should().Be("Index");

            _studentServiceMock.Verify(service => service.CreateStudentAsync(It.Is<CreateStudentDto>(dto =>
                dto.Name == "Mark Smith" &&
                dto.RollNumber == "003" &&
                dto.ClassId == targetClassId &&
                dto.GuardianName == "Mark's Guardian"), It.IsAny<CancellationToken>()), Times.Once);
            _controller.TempData["Success"].Should().NotBeNull();
        }

        [Fact]
        public async Task Create_Post_InvalidModel_ReturnsView()
        {
            _controller.ModelState.AddModelError("Name", "Required");
            var invalidVm = new CreateStudentViewModel();
            _studentServiceMock.Setup(service => service.GetClassesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new List<ClassDto> { new ClassDto(Guid.NewGuid(), "Grade 10") });

            var result = await _controller.Create(invalidVm);

            var viewResult = Assert.IsType<ViewResult>(result);
            viewResult.Model.Should().BeEquivalentTo(invalidVm);
            _studentServiceMock.Verify(service => service.CreateStudentAsync(It.IsAny<CreateStudentDto>(), It.IsAny<CancellationToken>()), Times.Never);
        }
    }
}