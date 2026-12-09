using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StoreProductManagement.Models;

namespace StoreProductManagement.Controllers;

public class ProductController : Controller
{
    private readonly StoreContext _context;

    public ProductController(StoreContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(int? cateId)
    {
        var selectedCateId = cateId ?? 0;
        var categories = await _context.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync();

        categories.Insert(0, new Category { Id = 0, Name = "-- All Categories --" });
        ViewBag.CateId = new SelectList(categories, "Id", "Name", selectedCateId);

        var query = _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .AsQueryable();

        if (selectedCateId > 0)
        {
            query = query.Where(p => p.CategoryId == selectedCateId);
        }

        var products = await query.OrderByDescending(p => p.Id).ToListAsync();
        return View(products);
    }

    public async Task<IActionResult> Detail(int id)
    {
        var product = await _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product is null)
        {
            return NotFound();
        }

        return View(product);
    }

    public async Task<IActionResult> Create()
    {
        await PopulateCategoriesAsync();
        return View(new Product { Status = 1, CreatedDate = DateTime.Today });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Product data)
    {
        if (!ModelState.IsValid)
        {
            await PopulateCategoriesAsync(data.CategoryId);
            return View(data);
        }

        data.CreatedDate ??= DateTime.Today;
        data.Status ??= 1;

        _context.Products.Add(data);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Update(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product is null)
        {
            return NotFound();
        }

        await PopulateCategoriesAsync(product.CategoryId);
        return View(product);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int id, Product data)
    {
        if (id != data.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            await PopulateCategoriesAsync(data.CategoryId);
            return View(data);
        }

        var existing = await _context.Products.FindAsync(id);
        if (existing is null)
        {
            return NotFound();
        }

        existing.Name = data.Name;
        existing.Price = data.Price;
        existing.SalePrice = data.SalePrice;
        existing.Status = data.Status;
        existing.CategoryId = data.CategoryId;
        existing.CreatedDate = data.CreatedDate;
        existing.Image = data.Image;
        existing.Description = data.Description;

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product is null)
        {
            return NotFound();
        }

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateCategoriesAsync(int? selectedCategoryId = null)
    {
        var categories = await _context.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync();

        ViewBag.Categories = new SelectList(categories, "Id", "Name", selectedCategoryId);
    }
}
