using AspnetCoreMvcFull.Models.ViewModels;

namespace AspnetCoreMvcFull.Services
{
  public interface IJobApplicationService
  {
    Task<IEnumerable<JobApplicationViewModel>> GetAllAsync();
    Task<JobApplicationViewModel?> GetByIdAsync(int id);
    Task<JobApplicationViewModel> CreateAsync(JobApplicationCreateViewModel model);
    Task<JobApplicationViewModel?> UpdateAsync(int id, JobApplicationCreateViewModel model);
    Task<bool> DeleteAsync(int id);
    Task<bool> ToggleStatusAsync(int id);
    Task<IEnumerable<JobApplicationViewModel>> GetActiveAsync();
    Task<(IEnumerable<JobApplicationViewModel> Items, int TotalCount)> GetPaginatedAsync(
        int page, int pageSize, string? searchTerm = null, bool? isActive = null);
  }
}
