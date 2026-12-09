using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StoreProductManagement.Models;

namespace StoreProductManagement.Controllers;

public class StoreController : Controller
{
    private readonly StoreContext _context;

    public StoreController(StoreContext context)
    {
        _context = context;
    }

    [Route("/")]
    [Route("Cate/{cateId:int}")]
    public async Task<IActionResult> Index(int? cateId)
    {
        var categories = await _context.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync();

        var productsQuery = _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .AsQueryable();

        if (cateId.HasValue && cateId.Value > 0)
        {
            productsQuery = productsQuery.Where(p => p.CategoryId == cateId.Value);
        }

        ViewBag.Categories = categories;
        ViewBag.SelectedCategoryId = cateId;
        var products = await productsQuery.OrderByDescending(p => p.CreatedDate).ToListAsync();

        return View(products);
    }
}
