using AspnetCoreMvcFull.Models.ViewModels;
using AspnetCoreMvcFull.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AspnetCoreMvcFull.Controllers
{
  [Authorize(Roles = "Admin")]
  [Route("admin/users")]
  public class UsersController : Controller
  {
    private readonly IUserService _userService;
    private readonly RoleManager<IdentityRole> _roleManager;

    public UsersController(IUserService userService, RoleManager<IdentityRole> roleManager)
    {
      _userService = userService;
      _roleManager = roleManager;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
      var users = await _userService.GetAllUsersAsync();
      return View(users);
    }

    [HttpGet("details/{id}")]
    public async Task<IActionResult> Details(string id)
    {
      var user = await _userService.GetUserByIdAsync(id);
      if (user == null)
      {
        return NotFound();
      }
      return View(user);
    }

    [HttpGet("create")]
    public async Task<IActionResult> Create()
    {
      var roles = await GetAllRolesAsync();
      ViewBag.Roles = roles;
      return View(new UserCreateViewModel());
    }

    [HttpPost("create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UserCreateViewModel model)
    {
      if (!ModelState.IsValid)
      {
        var roles = await GetAllRolesAsync();
        ViewBag.Roles = roles;
        return View(model);
      }

      var result = await _userService.CreateUserAsync(model);
      if (result)
      {
        TempData["SuccessMessage"] = "Kullanıcı başarıyla oluşturuldu.";
        return RedirectToAction(nameof(Index));
      }

      ModelState.AddModelError("", "Kullanıcı oluşturulurken bir hata oluştu.");
      var rolesForError = await GetAllRolesAsync();
      ViewBag.Roles = rolesForError;
      return View(model);
    }

    [HttpGet("edit/{id}")]
    public async Task<IActionResult> Edit(string id)
    {
      var user = await _userService.GetUserByIdAsync(id);
      if (user == null)
      {
        return NotFound();
      }

      var model = new UserEditViewModel
      {
        Id = user.Id,
        Email = user.Email,
        FirstName = user.FirstName,
        LastName = user.LastName,
        IsActive = user.IsActive,
        Roles = user.Roles
      };

      var roles = await GetAllRolesAsync();
      ViewBag.Roles = roles;
      return View(model);
    }

    [HttpPost("edit/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, UserEditViewModel model)
    {
      if (!ModelState.IsValid)
      {
        var roles = await GetAllRolesAsync();
        ViewBag.Roles = roles;
        return View(model);
      }

      var result = await _userService.UpdateUserAsync(id, model);
      if (result)
      {
        // Rolleri de güncelle
        await _userService.UpdateUserRolesAsync(id, model.Roles);

        TempData["SuccessMessage"] = "Kullanıcı başarıyla güncellendi.";
        return RedirectToAction(nameof(Index));
      }

      ModelState.AddModelError("", "Kullanıcı güncellenirken bir hata oluştu.");
      var rolesForError = await GetAllRolesAsync();
      ViewBag.Roles = rolesForError;
      return View(model);
    }

    [HttpPost("toggle-status/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(string id)
    {
      var result = await _userService.ToggleUserStatusAsync(id);
      if (result)
      {
        TempData["SuccessMessage"] = "Kullanıcı durumu güncellendi.";
      }
      else
      {
        TempData["ErrorMessage"] = "Kullanıcı durumu güncellenirken hata oluştu.";
      }
      return RedirectToAction(nameof(Index));
    }

    [HttpPost("delete/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id)
    {
      var result = await _userService.DeleteUserAsync(id);
      if (result)
      {
        TempData["SuccessMessage"] = "Kullanıcı başarıyla silindi.";
      }
      else
      {
        TempData["ErrorMessage"] = "Kullanıcı silinirken hata oluştu.";
      }
      return RedirectToAction(nameof(Index));
    }

    private async Task<List<string>> GetAllRolesAsync()
    {
      var roles = await _roleManager.Roles.Select(r => r.Name).ToListAsync();
      return roles.Where(r => r != null).Cast<string>().ToList();
    }
  }
}
