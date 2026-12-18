using BiblioApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BiblioApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<IdentityUser> _signIn;
        private readonly UserManager<IdentityUser> _users;

        public AccountController(SignInManager<IdentityUser> s, UserManager<IdentityUser> u)
        { _signIn = s; _users = u; }

        [HttpGet, AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel vm, string? returnUrl = null)
        {
            if (!ModelState.IsValid) return View(vm);

            var user = await _users.FindByEmailAsync(vm.Email);
            if (user == null)
            {
                ModelState.AddModelError("", "Identifiants invalides.");
                return View(vm);
            }

            var res = await _signIn.PasswordSignInAsync(user, vm.Password, vm.RememberMe, false);
            if (!res.Succeeded)
            {
                ModelState.AddModelError("", "Identifiants invalides.");
                return View(vm);
            }

            if (await _users.IsInRoleAsync(user, "Admin")) return RedirectToAction("Index", "Admin");
            if (await _users.IsInRoleAsync(user, "Bibliothecaire")) return RedirectToAction("Index", "Bibliothecaire");
            if (await _users.IsInRoleAsync(user, "Membre")) return RedirectToAction("Index", "Membre");
            if (await _users.IsInRoleAsync(user, "Lecteur")) return RedirectToAction("Index", "Lecteur");

            return Forbid();
        }

        [HttpPost, Authorize, ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signIn.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        [HttpGet, AllowAnonymous]
        public IActionResult AccessDenied() => View();
    }
}