using EcommerceApp.Application.Repositories;
using EcommerceApp.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EcommerceApp.Admin.Controllers;

public class ProductsController : Controller
{
    private readonly IUnitOfWork _uow;

    public ProductsController(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var items = await _uow.Products.ListWithCategoryAsync(ct);
        return View(items);
    }

    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var product = await _uow.Products.GetByIdWithCategoryAsync(id, ct);
        if (product is null) return NotFound();
        return View(product);
    }

    public async Task<IActionResult> Create(CancellationToken ct)
    {
        await PopulateCategories(ct);
        return View(new Product { StockQuantity = 0, Price = 0 });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Product model, CancellationToken ct)
    {
        if (!await CategoryExists(model.CategoryId, ct))
            ModelState.AddModelError(nameof(Product.CategoryId), "Please select a valid category.");

        if (!ModelState.IsValid)
        {
            await PopulateCategories(ct, model.CategoryId);
            return View(model);
        }

        await _uow.Products.AddAsync(model, ct);
        await _uow.SaveChangesAsync(ct);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var product = await _uow.Products.GetByIdAsync(id, ct);
        if (product is null) return NotFound();
        await PopulateCategories(ct, product.CategoryId);
        return View(product);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Product model, CancellationToken ct)
    {
        if (id != model.Id) return BadRequest();

        if (!await CategoryExists(model.CategoryId, ct))
            ModelState.AddModelError(nameof(Product.CategoryId), "Please select a valid category.");

        if (!ModelState.IsValid)
        {
            await PopulateCategories(ct, model.CategoryId);
            return View(model);
        }

        _uow.Products.Update(model);
        await _uow.SaveChangesAsync(ct);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var product = await _uow.Products.GetByIdWithCategoryAsync(id, ct);
        if (product is null) return NotFound();
        return View(product);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
    {
        var product = await _uow.Products.GetByIdAsync(id, ct);
        if (product is null) return NotFound();

        _uow.Products.Remove(product);
        await _uow.SaveChangesAsync(ct);
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateCategories(CancellationToken ct, int? selectedId = null)
    {
        var categories = await _uow.Categories.ListAsync(ct);
        ViewBag.Categories = new SelectList(categories.OrderBy(x => x.Name), "Id", "Name", selectedId);
    }

    private async Task<bool> CategoryExists(int categoryId, CancellationToken ct)
        => await _uow.Categories.GetByIdAsync(categoryId, ct) is not null;
}

