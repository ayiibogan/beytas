using AspnetCoreMvcFull.Models.ViewModels;
using AspnetCoreMvcFull.Services;
using Microsoft.AspNetCore.Mvc;

namespace AspnetCoreMvcFull.Controllers
{
  public class PublicController : Controller
  {
    private readonly IJobApplicationService _jobApplicationService;
    private readonly IApplicantService _applicantService;

    public PublicController(IJobApplicationService jobApplicationService, IApplicantService applicantService)
    {
      _jobApplicationService = jobApplicationService;
      _applicantService = applicantService;
    }

    [HttpGet]
    public async Task<IActionResult> Apply()
    {
      var activeJobs = await _jobApplicationService.GetActiveAsync();
      ViewBag.JobApplications = activeJobs.Select(j => new { Value = j.Id, Text = j.Title });

      return View(new ApplicantCreateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Apply(ApplicantCreateViewModel model)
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
        var activeJobs = await _jobApplicationService.GetActiveAsync();
        ViewBag.JobApplications = activeJobs.Select(j => new { Value = j.Id, Text = j.Title });
        return View(model);
      }

      try
      {
        var result = await _applicantService.CreateAsync(model);
        TempData["SuccessMessage"] = "Başvurunuz başarıyla alındı. En kısa sürede size dönüş yapılacaktır.";
        return RedirectToAction(nameof(Success));
      }
      catch (Exception)
      {
        TempData["ErrorMessage"] = "Başvuru gönderilirken bir hata oluştu. Lütfen tekrar deneyiniz.";
        var activeJobs = await _jobApplicationService.GetActiveAsync();
        ViewBag.JobApplications = activeJobs.Select(j => new { Value = j.Id, Text = j.Title });
        return View(model);
      }
    }

    [HttpGet]
    public IActionResult Success()
    {
      return View();
    }

    [HttpGet]
    public async Task<IActionResult> Jobs()
    {
      var activeJobs = await _jobApplicationService.GetActiveAsync();
      return View(activeJobs);
    }
  }
}
