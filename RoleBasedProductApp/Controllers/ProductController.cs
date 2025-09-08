using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoleBasedProductApp.Data;
using RoleBasedProductApp.Models;
using System.Linq;

namespace RoleBasedProductApp.Controllers
{
    [Authorize]
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context;
        // Constructor to inject the database context
        public ProductController(ApplicationDbContext context)
        {
            _context = context;
        }

    // GET: Display all products
    public IActionResult Index() => View(_context.Products.ToList());

    // GET: Show create product form (Admin only)
    [Authorize(Roles = "Admin")]
    public IActionResult Create() => View();

        // POST: Handle create product form submission (Admin only, CSRF protected)
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Product product)
        {
            // Add new product to database
            _context.Products.Add(product);
            _context.SaveChanges();
            TempData["Message"] = $"Product \"{product.Name}\" has been successfully created!";
            return RedirectToAction("Index");
        }

        // GET: Show edit product form (Admin and Manager)
        [Authorize(Roles = "Admin,Manager")]
        public IActionResult Edit(int id)
        {
            // Find product by id
            var product = _context.Products.Find(id);
            return View(product);
        }

        // POST: Handle edit product form submission (Admin and Manager, CSRF protected)
        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Product product)
        {
            // Update product in database
            _context.Products.Update(product);
            _context.SaveChanges();
            TempData["Message"] = $"Product \"{product.Name}\" has been successfully updated!";
            return RedirectToAction("Index");
        }

        // Handle product deletion (Admin only, with error for non-admins)
        public IActionResult Delete(int id)
        {
            // If user is not admin, show access denied message
            if (!User.IsInRole("Admin"))
            {
                TempData["Error"] = "Access Denied: You do not have permission to delete products.";
                return RedirectToAction("Index");
            }
            // Find and remove product
            var product = _context.Products.Find(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                _context.SaveChanges();
                TempData["Message"] = $"Product \"{product.Name}\" deleted.";
            }
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Manager")]
        public IActionResult Denied()
        {
            return Content("Access Denied: You do not have permission to delete products.");
        }
    }
}