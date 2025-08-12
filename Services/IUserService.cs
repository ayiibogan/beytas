using AspnetCoreMvcFull.Models.Entities;
using AspnetCoreMvcFull.Models.ViewModels;

namespace AspnetCoreMvcFull.Services
{
  public interface IUserService
  {
    Task<IEnumerable<UserViewModel>> GetAllUsersAsync();
    Task<UserViewModel?> GetUserByIdAsync(string id);
    Task<bool> CreateUserAsync(UserCreateViewModel model);
    Task<bool> UpdateUserAsync(string id, UserEditViewModel model);
    Task<bool> DeleteUserAsync(string id);
    Task<bool> ToggleUserStatusAsync(string id);
    Task<IEnumerable<string>> GetUserRolesAsync(string userId);
    Task<bool> UpdateUserRolesAsync(string userId, List<string> roles);
  }
}
