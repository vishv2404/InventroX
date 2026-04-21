using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using InventroX.Models;

namespace InventroX.Controllers
{
    [Authorize]
    public class ProductController : Controller
    {
        private IMSContext db = new IMSContext();

        public ActionResult Index(string searchString, string searchCategory)
        {
            var config = db.Configurations.FirstOrDefault();
            ViewBag.LowStockLimit = config != null ? config.LowStockThreshold : 5;

            var products = db.Products.Select(p => p);

            if (!string.IsNullOrEmpty(searchString))
            {
                products = products.Where(s => s.ProductName.Contains(searchString));
            }

            if (!string.IsNullOrEmpty(searchCategory))
            {
                products = products.Where(s => s.Category == searchCategory);
            }

            var genreLst = new List<string>();
            var genreQry = from d in db.Products orderby d.Category select d.Category;
            genreLst.AddRange(genreQry.Distinct());

            ViewBag.searchCategory = new SelectList(genreLst);

            return View(products.ToList());
        }

        public ActionResult Create(string source)
        {
            ViewBag.Source = source;

            ViewBag.CategoryList = GetCategories();
            ViewBag.VendorList = new SelectList(db.Vendors.ToList(), "VendorID", "VendorName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Product product, string source)
        {
            if (ModelState.IsValid)
            {
                db.Products.Add(product);
                db.SaveChanges();

                if (source == "admin")
                {
                    return RedirectToAction("Dashboard", "Admin");
                }

                return RedirectToAction("Index");
            }

            ViewBag.CategoryList = GetCategories();
            ViewBag.Source = source;
            ViewBag.VendorList = new SelectList(db.Vendors.ToList(), "VendorID", "VendorName");
            return View(product);
        }

        public ActionResult Edit(int? id    )
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
            }

            Product product = db.Products.Find(id);

            if (product == null)
            {
                return HttpNotFound();
            }

            ViewBag.CategoryList = GetCategories();
            ViewBag.VendorList = new SelectList(db.Vendors.ToList(), "VendorID", "VendorName", product.VendorID);
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Product product)
        {
            if (ModelState.IsValid)
            {
                db.Entry(product).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.CategoryList = GetCategories();
            ViewBag.VendorList = new SelectList(db.Vendors.ToList(), "VendorID", "VendorName", product.VendorID);
            return View(product);
        }

        private List<SelectListItem> GetCategories()
        {
            return new List<SelectListItem>
            {
                new SelectListItem { Text = "Electronics", Value = "Electronics" },
                new SelectListItem { Text = "Fashion & Clothing", Value = "Fashion" },
                new SelectListItem { Text = "Home & Kitchen", Value = "Home" },
                new SelectListItem { Text = "Books & Media", Value = "Books" },
                new SelectListItem { Text = "Sports & Outdoors", Value = "Sports" },
                new SelectListItem { Text = "Health & Beauty", Value = "Beauty" },
                new SelectListItem { Text = "Toys & Games", Value = "Toys" }
            };
        }

        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
            }

            Product product = db.Products.Find(id);

            if (product == null)
            {
                return HttpNotFound();
            }

            return View(product);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Product product = db.Products.Find(id);
            db.Products.Remove(product);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult Sell(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
            var product = db.Products.Find(id);
            if (product == null) return HttpNotFound();

            ViewBag.CustomerList = new SelectList(db.Customers.ToList(), "CustomerId", "Name");

            var config = db.Configurations.FirstOrDefault();
            ViewBag.TaxRate = config != null ? config.TaxRate : 0;

            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Sell(int ProductID, int QuantityToSell, int? CustomerId)
        {
            var product = db.Products.Find(ProductID);

            if (QuantityToSell > product.Quantity)
            {
                TempData["Error"] = $"Insufficient stock! You only have {product.Quantity} units available. Please order more stock.";
                return RedirectToAction("OrderStock", new { id = ProductID });
            }

            string customerName = "Walk-in Customer";
            if (CustomerId != null)
            {
                var customer = db.Customers.Find(CustomerId);
                if (customer != null) customerName = customer.Name;
            }

            var config = db.Configurations.FirstOrDefault();
            decimal taxRate = config != null ? config.TaxRate : 0;

            decimal subTotal = product.Price * QuantityToSell;
            decimal taxAmount = subTotal * (taxRate / 100);
            decimal finalTotal = subTotal + taxAmount;

            product.Quantity = product.Quantity - QuantityToSell;

            Sale newSale = new Sale
            {
                ProductID = product.ProductID,
                ProductName = product.ProductName,
                QuantitySold = QuantityToSell,
                SaleDate = DateTime.Now,
                CustomerName = customerName, 
                SoldBy = User.Identity.Name,
                TaxAmount = taxAmount,
                TotalAmount = finalTotal
            };

            db.Sales.Add(newSale);
            db.SaveChanges();

            TempData["Success"] = "Sale successful! Tax applied.";
            return RedirectToAction("Index", "Home");
        }

        public ActionResult OrderStock(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);

            var product = db.Products.Find(id);
            if (product == null) return HttpNotFound();
            ViewBag.VendorList = new SelectList(db.Vendors.ToList(), "VendorID", "VendorName");

            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult OrderStock(int ProductID, int QuantityOrdered, decimal CostPrice, int? VendorID)
        {
            var product = db.Products.Find(ProductID);

            string vendorName = "Unknown";
            if (VendorID != null)
            {
                var vendor = db.Vendors.Find(VendorID);
                if (vendor != null) vendorName = vendor.VendorName;
            }

            product.Quantity = product.Quantity + QuantityOrdered;

            Purchase newOrder = new Purchase
            {
                ProductID = product.ProductID,
                ProductName = product.ProductName,
                QuantityOrdered = QuantityOrdered,
                CostPrice = CostPrice,
                TotalCost = QuantityOrdered * CostPrice,
                VendorName = vendorName,
                PurchaseDate = DateTime.Now
            };

            db.Purchases.Add(newOrder);
            db.SaveChanges();

            TempData["Success"] = "Stock ordered successfully! Inventory updated.";
            return RedirectToAction("Index", "Home");
        }

        public void ExportToCSV()
        {
            var products = db.Products.ToList();
            var sales = db.Sales.ToList();
            var purchases = db.Purchases.ToList();

            System.Text.StringBuilder sb = new System.Text.StringBuilder();

            sb.AppendLine("Product ID,Product Name,Category,Unit Price,Current Stock,Total Stock Value,Total Units Purchased,Total Purchase Cost,Total Units Sold,Gross Sales Revenue,Tax Collected,Net Profit (Sales - Purchases)");

            foreach (var item in products)
            {
                decimal stockValue = item.Price * item.Quantity;

                var productPurchases = purchases.Where(p => p.ProductID == item.ProductID);
                int totalPurchased = productPurchases.Sum(p => (int?)p.QuantityOrdered) ?? 0;
                decimal totalPurchaseCost = productPurchases.Sum(p => (decimal?)p.TotalCost) ?? 0;

                var productSales = sales.Where(s => s.ProductID == item.ProductID);
                int totalSold = productSales.Sum(s => (int?)s.QuantitySold) ?? 0;
                decimal grossSalesRevenue = productSales.Sum(s => (decimal?)s.TotalAmount) ?? 0; 
                decimal totalTax = productSales.Sum(s => (decimal?)s.TaxAmount) ?? 0;

                decimal netRevenue = grossSalesRevenue - totalTax;

                decimal netProfit = netRevenue - totalPurchaseCost;

                sb.AppendLine(string.Format("\"{0}\",\"{1}\",\"{2}\",{3},{4},{5},{6},{7},{8},{9},{10},{11}",
                    item.ProductID,
                    item.ProductName.Replace("\"", "\"\""), 
                    item.Category,
                    item.Price,
                    item.Quantity,
                    stockValue,
                    totalPurchased,
                    totalPurchaseCost,
                    totalSold,
                    grossSalesRevenue,
                    totalTax,
                    netProfit
                ));
            }

            Response.ClearContent();
            Response.Buffer = true;

            string fileName = "Master_Inventory_and_Financial_Report_" + DateTime.Now.ToString("yyyy-MM-dd") + ".csv";

            Response.AddHeader("content-disposition", "attachment; filename=" + fileName);
            Response.ContentType = "text/csv";
            Response.Charset = "";
            Response.Output.Write(sb.ToString());
            Response.Flush();
            Response.End();
        }

        public ActionResult QuickSell(int ProductID, int QuantityToSell, int? CustomerId)
        {
            var product = db.Products.Find(ProductID);
            var productList = db.Products.Select(p => new {
                ProductID = p.ProductID,
                DisplayText = p.ProductName + " (Stock: " + p.Quantity + ")"
            }).ToList();
            if (QuantityToSell > product.Quantity)
            {
                TempData["Error"] = $"Insufficient stock! You only have {product.Quantity} units available. Please order more stock.";
                return RedirectToAction("OrderStock", new { id = ProductID });
            }
            ViewBag.ProductList = new SelectList(productList, "ProductID", "DisplayText");

            ViewBag.CustomerList = new SelectList(db.Customers.ToList(), "CustomerId", "Name");

            var config = db.Configurations.FirstOrDefault();
            ViewBag.TaxRate = config != null ? config.TaxRate : 0;

            return View();
        }
    }
}