using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TournoiEchecs.BLL.Services;
using TournoiEchecs.DL.Entities;
using TournoiEchecs.DL.Enums;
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

        [Authorize(Roles = "Admin")]
        public IActionResult Index()
        {
            List<User> users = _userService.GetAllUsers();
            List<UserIndexDto> dtos = users
                .Select(user => user.ToUserIndexDto())
                .ToList();
            return View(dtos);
        }

        public IActionResult Add()
        {
            if (!User.IsConnected())
            {
                ViewData["Genders"] = Enum.GetValues(typeof(Gender)).Cast<Gender>().ToList();
                return View(new RegisterFormDto() { BirthDate = DateTime.UtcNow });
            }
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public IActionResult Add([FromForm] RegisterFormDto form)
        {
            if (!User.IsConnected())
            {
                if (!ModelState.IsValid)
                {
                    ViewData["Genders"] = Enum.GetValues(typeof(Gender)).Cast<Gender>().ToList();
                    form.Password = "";
                    return View(form);
                }

                User user = form.ToUser();
                user.Role = UserRole.User;
                _userService.Register(user);
            }
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Login()
        {
            if (!User.IsConnected())
            {
                return View(new LoginFormDto());
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpPost]
        public IActionResult Login([FromForm] LoginFormDto form)
        {
            if (!User.IsConnected())
            {
                if (!ModelState.IsValid)
                {
                    form.Password = "";
                    return View(form);
                }
                User u = _userService.Login(form.Login, form.Password);

                ClaimsPrincipal claims = new ClaimsPrincipal(
                                new ClaimsIdentity([
                                        new Claim(ClaimTypes.Sid, u.Id.ToString()),
                        new Claim(ClaimTypes.Role, u.Role.ToString()),
                        new Claim(ClaimTypes.Email, u.Email.ToString()),
                                    ],
                                CookieAuthenticationDefaults.AuthenticationScheme)
                            );
                Console.WriteLine(u.Role.ToString());

                HttpContext.SignInAsync(claims);
            }

            return RedirectToAction("Index", "Home");
        }

        [Authorize]
        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}
