using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyPortfolioUdemy.DAL.Context;
using MyPortfolioUdemy.DAL.Entitites;
using System.Security.Claims;

namespace MyPortfolioUdemy.Controllers
{
    [AllowAnonymous]
    public class LoginController : Controller
    {
        MyPortfolioContext _context = new MyPortfolioContext();

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Index(Admin admin)
        {
            var info = _context.Admins.FirstOrDefault(z => z.UserName == admin.UserName && z.Password == admin.Password);

            ViewBag.AdminId = info?.AdminId;
            HttpContext.Session.SetInt32("username", info.AdminId);

            if (info != null)
            {

                var claims = new List<Claim>
                {

                    new Claim(ClaimTypes.Name, info.UserName)
                };

                var useridentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var claimsPrincipal = new ClaimsPrincipal(useridentity);


                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, claimsPrincipal);


                return RedirectToAction("Index", "Statistic");
            }
            else
            {
                ViewBag.ErrorMessage = "Kullanıcı adı veya şifre hatalı.";
                return View();
            }
            
        }

        [HttpGet]
        public async Task<IActionResult> LogOut()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Index", "Login");
        }
    }
}