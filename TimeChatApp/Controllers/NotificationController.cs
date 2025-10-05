using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TimeChatApp.Data;
using TimeChatApp.Models;

namespace YourProject.Controllers
{
    // ================== Notification Controller ==================
    // Controller responsible for managing notifications for logged-in users
    public class NotificationController : Controller
    {
        private readonly ApplicationDbContext _context;

        // ================== Constructor ==================
        // Injects the ApplicationDbContext to access database tables
        public NotificationController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ================== Index Action ==================
        // Retrieves the list of notifications for the current user
        // Orders notifications by creation date descending
        public async Task<IActionResult> Index()
        {
            var userId = User.Identity.Name;
            var notifications = await _context.Notifications
                                              .Where(n => n.UserId == userId)
                                              .OrderByDescending(n => n.CreatedAt)
                                              .ToListAsync();
            return View(notifications);
        }

        // ================== Create Action ==================
        // Handles creating a new notification for the current user
        [HttpPost]
        public async Task<IActionResult> Create(string title, string message)
        {
            var userId = User.Identity.Name;
            var notification = new Notification
            {
                UserId = userId,
                Title = title,
                Message = message
            };
            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();
            return Ok(notification);
        }

        // ================== MarkAsRead Action ==================
        // Marks a specific notification as read
        [HttpPost]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var notification = await _context.Notifications.FindAsync(id);
            if (notification == null) return NotFound();
            notification.IsRead = true;
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
