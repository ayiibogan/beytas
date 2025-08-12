using AspnetCoreMvcFull.Models.Entities;
using AspnetCoreMvcFull.Models.ViewModels;
using AspnetCoreMvcFull.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AspnetCoreMvcFull.Controllers
{
  [Authorize(Roles = "Admin")]
  public class ApplicantsController : Controller
  {
    private readonly IApplicantService _applicantService;
    private readonly IJobApplicationService _jobApplicationService;

    public ApplicantsController(IApplicantService applicantService, IJobApplicationService jobApplicationService)
    {
      _applicantService = applicantService;
      _jobApplicationService = jobApplicationService;
    }

    public async Task<IActionResult> Index(ApplicantFilterViewModel filter)
    {
      if (filter.Page <= 0) filter.Page = 1;
      if (filter.PageSize <= 0) filter.PageSize = 10;

      var (items, totalCount) = await _applicantService.GetFilteredAsync(filter);
      var jobApplications = await _jobApplicationService.GetAllAsync();

      ViewBag.JobApplications = jobApplications.Select(j => new { Value = j.Id, Text = j.Title });
      ViewBag.CurrentFilter = filter;
      ViewBag.TotalCount = totalCount;
      ViewBag.TotalPages = (int)Math.Ceiling((double)totalCount / filter.PageSize);

      return View(items);
    }

    public async Task<IActionResult> Details(int id)
    {
      var applicant = await _applicantService.GetByIdAsync(id);
      if (applicant == null)
      {
        return NotFound();
      }

      return View(applicant);
    }

    public async Task<IActionResult> Create()
    {
      var jobApplications = await _jobApplicationService.GetActiveAsync();
      ViewBag.JobApplications = jobApplications.Select(j => new { Value = j.Id, Text = j.Title });

      return View(new ApplicantCreateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ApplicantCreateViewModel model)
    {
      // CV dosyası kontrolü
      if (model.CvFile != null)
      {
        var allowedExtensions = new[] { ".pdf", ".doc", ".docx" };
        var fileExtension = Path.GetExtension(model.CvFile.FileName).ToLower();

        if (!allowedExtensions.Contains(fileExtension))
        {
          ModelState.AddModelError("CvFile", "Sadece PDF, DOC ve DOCX dosyaları yüklenebilir.");
        }

        if (model.CvFile.Length > 10 * 1024 * 1024) // 10MB
        {
          ModelState.AddModelError("CvFile", "Dosya boyutu 10MB'ı geçemez.");
        }
      }

      if (!ModelState.IsValid)
      {
        var jobApplications = await _jobApplicationService.GetActiveAsync();
        ViewBag.JobApplications = jobApplications.Select(j => new { Value = j.Id, Text = j.Title });
        return View(model);
      }

      var result = await _applicantService.CreateAsync(model);
      TempData["SuccessMessage"] = "Başvuru başarıyla oluşturuldu.";
      return RedirectToAction(nameof(Details), new { id = result.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, ApplicantStatus status, string? notes = null)
    {
      var result = await _applicantService.UpdateStatusAsync(id, status, notes);
      if (!result)
      {
        return Json(new { success = false, message = "Başvuru bulunamadı." });
      }

      var statusText = status switch
      {
        ApplicantStatus.Pending => "Beklemede",
        ApplicantStatus.Approved => "Onaylandı",
        ApplicantStatus.Rejected => "Reddedildi",
        _ => "Bilinmiyor"
      };

      return Json(new { success = true, message = $"Başvuru durumu '{statusText}' olarak güncellendi." });
    }

    public async Task<IActionResult> DownloadCv(int id)
    {
      var applicant = await _applicantService.GetByIdAsync(id);
      if (applicant == null || string.IsNullOrEmpty(applicant.CvFilePath))
      {
        return NotFound();
      }

      var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", applicant.CvFilePath);
      if (!System.IO.File.Exists(filePath))
      {
        return NotFound();
      }

      var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
      var fileName = applicant.CvFileName ?? "cv.pdf";

      return File(fileBytes, "application/octet-stream", fileName);
    }

    public async Task<IActionResult> ByJobApplication(int jobApplicationId)
    {
      var applicants = await _applicantService.GetByJobApplicationIdAsync(jobApplicationId);
      var jobApplication = await _jobApplicationService.GetByIdAsync(jobApplicationId);

      if (jobApplication == null)
      {
        return NotFound();
      }

      ViewBag.JobApplication = jobApplication;
      return View("Index", applicants);
    }
  }
}
