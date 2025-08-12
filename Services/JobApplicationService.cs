using AspnetCoreMvcFull.Data;
using AspnetCoreMvcFull.Models.Entities;
using AspnetCoreMvcFull.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace AspnetCoreMvcFull.Services
{
  public class JobApplicationService : IJobApplicationService
  {
    private readonly ApplicationDbContext _context;

    public JobApplicationService(ApplicationDbContext context)
    {
      _context = context;
    }

    public async Task<IEnumerable<JobApplicationViewModel>> GetAllAsync()
    {
      return await _context.JobApplications
          .Include(j => j.Applicants)
          .Select(j => new JobApplicationViewModel
          {
            Id = j.Id,
            Title = j.Title,
            Description = j.Description,
            ApplicationDeadline = j.ApplicationDeadline,
            IsActive = j.IsActive,
            CreatedDate = j.CreatedDate,
            TotalApplications = j.Applicants.Count,
            PendingApplications = j.Applicants.Count(a => a.Status == ApplicantStatus.Pending),
            ApprovedApplications = j.Applicants.Count(a => a.Status == ApplicantStatus.Approved)
          })
          .OrderByDescending(j => j.CreatedDate)
          .ToListAsync();
    }

    public async Task<JobApplicationViewModel?> GetByIdAsync(int id)
    {
      var jobApp = await _context.JobApplications
          .Include(j => j.Applicants)
          .FirstOrDefaultAsync(j => j.Id == id);

      if (jobApp == null) return null;

      return new JobApplicationViewModel
      {
        Id = jobApp.Id,
        Title = jobApp.Title,
        Description = jobApp.Description,
        ApplicationDeadline = jobApp.ApplicationDeadline,
        IsActive = jobApp.IsActive,
        CreatedDate = jobApp.CreatedDate,
        TotalApplications = jobApp.Applicants.Count,
        PendingApplications = jobApp.Applicants.Count(a => a.Status == ApplicantStatus.Pending),
        ApprovedApplications = jobApp.Applicants.Count(a => a.Status == ApplicantStatus.Approved)
      };
    }

    public async Task<JobApplicationViewModel> CreateAsync(JobApplicationCreateViewModel model)
    {
      var jobApp = new JobApplication
      {
        Title = model.Title,
        Description = model.Description,
        ApplicationDeadline = model.ApplicationDeadline,
        IsActive = model.IsActive,
        CreatedDate = DateTime.Now
      };

      _context.JobApplications.Add(jobApp);
      await _context.SaveChangesAsync();

      return new JobApplicationViewModel
      {
        Id = jobApp.Id,
        Title = jobApp.Title,
        Description = jobApp.Description,
        ApplicationDeadline = jobApp.ApplicationDeadline,
        IsActive = jobApp.IsActive,
        CreatedDate = jobApp.CreatedDate,
        TotalApplications = 0,
        PendingApplications = 0,
        ApprovedApplications = 0
      };
    }

    public async Task<JobApplicationViewModel?> UpdateAsync(int id, JobApplicationCreateViewModel model)
    {
      var jobApp = await _context.JobApplications.FindAsync(id);
      if (jobApp == null) return null;

      jobApp.Title = model.Title;
      jobApp.Description = model.Description;
      jobApp.ApplicationDeadline = model.ApplicationDeadline;
      jobApp.IsActive = model.IsActive;
      jobApp.UpdatedDate = DateTime.Now;

      await _context.SaveChangesAsync();
      return await GetByIdAsync(id);
    }

    public async Task<bool> DeleteAsync(int id)
    {
      var jobApp = await _context.JobApplications.FindAsync(id);
      if (jobApp == null) return false;

      _context.JobApplications.Remove(jobApp);
      await _context.SaveChangesAsync();
      return true;
    }

    public async Task<bool> ToggleStatusAsync(int id)
    {
      var jobApp = await _context.JobApplications.FindAsync(id);
      if (jobApp == null) return false;

      jobApp.IsActive = !jobApp.IsActive;
      jobApp.UpdatedDate = DateTime.Now;
      await _context.SaveChangesAsync();
      return true;
    }

    public async Task<IEnumerable<JobApplicationViewModel>> GetActiveAsync()
    {
      return await _context.JobApplications
          .Where(j => j.IsActive && j.ApplicationDeadline > DateTime.Now)
          .Select(j => new JobApplicationViewModel
          {
            Id = j.Id,
            Title = j.Title,
            Description = j.Description,
            ApplicationDeadline = j.ApplicationDeadline,
            IsActive = j.IsActive,
            CreatedDate = j.CreatedDate
          })
          .OrderByDescending(j => j.CreatedDate)
          .ToListAsync();
    }

    public async Task<(IEnumerable<JobApplicationViewModel> Items, int TotalCount)> GetPaginatedAsync(
        int page, int pageSize, string? searchTerm = null, bool? isActive = null)
    {
      var query = _context.JobApplications.Include(j => j.Applicants).AsQueryable();

      if (!string.IsNullOrEmpty(searchTerm))
      {
        query = query.Where(j => j.Title.Contains(searchTerm) || j.Description.Contains(searchTerm));
      }

      if (isActive.HasValue)
      {
        query = query.Where(j => j.IsActive == isActive.Value);
      }

      var totalCount = await query.CountAsync();

      var items = await query
          .Select(j => new JobApplicationViewModel
          {
            Id = j.Id,
            Title = j.Title,
            Description = j.Description,
            ApplicationDeadline = j.ApplicationDeadline,
            IsActive = j.IsActive,
            CreatedDate = j.CreatedDate,
            TotalApplications = j.Applicants.Count,
            PendingApplications = j.Applicants.Count(a => a.Status == ApplicantStatus.Pending),
            ApprovedApplications = j.Applicants.Count(a => a.Status == ApplicantStatus.Approved)
          })
          .OrderByDescending(j => j.CreatedDate)
          .Skip((page - 1) * pageSize)
          .Take(pageSize)
          .ToListAsync();

      return (items, totalCount);
    }
  }
}
