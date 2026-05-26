using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using StudentReview.DTOs;
using StudentReview.Services;
using StudentReview.ViewModels;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace StudentReview.Controllers
{
    public class ResultController : Controller
    {
        private readonly IResultService _resultService;
        private readonly IStudentService _studentService;
        private readonly ISubjectService _subjectService;

        public ResultController(
            IResultService resultService,
            IStudentService studentService,
            ISubjectService subjectService)
        {
            _resultService = resultService;
            _studentService = studentService;
            _subjectService = subjectService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(Guid? termId, Guid? classId, int page = 1, CancellationToken cancellationToken = default)
        {
            var terms = await _resultService.GetTermsAsync(cancellationToken);
            var classes = await _resultService.GetClassesAsync(cancellationToken);

            var selectedTermId = termId ?? terms.FirstOrDefault()?.Id ?? Guid.Empty;
            var selectedClassId = classId ?? classes.FirstOrDefault()?.Id ?? Guid.Empty;

            int pageSize = 10;
            var resultsPaged = await _resultService.GetResultsByTermAndClassPagedAsync(selectedTermId, selectedClassId, page, pageSize, cancellationToken);

            ViewData["Terms"] = terms;
            ViewData["Classes"] = classes;
            ViewData["SelectedTermId"] = selectedTermId;
            ViewData["SelectedClassId"] = selectedClassId;

            return View(resultsPaged);
        }

        [HttpGet]
        public async Task<IActionResult> Details(Guid id, CancellationToken cancellationToken = default)
        {
            var result = await _resultService.GetResultByIdAsync(id, cancellationToken);
            if (result == null) return NotFound();
            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken cancellationToken = default)
        {
            var students = await _studentService.GetAllStudentsAsync(cancellationToken);
            var subjects = await _subjectService.GetAllSubjectsAsync(cancellationToken);
            var terms = await _resultService.GetTermsAsync(cancellationToken);

            var viewModel = new CreateResultViewModel
            {
                AvailableStudents = students.Select(s => new SelectListItem
                {
                    Value = s.Id.ToString(),
                    Text = $"{s.Name} ({s.ClassName} - Roll: {s.RollNumber})"
                }).ToList(),

                AvailableTerms = terms.Select(t => new SelectListItem
                {
                    Value = t.Id.ToString(),
                    Text = t.Name
                }).ToList(),

                SubjectEntries = subjects.Select(sub => new SubjectMarkEntryViewModel
                {
                    SubjectId = sub.Id,
                    SubjectName = sub.Name,
                    FullMarks = sub.FullMarks
                }).ToList()
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateResultViewModel model, CancellationToken cancellationToken = default)
        {
            if (!ModelState.IsValid)
            {
                var students = await _studentService.GetAllStudentsAsync(cancellationToken);
                var terms = await _resultService.GetTermsAsync(cancellationToken);

                model.AvailableStudents = students.Select(s => new SelectListItem
                {
                    Value = s.Id.ToString(),
                    Text = $"{s.Name} ({s.ClassName})"
                }).ToList();

                model.AvailableTerms = terms.Select(t => new SelectListItem
                {
                    Value = t.Id.ToString(),
                    Text = t.Name
                }).ToList();

                return View(model);
            }

            var dto = new CreateResultDto(
                model.StudentId,
                model.TermId,
                model.ExamType,
                model.SubjectEntries.Select(se => new CreateResultSubjectMarkDto(se.SubjectId, se.MarksObtained)).ToList()
            );

            try
            {
                var resultId = await _resultService.PublishResultAsync(dto, cancellationToken);
                TempData["Success"] = "Result published & class ranks recalculated successfully!";
                return RedirectToAction(nameof(Details), new { id = resultId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Failed to generate results: {ex.Message}");
                var students = await _studentService.GetAllStudentsAsync(cancellationToken);
                var terms = await _resultService.GetTermsAsync(cancellationToken);

                model.AvailableStudents = students.Select(s => new SelectListItem
                {
                    Value = s.Id.ToString(),
                    Text = $"{s.Name} ({s.ClassName})"
                }).ToList();

                model.AvailableTerms = terms.Select(t => new SelectListItem
                {
                    Value = t.Id.ToString(),
                    Text = t.Name
                }).ToList();

                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid id, CancellationToken cancellationToken = default)
        {
            var result = await _resultService.GetResultByIdAsync(id, cancellationToken);
            if (result == null) return NotFound();

            var terms = await _resultService.GetTermsAsync(cancellationToken);

            var model = new EditResultViewModel
            {
                Id = result.Id,
                StudentName = result.StudentName,
                TermId = result.TermId,
                ExamType = result.ExamType,
                AvailableTerms = terms.Select(t => new SelectListItem
                {
                    Value = t.Id.ToString(),
                    Text = t.Name
                }).ToList(),
                SubjectEntries = result.Marks.Select(m => new SubjectMarkEntryViewModel
                {
                    SubjectId = m.SubjectId,
                    SubjectName = m.SubjectName,
                    FullMarks = m.FullMarks,
                    MarksObtained = m.MarksObtained
                }).ToList()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, EditResultViewModel model, CancellationToken cancellationToken = default)
        {
            if (id != model.Id) return BadRequest();

            if (!ModelState.IsValid)
            {
                var terms = await _resultService.GetTermsAsync(cancellationToken);
                model.AvailableTerms = terms.Select(t => new SelectListItem
                {
                    Value = t.Id.ToString(),
                    Text = t.Name
                }).ToList();
                return View(model);
            }

            var dto = new EditResultDto(
                model.TermId,
                model.ExamType,
                model.SubjectEntries.Select(se => new CreateResultSubjectMarkDto(se.SubjectId, se.MarksObtained)).ToList()
            );

            try
            {
                await _resultService.UpdateResultAsync(id, dto, cancellationToken);
                TempData["Success"] = "Result Marks updated and Ranks adjusted!";
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Failed to update results: {ex.Message}");
                var terms = await _resultService.GetTermsAsync(cancellationToken);
                model.AvailableTerms = terms.Select(t => new SelectListItem
                {
                    Value = t.Id.ToString(),
                    Text = t.Name
                }).ToList();
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id, Guid termId, Guid classId, CancellationToken cancellationToken = default)
        {
            try
            {
                await _resultService.DeleteResultAsync(id, cancellationToken);
                TempData["Success"] = "Result deleted and class ranks recalculated successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Failed to delete result: {ex.Message}";
            }
            return RedirectToAction(nameof(Index), new { termId, classId });
        }
    }
}