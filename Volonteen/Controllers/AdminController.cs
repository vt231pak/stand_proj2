using Volonteen.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public AdminController(
        UserManager<IdentityUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task<IActionResult> Users()
    {
        var users = _userManager.Users.ToList();
        var model = new List<UserRoleViewModel>();

        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            model.Add(new UserRoleViewModel
            {
                Id = user.Id,
                Email = user.Email ?? user.UserName,
                IsAdmin = roles.Contains("Admin")
            });
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateUserRoles(List<UserRoleViewModel> model)
    {
        if (!ModelState.IsValid)
        {
            return View("Users", model);
        }

        foreach (var userModel in model)
        {
            var user = await _userManager.FindByIdAsync(userModel.Id);
            if (user == null)
            {
                continue;
            }

            var isAdmin = await _userManager.IsInRoleAsync(user, "Admin");

            if (userModel.IsAdmin && !isAdmin)
            {
                await _userManager.AddToRoleAsync(user, "Admin");
            }
            else if (!userModel.IsAdmin && isAdmin)
            {
                await _userManager.RemoveFromRoleAsync(user, "Admin");
            }
        }

        TempData["Message"] = "Ролі користувачів оновлено!";

        return RedirectToAction("Index", "Home", new { type = "events", page = 1 });
    }
}
