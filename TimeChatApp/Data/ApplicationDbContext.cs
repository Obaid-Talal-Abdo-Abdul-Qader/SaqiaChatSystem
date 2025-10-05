using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TimeChatApp.Models;

namespace TimeChatApp.Data
{
    // ================== Application Database Context ==================
    // This class represents the database context for the application
    // Inherits from IdentityDbContext to include ASP.NET Core Identity tables
    public class ApplicationDbContext : IdentityDbContext
    {
        // ================== Constructor ==================
        // Passes DbContext options to the base IdentityDbContext
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // ================== Chat Rooms Table ==================
        // Stores chat room information
        public DbSet<ChatRoom> ChatRooms { get; set; }

        // ================== Chat Messages Table ==================
        // Stores chat messages with user, room, message, and timestamp
        public DbSet<ChatMessage> ChatMessages { get; set; }

        // ================== Notifications Table ==================
        // Stores notifications for users
        public DbSet<Notification> Notifications { get; set; }
    }
}
