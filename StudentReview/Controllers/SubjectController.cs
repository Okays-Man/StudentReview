using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using StudentReview.DTOs;
using StudentReview.Services;
using StudentReview.ViewModels;

namespace StudentReview.Controllers
{
    public class SubjectController : Controller
    {
        private readonly ISubjectService _subjectService;

        public SubjectController(ISubjectService subjectService)
        {
            _subjectService = subjectService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int page = 1, CancellationToken cancellationToken = default)
        {
            int pageSize = 10;
            var subjectsPaged = await _subjectService.GetPagedSubjectsAsync(page, pageSize, cancellationToken);

            var mappedItems = subjectsPaged.Items.Select(s => new SubjectListViewModel
            {
                Id = s.Id,
                Code = s.Code,
                Name = s.Name,
                FullMarks = s.FullMarks,
                PassMarks = s.PassMarks
            }).ToList();

            var model = new PagedList<SubjectListViewModel>(mappedItems, subjectsPaged.TotalCount, subjectsPaged.PageNumber, subjectsPaged.PageSize);
            return View(model);
        }

        [HttpGet]
        public IActionResult Create() => View(new CreateSubjectViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateSubjectViewModel model, CancellationToken cancellationToken = default)
        {
            if (!ModelState.IsValid) return View(model);

            var dto = new CreateSubjectDto(model.Code, model.Name, model.FullMarks, model.PassMarks);
            await _subjectService.CreateSubjectAsync(dto, cancellationToken);

            TempData["Success"] = "Subject created successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid id, CancellationToken cancellationToken = default)
        {
            var subject = await _subjectService.GetSubjectByIdAsync(id, cancellationToken);
            if (subject == null) return NotFound();

            var model = new EditSubjectViewModel
            {
                Id = subject.Id,
                Code = subject.Code,
                Name = subject.Name,
                FullMarks = subject.FullMarks,
                PassMarks = subject.PassMarks
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, EditSubjectViewModel model, CancellationToken cancellationToken = default)
        {
            if (id != model.Id) return BadRequest();
            if (!ModelState.IsValid) return View(model);

            var dto = new SubjectDto(model.Id, model.Code, model.Name, model.FullMarks, model.PassMarks);
            try
            {
                await _subjectService.UpdateSubjectAsync(id, dto, cancellationToken);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }

            TempData["Success"] = "Subject details updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken = default)
        {
            try
            {
                await _subjectService.DeleteSubjectAsync(id, cancellationToken);
                TempData["Success"] = "Subject deleted successfully!";
            }
            catch (Exception)
            {
                TempData["Error"] = "Cannot delete this subject because it is being used by other records (e.g. Results).";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}