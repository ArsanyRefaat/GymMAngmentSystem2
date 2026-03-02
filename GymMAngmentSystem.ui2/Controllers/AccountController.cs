using GymManagementSystem.Domain.Interfaces;
using GymManagementSystem.Domain.ViewModels.Accounts;
using GymManagementSystem.Infrastructure.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Presentation.Controllers;

[AllowAnonymous] // UseAthentication 
public class AccountController(
    IAccountService accountService,
    SignInManager<ApplicationUser> signInManager) : Controller
{
    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Validate user exists by email
        var user = await accountService.GetUserByEmailAsync(model.Email);
        if (user == null)
        {
            ModelState.AddModelError("InvalidLogin", "Invalid email or password");
            return View(model);
        }

        // Attempt to sign in
        var result = await signInManager.PasswordSignInAsync(
            user.UserName,
            model.Password,
            model.RememberMe,
            lockoutOnFailure: false);

        if (result.Succeeded)
        {
            return RedirectToAction("Index", "Home");
        }

        if (result.IsLockedOut)
        {
            ModelState.AddModelError("InvalidLogin", "Your account has been locked out. Please try again later.");
            return View(model);
        }

        ModelState.AddModelError("InvalidLogin", "Invalid email or password");
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }
}

