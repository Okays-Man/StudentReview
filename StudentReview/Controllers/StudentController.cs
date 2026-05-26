using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using StudentReview.DTOs;
using StudentReview.Services;
using StudentReview.ViewModels;

namespace StudentReview.Controllers
{
    public class StudentController : Controller
    {
        private readonly IStudentService _studentService;

        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int page = 1, CancellationToken cancellationToken = default)
        {
            int pageSize = 10;
            var studentsPaged = await _studentService.GetPagedStudentsAsync(page, pageSize, cancellationToken);

            var mappedItems = studentsPaged.Items.Select(s => new StudentListViewModel
            {
                Id = s.Id,
                Name = s.Name,
                RollNumber = s.RollNumber,
                ClassName = s.ClassName,
                GuardianName = s.GuardianName
            }).ToList();

            var model = new PagedList<StudentListViewModel>(mappedItems, studentsPaged.TotalCount, studentsPaged.PageNumber, studentsPaged.PageSize);
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken cancellationToken = default)
        {
            var classes = await _studentService.GetClassesAsync(cancellationToken);
            var model = new CreateStudentViewModel
            {
                AvailableClasses = classes.Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name
                }).ToList()
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateStudentViewModel model, CancellationToken cancellationToken = default)
        {
            if (!ModelState.IsValid)
            {
                var classes = await _studentService.GetClassesAsync(cancellationToken);
                model.AvailableClasses = classes.Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name
                }).ToList();
                return View(model);
            }

            var dto = new CreateStudentDto(model.Name, model.RollNumber, model.ClassId, model.GuardianName);
            await _studentService.CreateStudentAsync(dto, cancellationToken);

            TempData["Success"] = "Student registered successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid id, CancellationToken cancellationToken = default)
        {
            var student = await _studentService.GetStudentByIdAsync(id, cancellationToken);
            if (student == null) return NotFound();

            var classes = await _studentService.GetClassesAsync(cancellationToken);
            var model = new EditStudentViewModel
            {
                Id = student.Id,
                Name = student.Name,
                RollNumber = student.RollNumber,
                ClassId = student.ClassId,
                GuardianName = student.GuardianName,
                AvailableClasses = classes.Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name
                }).ToList()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, EditStudentViewModel model, CancellationToken cancellationToken = default)
        {
            if (id != model.Id) return BadRequest();
            if (!ModelState.IsValid)
            {
                var classes = await _studentService.GetClassesAsync(cancellationToken);
                model.AvailableClasses = classes.Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name
                }).ToList();
                return View(model);
            }

            var studentDto = new StudentDto(model.Id, model.Name, model.RollNumber, model.ClassId, string.Empty, model.GuardianName);
            try
            {
                await _studentService.UpdateStudentAsync(id, studentDto, cancellationToken);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }

            TempData["Success"] = "Student details updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken = default)
        {
            try
            {
                await _studentService.DeleteStudentAsync(id, cancellationToken);
                TempData["Success"] = "Student deleted successfully!";
            }
            catch (Exception)
            {
                TempData["Error"] = "Cannot delete this student because they have associated records (e.g. Results).";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}