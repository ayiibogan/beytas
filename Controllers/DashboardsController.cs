using AspnetCoreMvcFull.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AspnetCoreMvcFull.Controllers
{
  [Authorize(Roles = "Admin")]
  public class DashboardsController : Controller
  {
    private readonly IJobApplicationService _jobApplicationService;
    private readonly IApplicantService _applicantService;

    public DashboardsController(IJobApplicationService jobApplicationService, IApplicantService applicantService)
    {
      _jobApplicationService = jobApplicationService;
      _applicantService = applicantService;
    }

    public async Task<IActionResult> Index()
    {
      var jobApplications = await _jobApplicationService.GetAllAsync();
      var applicants = await _applicantService.GetAllAsync();

      var dashboardData = new
      {
        TotalJobApplications = jobApplications.Count(),
        ActiveJobApplications = jobApplications.Count(j => j.IsActive),
        TotalApplicants = applicants.Count(),
        PendingApplicants = applicants.Count(a => a.Status == AspnetCoreMvcFull.Models.Entities.ApplicantStatus.Pending),
        ApprovedApplicants = applicants.Count(a => a.Status == AspnetCoreMvcFull.Models.Entities.ApplicantStatus.Approved),
        RejectedApplicants = applicants.Count(a => a.Status == AspnetCoreMvcFull.Models.Entities.ApplicantStatus.Rejected),
        RecentJobApplications = jobApplications.Take(5),
        RecentApplicants = applicants.Take(10)
      };

      return View(dashboardData);
    }
  }
}
