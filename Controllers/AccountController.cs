using InventroX.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace InventroX.Controllers.Auth
{
    public class AccountController : Controller
    {
        private IMSContext db = new IMSContext();
        public ActionResult Login()
        {
            var config = db.Configurations.FirstOrDefault();

            ViewBag.RegistrationOpen = config != null ? config.AllowRegistration : true;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(User user)
        {
            var config = db.Configurations.FirstOrDefault();

            if (config != null && config.IsMaintenanceMode == true)
            {
                var userInDb = db.Users.FirstOrDefault(u => u.Username == user.Username && u.Password == user.Password);

                if (userInDb != null && userInDb.Role != "Admin")
                {
                    ViewBag.Error = "⚠️ Site is under maintenance. Only Admins can log in right now.";
                    return View();
                }
            }

            var checkLogin = db.Users.FirstOrDefault(x => x.Username == user.Username && x.Password == user.Password);

            if (checkLogin != null)
            {
                FormsAuthentication.SetAuthCookie(user.Username, false);

                if (checkLogin.Role == "Admin")
                {
                    return RedirectToAction("Dashboard", "Admin");
                }
                else
                {
                    return RedirectToAction("Index", "Home");
                }
            }
            else
            {
                ViewBag.Error = "Invalid Username or Password";
                return View();
            }
        }

        public ActionResult Register()
        {
            var config = db.Configurations.FirstOrDefault();
            if (config != null && config.AllowRegistration == false)
            {
                TempData["Error"] = "Registration is currently closed by the Administrator.";
                return RedirectToAction("Login");
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(User user)
        {
            var config = db.Configurations.FirstOrDefault();
            if (config != null && config.AllowRegistration == false)
            {
                return RedirectToAction("Login");
            }

            if (ModelState.IsValid)
            {
                if (db.Users.Any(x => x.Username == user.Username))
                {
                    ViewBag.Message = "Username already taken.";
                    return View();
                }

                db.Users.Add(user);
                db.SaveChanges();
                return RedirectToAction("Login");
            }
            return View(user);
        }

        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            return RedirectToAction("Login");
        }

        [Authorize]
        public ActionResult RedirectToDashboard()
        {
            var user = db.Users.FirstOrDefault(u => u.Username == User.Identity.Name);

            if (user != null && user.Role == "Admin")
            {
                return RedirectToAction("Dashboard", "Admin");
            }

            return RedirectToAction("Index", "Home");
        }
    }
}