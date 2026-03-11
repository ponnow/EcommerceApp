using EcommerceApp.Application.Repositories;
using EcommerceApp.Infrastructure.Data;

namespace EcommerceApp.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _db;

    public UnitOfWork(AppDbContext db, ICategoryRepository categories, IProductRepository products)
    {
        _db = db;
        Categories = categories;
        Products = products;
    }

    public ICategoryRepository Categories { get; }
    public IProductRepository Products { get; }

    public Task<int> SaveChangesAsync(CancellationToken ct = default) => _db.SaveChangesAsync(ct);
}

