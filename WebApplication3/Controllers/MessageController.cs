using System.Security.Claims;
using DharmaPatro.Data;
using DharmaPatro.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DharmaPatro.Controllers
{
    [Authorize]
    public class MessageController : Controller
    {
        private readonly ApplicationDbContext _db;

        public MessageController(ApplicationDbContext db)
        {
            _db = db;
        }

        private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            ViewBag.AdminActive = "Messages";
            var userId = GetUserId();
            var isPandit = await _db.Pandits.AnyAsync(p => p.UserId == userId);

            List<Conversation> conversations;
            if (isPandit)
            {
                var pandit = await _db.Pandits.FirstAsync(p => p.UserId == userId);
                conversations = await _db.Conversations
                    .Include(c => c.User)
                    .Include(c => c.Messages!)
                    .Where(c => c.PanditId == pandit.Id)
                    .OrderByDescending(c => c.UpdatedAt)
                    .ToListAsync();
            }
            else
            {
                conversations = await _db.Conversations
                    .Include(c => c.Pandit!)
                        .ThenInclude(p => p!.User)
                    .Include(c => c.Messages!)
                    .Where(c => c.UserId == userId)
                    .OrderByDescending(c => c.UpdatedAt)
                    .ToListAsync();
            }

            return View(conversations);
        }

        [HttpGet]
        public async Task<IActionResult> Chat(int id)
        {
            var userId = GetUserId();
            var isPandit = await _db.Pandits.AnyAsync(p => p.UserId == userId);

            Conversation? conv;
            if (isPandit)
            {
                var pandit = await _db.Pandits.FirstAsync(p => p.UserId == userId);
                conv = await _db.Conversations
                    .Include(c => c.User)
                    .Include(c => c.Messages!)
                        .ThenInclude(m => m.SenderUser)
                    .FirstOrDefaultAsync(c => c.Id == id && c.PanditId == pandit.Id);
            }
            else
            {
                conv = await _db.Conversations
                    .Include(c => c.Pandit!)
                        .ThenInclude(p => p!.User)
                    .Include(c => c.Messages!)
                        .ThenInclude(m => m.SenderUser)
                    .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);
            }

            if (conv == null) return NotFound();

            // mark messages from the other party as read
            foreach (var m in conv.Messages!.Where(m => m.SenderUserId != userId && !m.IsRead))
            {
                m.IsRead = true;
            }
            await _db.SaveChangesAsync();

            return View(conv);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Send(int conversationId, string body)
        {
            if (string.IsNullOrWhiteSpace(body)) return RedirectToAction(nameof(Chat), new { id = conversationId });

            var userId = GetUserId();
            var conv = await _db.Conversations.FindAsync(conversationId);
            if (conv == null) return NotFound();

            var isPandit = await _db.Pandits.AnyAsync(p => p.UserId == userId && p.Id == conv.PanditId);
            var isUser = conv.UserId == userId;
            if (!isPandit && !isUser) return Forbid();

            _db.Messages.Add(new Message
            {
                ConversationId = conversationId,
                SenderUserId = userId,
                Body = body.Trim()
            });
            conv.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Chat), new { id = conversationId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Start(int panditId)
        {
            var userId = GetUserId();

            // pandits communicate among themselves via bookings; only users start conversations
            var existing = await _db.Conversations
                .FirstOrDefaultAsync(c => c.PanditId == panditId && c.UserId == userId);
            if (existing != null)
            {
                return RedirectToAction(nameof(Chat), new { id = existing.Id });
            }

            var pandit = await _db.Pandits.FindAsync(panditId);
            if (pandit == null) return NotFound();

            var recentBooking = await _db.Bookings
                .Where(b => b.PanditId == panditId && b.UserId == userId)
                .OrderByDescending(b => b.CreatedAt)
                .FirstOrDefaultAsync();

            var conv = new Conversation
            {
                PanditId = panditId,
                UserId = userId,
                Title = $"Booking with {pandit.FullName}",
                BookingId = recentBooking?.Id ?? 0
            };
            _db.Conversations.Add(conv);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Chat), new { id = conv.Id });
        }
    }
}
