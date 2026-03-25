using System.Linq;
using System.Web.Mvc;
using InventroX.Models;

namespace InventroX.Controllers
{
    [Authorize]
    public class AdminController : Controller
    {
        private IMSContext db = new IMSContext();

        public ActionResult Dashboard()
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Home");

            var model = new AdminViewModel
            {
                TotalUsers = db.Users.Count(),
                TotalProducts = db.Products.Count(),
                TotalValue = db.Products.Any() ? db.Products.Sum(x => x.Price * x.Quantity) : 0,
                UsersList = db.Users.OrderByDescending(u => u.UserID).ToList() 
            };

            return View(model);
        }

        public ActionResult ToggleRole(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Home");

            var user = db.Users.Find(id);
            if (user != null)
            {
                user.Role = (user.Role == "Admin") ? "User" : "Admin";
                db.SaveChanges();
            }
            return RedirectToAction("Dashboard");
        }

        public ActionResult DeleteUser(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Home");

            var user = db.Users.Find(id);
            if (user != null && user.Username != User.Identity.Name)
            {
                db.Users.Remove(user);
                db.SaveChanges();
            }
            return RedirectToAction("Dashboard");
        }

        private bool IsAdmin()
        {
            var username = User.Identity.Name;
            var user = db.Users.FirstOrDefault(u => u.Username == username);
            return (user != null && user.Role == "Admin");
        }

        public ActionResult Settings()
        {
            var config = db.Configurations.FirstOrDefault();
            if (config == null)
            {
                config = new SystemConfig
                {
                    LowStockThreshold = 5,
                    TaxRate = 0,
                    AllowRegistration = true
                };
                db.Configurations.Add(config);
                db.SaveChanges();
            }

            return View(config);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Settings(SystemConfig config)
        {
            if (ModelState.IsValid)
            {
                var dbConfig = db.Configurations.FirstOrDefault();
                if (dbConfig != null)
                {
                    dbConfig.LowStockThreshold = config.LowStockThreshold;
                    dbConfig.TaxRate = config.TaxRate;
                    dbConfig.AllowRegistration = config.AllowRegistration;
                    dbConfig.IsMaintenanceMode = config.IsMaintenanceMode; 

                    db.SaveChanges();
                    ViewBag.Message = "Settings updated successfully!";
                }
            }
            return View(config);
        }

        public ActionResult CreateUser()
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Home");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateUser(User user)
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Home");

            if (ModelState.IsValid)
            {
                if (db.Users.Any(x => x.Username == user.Username))
                {
                    ModelState.AddModelError("Username", "This username is already taken.");
                    return View(user);
                }

                if (string.IsNullOrEmpty(user.Role))
                {
                    user.Role = "User";
                }

                db.Users.Add(user);
                db.SaveChanges();

                TempData["Success"] = "New user created successfully!";
                return RedirectToAction("Dashboard");
            }

            return View(user);
        }
    }
}