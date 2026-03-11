using EcommerceApp.Application.Repositories;
using EcommerceApp.Domain.Entities;
using EcommerceApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApp.Infrastructure.Repositories;

public class CategoryRepository : Repository<Category>, ICategoryRepository
{
    public CategoryRepository(AppDbContext db) : base(db) { }

    public async Task<bool> ExistsByNameAsync(string name, int? excludingId = null, CancellationToken ct = default)
    {
        var query = Db.Categories.AsNoTracking().Where(x => x.Name == name);
        if (excludingId is not null)
            query = query.Where(x => x.Id != excludingId.Value);

        return await query.AnyAsync(ct);
    }
}

