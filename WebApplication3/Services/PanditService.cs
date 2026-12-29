using DharmaPatro.Data;
using DharmaPatro.Models;
using DharmaPatro.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace DharmaPatro.Services
{
    public class PanditService
    {
        private readonly ApplicationDbContext _db;

        public PanditService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<List<Pandit>> GetFeaturedAsync(int count)
        {
            return await _db.Pandits
                .Where(p => p.IsVerified && p.IsApproved)
                .OrderByDescending(p => p.Rating)
                .Take(count)
                .ToListAsync();
        }

        public async Task<Pandit?> GetByIdAsync(int id)
        {
            return await _db.Pandits
                .Include(p => p.Services)!
                    .ThenInclude(s => s.ReligiousService)
                .Include(p => p.Reviews)!
                    .ThenInclude(r => r.User)
                .AsSplitQuery()
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<PanditSearchViewModel> SearchAsync(PanditSearchViewModel vm)
        {
            var query = _db.Pandits.Where(p => p.IsApproved).AsQueryable();

            if (!string.IsNullOrWhiteSpace(vm.Search))
            {
                var s = vm.Search.Trim();
                query = query.Where(p => p.FullName.Contains(s) || p.Specializations!.Contains(s));
            }
            if (!string.IsNullOrWhiteSpace(vm.Location))
            {
                query = query.Where(p => p.Location!.Contains(vm.Location) || p.District!.Contains(vm.Location));
            }
            if (vm.ServiceId.HasValue)
            {
                query = query.Where(p => p.Services!.Any(s => s.ReligiousServiceId == vm.ServiceId));
            }
            if (vm.MinRating.HasValue)
            {
                query = query.Where(p => p.Rating >= vm.MinRating.Value);
            }
            if (vm.MaxPrice.HasValue)
            {
                query = query.Where(p => p.BasePrice <= vm.MaxPrice.Value);
            }
            if (vm.AvailableOnly)
            {
                query = query.Where(p => p.IsAvailable);
            }
            if (vm.VerifiedOnly)
            {
                query = query.Where(p => p.IsVerified);
            }

            vm.TotalCount = await query.CountAsync();

            vm.Pandits = await query
                .OrderByDescending(p => p.Rating)
                .ThenByDescending(p => p.IsVerified)
                .ToListAsync();

            vm.Services = await _db.ReligiousServices.OrderBy(s => s.Name).ToListAsync();
            vm.Locations = await _db.Pandits
                .Where(p => p.District != null)
                .Select(p => p.District!)
                .Distinct()
                .OrderBy(x => x)
                .ToListAsync();

            return vm;
        }

        public async Task RecomputedRating(int panditId)
        {
            var reviews = await _db.Reviews
                .Where(r => r.PanditId == panditId && r.Type == DharmaPatro.Models.ReviewType.Pandit && r.IsApproved)
                .ToListAsync();
            var pandit = await _db.Pandits.FindAsync(panditId);
            if (pandit != null)
            {
                if (reviews.Count > 0)
                {
                    pandit.Rating = Math.Round(reviews.Average(r => (double)r.Rating), 1);
                    pandit.ReviewCount = reviews.Count;
                }
                await _db.SaveChangesAsync();
            }
        }

        public async Task<List<string>> GetAllLocationsAsync()
        {
            return await _db.Pandits
                .Where(p => p.District != null && p.IsApproved)
                .Select(p => p.District!)
                .Distinct()
                .OrderBy(x => x)
                .ToListAsync();
        }

        public async Task<List<ReligiousService>> GetAllServicesAsync()
        {
            return await _db.ReligiousServices.OrderBy(s => s.Name).ToListAsync();
        }
    }
}
