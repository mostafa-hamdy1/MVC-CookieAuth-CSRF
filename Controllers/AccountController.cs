using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MVC_Day02.ViewModels;

namespace MVC_Day02.Controllers
{
    [AllowAnonymous]
    public class AccountController : Controller
    {
        // Keep demo credentials local to this controller; use a user store for real applications.
        private static readonly Dictionary<string, (string Password, string Role)> DemoUsers = new()
        {
            ["admin"] = ("Admin@123", "Admin")
        };

        // Display the public login page.
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            // Preserve only a local destination so login cannot become an open redirect.
            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginViewModel());
        }

        // Validate submitted credentials and create the authentication cookie.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            // Re-display the form when required fields fail validation.
            if (!ModelState.IsValid)
            {
                // Preserve the destination when redisplaying a validation error.
                ViewData["ReturnUrl"] = returnUrl;
                return View(model);
            }

            // Accept credentials only when they match the local demo user list.
            if (!DemoUsers.TryGetValue(model.UserName, out var demoUser) ||
                !string.Equals(demoUser.Password, model.Password, StringComparison.Ordinal))
            {
                // Avoid revealing whether the username or password was incorrect.
                ModelState.AddModelError(string.Empty, "Invalid username or password.");
                // Preserve the destination when redisplaying an authentication error.
                ViewData["ReturnUrl"] = returnUrl;
                return View(model);
            }

            // Build the identity used by authorization and the shared layout.
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, model.UserName),
                new Claim(ClaimTypes.Role, demoUser.Role)
            };

            // Create a cookie authentication identity from the claims.
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            // Wrap the identity in the principal consumed by SignInAsync.
            var principal = new ClaimsPrincipal(identity);
            // Persist the cookie only when the user selected Remember me.
            var authenticationProperties = new AuthenticationProperties
            {
                IsPersistent = model.RememberMe
            };

            // Issue the encrypted authentication cookie.
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                authenticationProperties);

            // Redirect only to a local return URL; otherwise use the student list.
            return Url.IsLocalUrl(returnUrl)
                ? Redirect(returnUrl!)
                : RedirectToAction("ShowAll", "Student");
        }

        // Sign out the current user and return to the public login page.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            // Remove the authentication cookie from the current browser session.
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            // Return to the login page after sign-out.
            return RedirectToAction(nameof(Login));
        }
    }
}
