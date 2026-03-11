using EcommerceApp.Application.Repositories;
using EcommerceApp.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceApp.Admin.Controllers;

public class CategoriesController : Controller
{
    private readonly IUnitOfWork _uow;

    public CategoriesController(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var items = await _uow.Categories.ListAsync(ct);
        return View(items.OrderBy(x => x.Name));
    }

    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var category = await _uow.Categories.GetByIdAsync(id, ct);
        if (category is null) return NotFound();
        return View(category);
    }

    public IActionResult Create() => View(new Category());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Category model, CancellationToken ct)
    {
        if (await _uow.Categories.ExistsByNameAsync(model.Name, null, ct))
            ModelState.AddModelError(nameof(Category.Name), "Category name already exists.");

        if (!ModelState.IsValid) return View(model);

        await _uow.Categories.AddAsync(model, ct);
        await _uow.SaveChangesAsync(ct);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var category = await _uow.Categories.GetByIdAsync(id, ct);
        if (category is null) return NotFound();
        return View(category);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Category model, CancellationToken ct)
    {
        if (id != model.Id) return BadRequest();

        if (await _uow.Categories.ExistsByNameAsync(model.Name, model.Id, ct))
            ModelState.AddModelError(nameof(Category.Name), "Category name already exists.");

        if (!ModelState.IsValid) return View(model);

        _uow.Categories.Update(model);
        await _uow.SaveChangesAsync(ct);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var category = await _uow.Categories.GetByIdAsync(id, ct);
        if (category is null) return NotFound();
        return View(category);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
    {
        var category = await _uow.Categories.GetByIdAsync(id, ct);
        if (category is null) return NotFound();

        _uow.Categories.Remove(category);
        await _uow.SaveChangesAsync(ct);
        return RedirectToAction(nameof(Index));
    }
}

