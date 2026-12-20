using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeloraLiving.Data;
using VeloraLiving.Models;
using VeloraLiving.ViewModels;

namespace VeloraLiving.Controllers;

[Authorize(Roles = "Admin")]
public class AdminProductsController(ApplicationDbContext db, IWebHostEnvironment env) : Controller
{
    public async Task<IActionResult> Index() => View(await db.Products.Include(p => p.Category)
        .OrderBy(p => p.Category.Name).ThenBy(p => p.Name).ToListAsync());

    public async Task<IActionResult> Create() => View("Form",
        new ProductFormViewModel { Categories = await db.Categories.OrderBy(c => c.Name).ToListAsync() });

    public async Task<IActionResult> Edit(int id)
    {
        var p = await db.Products.FindAsync(id);
        if (p is null) return NotFound();
        return View("Form", new ProductFormViewModel
        {
            Id = p.Id, Name = p.Name, Description = p.Description, Price = p.Price, Stock = p.Stock,
            CategoryId = p.CategoryId, Material = p.Material, IsActive = p.IsActive,
            IsFeatured = p.IsFeatured, ExistingImageUrl = p.ImageUrl,
            Categories = await db.Categories.OrderBy(c => c.Name).ToListAsync()
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(ProductFormViewModel model)
    {
        model.Categories = await db.Categories.OrderBy(c => c.Name).ToListAsync();
        if (!ModelState.IsValid) return View("Form", model);
        string? imageUrl = model.ExistingImageUrl;
        if (model.Image is { Length: > 0 })
        {
            var ext = Path.GetExtension(model.Image.FileName).ToLowerInvariant();
            if (ext is not (".jpg" or ".jpeg" or ".png" or ".webp" or ".svg") || model.Image.Length > 5 * 1024 * 1024)
            { ModelState.AddModelError(nameof(model.Image), "Use a JPG, PNG, WebP or SVG image up to 5 MB."); return View("Form", model); }
            var folder = Path.Combine(env.WebRootPath, "images", "products");
            Directory.CreateDirectory(folder);
            var fileName = $"{Guid.NewGuid():N}{ext}"; // never trust the uploaded name
            await using var stream = System.IO.File.Create(Path.Combine(folder, fileName));
            await model.Image.CopyToAsync(stream);
            imageUrl = $"/images/products/{fileName}";
        }
        var product = model.Id == 0 ? new Product() : await db.Products.FindAsync(model.Id);
        if (product is null) return NotFound();
        product.Name = model.Name; product.Description = model.Description; product.Price = model.Price;
        product.Stock = model.Stock; product.CategoryId = model.CategoryId; product.Material = model.Material;
        product.IsActive = model.IsActive; product.IsFeatured = model.IsFeatured;
        product.ImageUrl = imageUrl ?? "/images/products/placeholder.svg";
        if (model.Id == 0) db.Products.Add(product);
        await db.SaveChangesAsync(); TempData["Success"] = "Product saved.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var p = await db.Products.FindAsync(id);
        if (p is null) return NotFound();
        if (await db.OrderItems.AnyAsync(i => i.ProductId == id))
        { p.IsActive = false; TempData["Success"] = "Product has orders, so it was hidden instead of deleting order history."; }
        else { db.Products.Remove(p); TempData["Success"] = "Product deleted."; }
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
