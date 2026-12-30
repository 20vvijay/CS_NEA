using System.Runtime.InteropServices.JavaScript;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.StaticFiles.Infrastructure;
using ProcurementAssistant.Services;
using ProcurementAssistant.Models.AccountControllerModels;

namespace ProcurementAssistant.Controllers
{
    [AutoValidateAntiforgeryToken]
    public class AccountController : Controller
    {
        private IUserService _userService;

        public AccountController(IUserService userService)
        {
            _userService = userService;
        }

        private void AddClaimIfNotEmpty(List<Claim> claims, string claimType, string? value)
        {
            if (!string.IsNullOrEmpty(value))
                claims.Add(new Claim(claimType, value));
        }

        private void AddClaimIfValid(List<Claim> claims, string claimType, int value)
        {
            if (value <= 0)
                throw new InvalidOperationException($"Cannot add claim '{claimType}': value must be greater than 0, but was {value}");

            claims.Add(new Claim(claimType, value.ToString()));
        }

        // GET: AccountController
        public IActionResult Login()
        {
            return View();
        }
        // POST: AccountController

        [HttpPost]
        public async Task<IActionResult> Login(LoginModel model)
        {
            if (!ModelState.IsValid)
            {
                // Show the form again with the errors next to the fields.
                return View(model);
            }

            // Replace this mock check with verification against a user store.
            if (_userService.IsAuthenticatedUser(model))
            {
                User user = _userService.GetByUsername(model.Username);
                var claimsList = new List<Claim>();

                AddClaimIfValid(claimsList, ClaimTypes.NameIdentifier, user.Id);
                AddClaimIfNotEmpty(claimsList, ClaimTypes.Name, user.UserName);
                AddClaimIfNotEmpty(claimsList, ClaimTypes.Email, user.EmailAddress);
                AddClaimIfValid(claimsList, ClaimTypes.Role, user.RoleId);

                ClaimsIdentity identity = new ClaimsIdentity(
                    claimsList,
                    CookieAuthenticationDefaults.AuthenticationScheme);

                
                ClaimsPrincipal principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    principal);

                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError(string.Empty, "Invalid username or password.");
            return View(model);
        }
    }
}