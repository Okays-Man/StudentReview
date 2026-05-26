using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using StudentReview.Services;
using StudentReview.ViewModels;

namespace StudentReview.Controllers
{
    public class ClassController : Controller
    {
        private readonly IClassService _classService;

        public ClassController(IClassService classService)
        {
            _classService = classService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int page = 1, CancellationToken cancellationToken = default)
        {
            int pageSize = 10;
            var classesPaged = await _classService.GetPagedClassesAsync(page, pageSize, cancellationToken);

            var mappedItems = classesPaged.Items.Select(c => new ClassListViewModel
            {
                Id = c.Id,
                Name = c.Name
            }).ToList();

            var model = new PagedList<ClassListViewModel>(mappedItems, classesPaged.TotalCount, classesPaged.PageNumber, classesPaged.PageSize);
            return View(model);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new CreateClassViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateClassViewModel model, CancellationToken cancellationToken = default)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            await _classService.CreateClassAsync(model.Name, cancellationToken);

            TempData["Success"] = "Class / Grade created successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid id, CancellationToken cancellationToken = default)
        {
            var dto = await _classService.GetClassByIdAsync(id, cancellationToken);
            if (dto == null) return NotFound();

            var model = new EditClassViewModel
            {
                Id = dto.Id,
                Name = dto.Name
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, EditClassViewModel model, CancellationToken cancellationToken = default)
        {
            if (id != model.Id) return BadRequest();

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                await _classService.UpdateClassAsync(id, model.Name, cancellationToken);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }

            TempData["Success"] = "Class details updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken = default)
        {
            try
            {
                await _classService.DeleteClassAsync(id, cancellationToken);
                TempData["Success"] = "Class deleted successfully!";
            }
            catch (Exception)
            {
                TempData["Error"] = "Cannot delete this class because it is being used by other records (e.g. Students).";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}