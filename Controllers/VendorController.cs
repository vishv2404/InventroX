using InventroX.Models;
using System.Linq;
using System.Web.Mvc;

namespace InventroX.Controllers
{
    [Authorize] 
    public class VendorController : Controller
    {
        private IMSContext db = new IMSContext();

        public ActionResult Index()
        {
            return View(db.Vendors.ToList());
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Vendor vendor)
        {
            if (ModelState.IsValid)
            {
                db.Vendors.Add(vendor);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(vendor);
        }

        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
            Vendor vendor = db.Vendors.Find(id);
            if (vendor == null) return HttpNotFound();
            return View(vendor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Vendor vendor)
        {
            if (ModelState.IsValid)
            {
                db.Entry(vendor).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
                TempData["Success"] = "Supplier details updated successfully!";
                return RedirectToAction("Index");
            }
            return View(vendor);
        }

        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
            Vendor vendor = db.Vendors.Find(id);
            if (vendor == null) return HttpNotFound();
            return View(vendor);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Vendor vendor = db.Vendors.Find(id);
            db.Vendors.Remove(vendor);
            db.SaveChanges();
            TempData["Success"] = "Supplier deleted successfully!";
            return RedirectToAction("Index");
        }
    }
}