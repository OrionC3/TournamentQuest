using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TournoiEchecs.BLL.Services;
using TournoiEchecs.DL.Entities;
using TournoiEchecs.Extensions;
using TournoiEchecs.Mappers;
using TournoiEchecs.Models.Users;

namespace TournoiEchecs.Controllers
{
    public class UserController : Controller
    {
        private UserService _userService;

        public UserController(UserService userService)
        {
            _userService = userService;
        }
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Add([FromForm] RegisterFormDto form)
        {
            if(!ModelState.IsValid)
            {
                form.Password = "";
                throw new Exception("Invalid form");
            }

            User user = form.ToUser();
            _userService.Register(user);

            return RedirectToAction("Index", "Home");
        }

        public IActionResult Login()
        {
            return View(new LoginFormDto());
        }

        [HttpPost]
        public IActionResult Login([FromForm] LoginFormDto form)
        {
            if(!ModelState.IsValid)
            {
                form.Password = "";
                return View(form);
            }
            User u = _userService.Login(form.Login, form.Password);

            ClaimsPrincipal claims = new ClaimsPrincipal(
                            new ClaimsIdentity([
                                    new Claim(ClaimTypes.Sid, u.Pseudo.ToString()),
                        new Claim(ClaimTypes.Role, u.Role.ToString()),
                        new Claim(ClaimTypes.Email, u.Email.ToString()),
                                ],
                            CookieAuthenticationDefaults.AuthenticationScheme)
                        );

            HttpContext.SignInAsync(claims);

            return RedirectToAction("Index", "Home");
        }

        public IActionResult Logout()
        {
            HttpContext.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}
