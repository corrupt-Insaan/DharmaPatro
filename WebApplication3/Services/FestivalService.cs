using DharmaPatro.Data;
using DharmaPatro.Models;
using Microsoft.EntityFrameworkCore;

namespace DharmaPatro.Services
{
    public class FestivalService
    {
        private readonly ApplicationDbContext _db;

        public FestivalService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<List<FestivalCategory>> GetCategoriesAsync()
        {
            return await _db.FestivalCategories
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<List<Festival>> GetAllAsync(int? categoryId = null, string? search = null)
        {
            var query = _db.Festivals.Where(f => f.IsActive).AsQueryable();
            if (categoryId.HasValue)
            {
                query = query.Where(f => f.CategoryId == categoryId);
            }
            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim();
                query = query.Where(f => f.Name.Contains(s) || (f.NepaliName != null && f.NepaliName.Contains(s)));
            }
            return await query.Include(f => f.Category).OrderBy(f => f.Name).ToListAsync();
        }

        public async Task<List<Festival>> GetFeaturedAsync(int count)
        {
            return await _db.Festivals
                .Where(f => f.IsActive && f.IsFeatured)
                .OrderBy(f => f.FestivalDate)
                .Take(count)
                .ToListAsync();
        }

        public async Task<Festival?> GetByIdAsync(int id)
        {
            return await _db.Festivals
                .Include(f => f.Category)
                .FirstOrDefaultAsync(f => f.Id == id && f.IsActive);
        }

        public async Task<List<Festival>> GetUpcomingAsync(int count)
        {
            var today = DateTime.Today;
            return await _db.Festivals
                .Where(f => f.IsActive && f.FestivalDate != null && f.FestivalDate.Value >= today)
                .OrderBy(f => f.FestivalDate)
                .Take(count)
                .ToListAsync();
        }
    }
}
