using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TimeChatApp.Controllers
{
    // ================== Chat Controller ==================
    // Controller responsible for rendering chat views
    // [Authorize] attribute ensures only authenticated users can access this controller
    [Authorize]
    public class ChatController : Controller
    {
        // ================== Index Action ==================
        // Returns the main chat page (Index.cshtml)
        public IActionResult Index()
        {
            return View();
        }
    }
}
