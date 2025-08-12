using AspnetCoreMvcFull.Models.Entities;
using AspnetCoreMvcFull.Models.ViewModels;

namespace AspnetCoreMvcFull.Services
{
  public interface IApplicantService
  {
    Task<IEnumerable<ApplicantViewModel>> GetAllAsync();
    Task<ApplicantViewModel?> GetByIdAsync(int id);
    Task<ApplicantViewModel> CreateAsync(ApplicantCreateViewModel model);
    Task<bool> UpdateStatusAsync(int id, ApplicantStatus status, string? notes = null);
    Task<(IEnumerable<ApplicantViewModel> Items, int TotalCount)> GetFilteredAsync(ApplicantFilterViewModel filter);
    Task<IEnumerable<ApplicantViewModel>> GetByJobApplicationIdAsync(int jobApplicationId);
    Task<string> SaveCvFileAsync(IFormFile file);
  }
}
