using AspnetCoreMvcFull.Models.ViewModels;
using AspnetCoreMvcFull.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AspnetCoreMvcFull.Controllers
{
  [Authorize(Roles = "Admin")]
  public class JobApplicationsController : Controller
  {
    private readonly IJobApplicationService _jobApplicationService;

    public JobApplicationsController(IJobApplicationService jobApplicationService)
    {
      _jobApplicationService = jobApplicationService;
    }

    public async Task<IActionResult> Index(int page = 1, int pageSize = 10, string? search = null, bool? isActive = null)
    {
      var (items, totalCount) = await _jobApplicationService.GetPaginatedAsync(page, pageSize, search, isActive);

      ViewBag.CurrentPage = page;
      ViewBag.PageSize = pageSize;
      ViewBag.TotalCount = totalCount;
      ViewBag.TotalPages = (int)Math.Ceiling((double)totalCount / pageSize);
      ViewBag.Search = search;
      ViewBag.IsActive = isActive;

      return View(items);
    }

    public async Task<IActionResult> Details(int id)
    {
      var jobApplication = await _jobApplicationService.GetByIdAsync(id);
      if (jobApplication == null)
      {
        return NotFound();
      }

      return View(jobApplication);
    }

    public IActionResult Create()
    {
      var model = new JobApplicationCreateViewModel
      {
        ApplicationDeadline = DateTime.Now.AddMonths(1)
      };
      return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(JobApplicationCreateViewModel model)
    {
      if (!ModelState.IsValid)
      {
        return View(model);
      }

      var result = await _jobApplicationService.CreateAsync(model);
      TempData["SuccessMessage"] = "İş ilanı başarıyla oluşturuldu.";
      return RedirectToAction(nameof(Details), new { id = result.Id });
    }

    public async Task<IActionResult> Edit(int id)
    {
      var jobApplication = await _jobApplicationService.GetByIdAsync(id);
      if (jobApplication == null)
      {
        return NotFound();
      }

      var model = new JobApplicationCreateViewModel
      {
        Title = jobApplication.Title,
        Description = jobApplication.Description,
        ApplicationDeadline = jobApplication.ApplicationDeadline,
        IsActive = jobApplication.IsActive
      };

      return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, JobApplicationCreateViewModel model)
    {
      if (!ModelState.IsValid)
      {
        return View(model);
      }

      var result = await _jobApplicationService.UpdateAsync(id, model);
      if (result == null)
      {
        return NotFound();
      }

      TempData["SuccessMessage"] = "İş ilanı başarıyla güncellendi.";
      return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(int id)
    {
      var result = await _jobApplicationService.ToggleStatusAsync(id);
      if (!result)
      {
        return NotFound();
      }

      TempData["SuccessMessage"] = "İş ilanı durumu başarıyla güncellendi.";
      return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
      var result = await _jobApplicationService.DeleteAsync(id);
      if (!result)
      {
        return NotFound();
      }

      TempData["SuccessMessage"] = "İş ilanı başarıyla silindi.";
      return RedirectToAction(nameof(Index));
    }
  }
}
