using TaskManagement.Domain.Entities;

namespace TaskManagement.Domain.Interfaces.Repositories
{
    public interface ICategoryRepository : IRepository<Category>
    {
        Task<bool> ExistsAsync(string name);
        Task<IEnumerable<Category>> GetCategoriesWithTaskCountAsync();
    }
}