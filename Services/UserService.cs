using AspnetCoreMvcFull.Models.Entities;
using AspnetCoreMvcFull.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AspnetCoreMvcFull.Services
{
  public class UserService : IUserService
  {
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public UserService(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
    {
      _userManager = userManager;
      _roleManager = roleManager;
    }

    public async Task<IEnumerable<UserViewModel>> GetAllUsersAsync()
    {
      var users = await _userManager.Users.ToListAsync();
      var userViewModels = new List<UserViewModel>();

      foreach (var user in users)
      {
        var roles = await _userManager.GetRolesAsync(user);
        userViewModels.Add(new UserViewModel
        {
          Id = user.Id,
          UserName = user.UserName!,
          Email = user.Email!,
          FirstName = user.FirstName ?? "",
          LastName = user.LastName ?? "",
          IsActive = user.IsActive,
          CreatedDate = user.CreatedDate,
          Roles = roles.ToList()
        });
      }

      return userViewModels.OrderBy(u => u.UserName);
    }

    public async Task<UserViewModel?> GetUserByIdAsync(string id)
    {
      var user = await _userManager.FindByIdAsync(id);
      if (user == null) return null;

      var roles = await _userManager.GetRolesAsync(user);
      return new UserViewModel
      {
        Id = user.Id,
        UserName = user.UserName!,
        Email = user.Email!,
        FirstName = user.FirstName ?? "",
        LastName = user.LastName ?? "",
        IsActive = user.IsActive,
        CreatedDate = user.CreatedDate,
        Roles = roles.ToList()
      };
    }

    public async Task<bool> CreateUserAsync(UserCreateViewModel model)
    {
      var user = new ApplicationUser
      {
        UserName = model.UserName,
        Email = model.Email,
        FirstName = model.FirstName,
        LastName = model.LastName,
        IsActive = true,
        EmailConfirmed = true
      };

      var result = await _userManager.CreateAsync(user, model.Password);
      if (result.Succeeded && model.Roles.Any())
      {
        await _userManager.AddToRolesAsync(user, model.Roles);
      }

      return result.Succeeded;
    }

    public async Task<bool> UpdateUserAsync(string id, UserEditViewModel model)
    {
      var user = await _userManager.FindByIdAsync(id);
      if (user == null) return false;

      user.FirstName = model.FirstName;
      user.LastName = model.LastName;
      user.Email = model.Email;
      user.IsActive = model.IsActive;

      var result = await _userManager.UpdateAsync(user);
      return result.Succeeded;
    }

    public async Task<bool> DeleteUserAsync(string id)
    {
      var user = await _userManager.FindByIdAsync(id);
      if (user == null) return false;

      var result = await _userManager.DeleteAsync(user);
      return result.Succeeded;
    }

    public async Task<bool> ToggleUserStatusAsync(string id)
    {
      var user = await _userManager.FindByIdAsync(id);
      if (user == null) return false;

      user.IsActive = !user.IsActive;
      var result = await _userManager.UpdateAsync(user);
      return result.Succeeded;
    }

    public async Task<IEnumerable<string>> GetUserRolesAsync(string userId)
    {
      var user = await _userManager.FindByIdAsync(userId);
      if (user == null) return new List<string>();

      return await _userManager.GetRolesAsync(user);
    }

    public async Task<bool> UpdateUserRolesAsync(string userId, List<string> roles)
    {
      var user = await _userManager.FindByIdAsync(userId);
      if (user == null) return false;

      var currentRoles = await _userManager.GetRolesAsync(user);
      var removeResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);

      if (removeResult.Succeeded && roles.Any())
      {
        var addResult = await _userManager.AddToRolesAsync(user, roles);
        return addResult.Succeeded;
      }

      return removeResult.Succeeded;
    }
  }
}
