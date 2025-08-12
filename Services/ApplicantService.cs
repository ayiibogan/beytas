using AspnetCoreMvcFull.Data;
using AspnetCoreMvcFull.Models.Entities;
using AspnetCoreMvcFull.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace AspnetCoreMvcFull.Services
{
  public class ApplicantService : IApplicantService
  {
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _environment;

    public ApplicantService(ApplicationDbContext context, IWebHostEnvironment environment)
    {
      _context = context;
      _environment = environment;
    }

    public async Task<IEnumerable<ApplicantViewModel>> GetAllAsync()
    {
      return await _context.Applicants
          .Include(a => a.JobApplication)
          .Select(a => new ApplicantViewModel
          {
            Id = a.Id,
            FirstName = a.FirstName,
            LastName = a.LastName,
            IdentityNumber = a.IdentityNumber,
            Email = a.Email,
            PhoneNumber = a.PhoneNumber,
            CvFileName = a.CvFileName,
            CvFilePath = a.CvFilePath,
            Status = a.Status,
            Notes = a.Notes,
            ApplicationDate = a.ApplicationDate,
            StatusUpdateDate = a.StatusUpdateDate,
            JobApplicationId = a.JobApplicationId,
            JobApplicationTitle = a.JobApplication.Title
          })
          .OrderByDescending(a => a.ApplicationDate)
          .ToListAsync();
    }

    public async Task<ApplicantViewModel?> GetByIdAsync(int id)
    {
      var applicant = await _context.Applicants
          .Include(a => a.JobApplication)
          .FirstOrDefaultAsync(a => a.Id == id);

      if (applicant == null) return null;

      return new ApplicantViewModel
      {
        Id = applicant.Id,
        FirstName = applicant.FirstName,
        LastName = applicant.LastName,
        IdentityNumber = applicant.IdentityNumber,
        Email = applicant.Email,
        PhoneNumber = applicant.PhoneNumber,
        CvFileName = applicant.CvFileName,
        CvFilePath = applicant.CvFilePath,
        Status = applicant.Status,
        Notes = applicant.Notes,
        ApplicationDate = applicant.ApplicationDate,
        StatusUpdateDate = applicant.StatusUpdateDate,
        JobApplicationId = applicant.JobApplicationId,
        JobApplicationTitle = applicant.JobApplication.Title
      };
    }

    public async Task<ApplicantViewModel> CreateAsync(ApplicantCreateViewModel model)
    {
      var applicant = new Applicant
      {
        FirstName = model.FirstName,
        LastName = model.LastName,
        IdentityNumber = model.IdentityNumber,
        Email = model.Email,
        PhoneNumber = model.PhoneNumber,
        Notes = model.Notes,
        JobApplicationId = model.JobApplicationId,
        ApplicationDate = DateTime.Now,
        Status = ApplicantStatus.Pending
      };

      if (model.CvFile != null)
      {
        var filePath = await SaveCvFileAsync(model.CvFile);
        applicant.CvFilePath = filePath;
        applicant.CvFileName = model.CvFile.FileName;
      }

      _context.Applicants.Add(applicant);
      await _context.SaveChangesAsync();

      return await GetByIdAsync(applicant.Id) ?? throw new InvalidOperationException();
    }

    public async Task<bool> UpdateStatusAsync(int id, ApplicantStatus status, string? notes = null)
    {
      var applicant = await _context.Applicants.FindAsync(id);
      if (applicant == null) return false;

      applicant.Status = status;
      applicant.StatusUpdateDate = DateTime.Now;

      if (!string.IsNullOrEmpty(notes))
      {
        applicant.Notes = notes;
      }

      await _context.SaveChangesAsync();
      return true;
    }

    public async Task<(IEnumerable<ApplicantViewModel> Items, int TotalCount)> GetFilteredAsync(ApplicantFilterViewModel filter)
    {
      var query = _context.Applicants.Include(a => a.JobApplication).AsQueryable();

      if (filter.JobApplicationId.HasValue)
        query = query.Where(a => a.JobApplicationId == filter.JobApplicationId.Value);

      if (filter.Status.HasValue)
        query = query.Where(a => a.Status == filter.Status.Value);

      if (filter.StartDate.HasValue)
        query = query.Where(a => a.ApplicationDate >= filter.StartDate.Value);

      if (filter.EndDate.HasValue)
        query = query.Where(a => a.ApplicationDate <= filter.EndDate.Value.AddDays(1));

      if (!string.IsNullOrEmpty(filter.SearchTerm))
      {
        var searchTerm = filter.SearchTerm.ToLower();
        query = query.Where(a =>
            a.FirstName.ToLower().Contains(searchTerm) ||
            a.LastName.ToLower().Contains(searchTerm) ||
            a.Email.ToLower().Contains(searchTerm) ||
            a.IdentityNumber.Contains(searchTerm));
      }

      var totalCount = await query.CountAsync();

      var items = await query
          .Select(a => new ApplicantViewModel
          {
            Id = a.Id,
            FirstName = a.FirstName,
            LastName = a.LastName,
            IdentityNumber = a.IdentityNumber,
            Email = a.Email,
            PhoneNumber = a.PhoneNumber,
            CvFileName = a.CvFileName,
            CvFilePath = a.CvFilePath,
            Status = a.Status,
            Notes = a.Notes,
            ApplicationDate = a.ApplicationDate,
            StatusUpdateDate = a.StatusUpdateDate,
            JobApplicationId = a.JobApplicationId,
            JobApplicationTitle = a.JobApplication.Title
          })
          .OrderByDescending(a => a.ApplicationDate)
          .Skip((filter.Page - 1) * filter.PageSize)
          .Take(filter.PageSize)
          .ToListAsync();

      return (items, totalCount);
    }

    public async Task<IEnumerable<ApplicantViewModel>> GetByJobApplicationIdAsync(int jobApplicationId)
    {
      return await _context.Applicants
          .Include(a => a.JobApplication)
          .Where(a => a.JobApplicationId == jobApplicationId)
          .Select(a => new ApplicantViewModel
          {
            Id = a.Id,
            FirstName = a.FirstName,
            LastName = a.LastName,
            IdentityNumber = a.IdentityNumber,
            Email = a.Email,
            PhoneNumber = a.PhoneNumber,
            CvFileName = a.CvFileName,
            CvFilePath = a.CvFilePath,
            Status = a.Status,
            Notes = a.Notes,
            ApplicationDate = a.ApplicationDate,
            StatusUpdateDate = a.StatusUpdateDate,
            JobApplicationId = a.JobApplicationId,
            JobApplicationTitle = a.JobApplication.Title
          })
          .OrderByDescending(a => a.ApplicationDate)
          .ToListAsync();
    }

    public async Task<string> SaveCvFileAsync(IFormFile file)
    {
      var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "cvs");

      if (!Directory.Exists(uploadsFolder))
      {
        Directory.CreateDirectory(uploadsFolder);
      }

      var uniqueFileName = $"{Guid.NewGuid()}_{file.FileName}";
      var filePath = Path.Combine(uploadsFolder, uniqueFileName);

      using (var fileStream = new FileStream(filePath, FileMode.Create))
      {
        await file.CopyToAsync(fileStream);
      }

      return $"uploads/cvs/{uniqueFileName}";
    }
  }
}
