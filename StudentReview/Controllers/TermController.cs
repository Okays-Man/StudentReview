using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using StudentReview.Services;
using StudentReview.ViewModels;

namespace StudentReview.Controllers
{
    public class TermController : Controller
    {
        private readonly ITermService _termService;

        public TermController(ITermService termService)
        {
            _termService = termService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int page = 1, CancellationToken cancellationToken = default)
        {
            int pageSize = 10;
            var termsPaged = await _termService.GetPagedTermsAsync(page, pageSize, cancellationToken);

            var mappedItems = termsPaged.Items.Select(t => new TermListViewModel
            {
                Id = t.Id,
                Name = t.Name
            }).ToList();

            var model = new PagedList<TermListViewModel>(mappedItems, termsPaged.TotalCount, termsPaged.PageNumber, termsPaged.PageSize);
            return View(model);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new CreateTermViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTermViewModel model, CancellationToken cancellationToken = default)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            await _termService.CreateTermAsync(model.Name, cancellationToken);

            TempData["Success"] = "Academic Term created successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid id, CancellationToken cancellationToken = default)
        {
            var dto = await _termService.GetTermByIdAsync(id, cancellationToken);
            if (dto == null) return NotFound();

            var model = new EditTermViewModel
            {
                Id = dto.Id,
                Name = dto.Name
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, EditTermViewModel model, CancellationToken cancellationToken = default)
        {
            if (id != model.Id) return BadRequest();

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                await _termService.UpdateTermAsync(id, model.Name, cancellationToken);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }

            TempData["Success"] = "Academic Term details updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken = default)
        {
            try
            {
                await _termService.DeleteTermAsync(id, cancellationToken);
                TempData["Success"] = "Academic Term deleted successfully!";
            }
            catch (Exception)
            {
                TempData["Error"] = "Cannot delete this term because it is being used by other records (e.g. Results).";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}