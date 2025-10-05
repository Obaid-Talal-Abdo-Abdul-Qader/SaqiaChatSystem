using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TimeChatApp.Hubs;
using TimeChatApp.Data;

var builder = WebApplication.CreateBuilder(args);

// ================== Database Configuration ==================
// Get connection string from appsettings.json and configure Entity Framework Core
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                       ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// ================== Identity Configuration ==================
// Add ASP.NET Core Identity for authentication and user management
builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddEntityFrameworkStores<ApplicationDbContext>();

// ================== MVC Controllers and Views ==================
builder.Services.AddControllersWithViews();

// ================== SignalR Real-Time Communication ==================
builder.Services.AddSignalR();

var app = builder.Build();

// ================== Middleware for Development/Production ==================
if (app.Environment.IsDevelopment())
{
    // Show migration and database errors in development
    app.UseMigrationsEndPoint();
}
else
{
    // Global error handler and HSTS for production
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// ================== Middleware Pipeline ==================
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication(); // Enable authentication (Identity)
app.UseAuthorization();  // Enable authorization (roles, policies, etc.)

// ================== Route Mapping ==================
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

// ================== SignalR Hub Endpoint ==================
// Map the ChatHub to "/chathub" for real-time chat communication
app.MapHub<ChatHub>("/chathub");

app.Run();
