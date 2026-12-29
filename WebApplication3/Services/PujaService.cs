using DharmaPatro.Data;
using DharmaPatro.Models;
using Microsoft.EntityFrameworkCore;

namespace DharmaPatro.Services
{
    public class PujaService
    {
        private readonly ApplicationDbContext _db;

        public PujaService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<List<PujaGuide>> GetAllAsync(string? search = null)
        {
            var query = _db.PujaGuides.Where(p => p.IsActive).AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim();
                query = query.Where(p => p.Name.Contains(s) || (p.RelatedFestival != null && p.RelatedFestival.Contains(s)));
            }
            return await query.OrderBy(p => p.Name).ToListAsync();
        }

        public async Task<PujaGuide?> GetByIdAsync(int id)
        {
            return await _db.PujaGuides
                .FirstOrDefaultAsync(p => p.Id == id && p.IsActive);
        }

        public async Task<List<PujaGuide>> GetFeaturedAsync(int count)
        {
            return await _db.PujaGuides.Where(p => p.IsActive).OrderBy(p => p.Id).Take(count).ToListAsync();
        }
    }
}
