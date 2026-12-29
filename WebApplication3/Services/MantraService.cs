using DharmaPatro.Data;
using DharmaPatro.Models;
using Microsoft.EntityFrameworkCore;

namespace DharmaPatro.Services
{
    public class MantraService
    {
        private readonly ApplicationDbContext _db;

        public MantraService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<List<MantraCategory>> GetCategoriesAsync()
        {
            return await _db.MantraCategories.OrderBy(c => c.Name).ToListAsync();
        }

        public async Task<List<Mantra>> GetAllAsync(int? categoryId = null, string? search = null)
        {
            var query = _db.Mantras.Where(m => m.IsActive).AsQueryable();
            if (categoryId.HasValue)
            {
                query = query.Where(m => m.CategoryId == categoryId);
            }
            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim();
                query = query.Where(m => m.Title.Contains(s) ||
                    (m.SanskritText != null && m.SanskritText.Contains(s)));
            }
            return await query.Include(m => m.Category).OrderBy(m => m.Title).ToListAsync();
        }

        public async Task<Mantra?> GetByIdAsync(int id)
        {
            return await _db.Mantras
                .Include(m => m.Category)
                .FirstOrDefaultAsync(m => m.Id == id && m.IsActive);
        }

        public async Task<List<Mantra>> GetFeaturedAsync(int count)
        {
            return await _db.Mantras.Where(m => m.IsActive).OrderBy(m => m.Id).Take(count).ToListAsync();
        }
    }
}
