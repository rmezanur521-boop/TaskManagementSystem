using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Interfaces.Repositories;
using TaskManagement.Infrastructure.Data;

namespace TaskManagement.Infrastructure.Repositories
{
    public class CategoryRepository : BaseRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(AppDbContext context) : base(context) { }

        public async Task<bool> ExistsAsync(string name) =>
            await _context.Categories.AnyAsync(c => c.Name == name);

        public async Task<IEnumerable<Category>> GetCategoriesWithTaskCountAsync() =>
            await _context.Categories
                .Include(c => c.Tasks)
                .ToListAsync();
    }
}