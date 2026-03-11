using EcommerceApp.Domain.Entities;

namespace EcommerceApp.Application.Repositories;

public interface ICategoryRepository : IRepository<Category>
{
    Task<bool> ExistsByNameAsync(string name, int? excludingId = null, CancellationToken ct = default);
}

