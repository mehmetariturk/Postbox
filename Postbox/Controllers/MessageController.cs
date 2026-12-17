using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Postbox.Controllers
{
    [Authorize]
    public class MessageController : Controller
    {
        public IActionResult Inbox()
        {
            return View();
        }
    }
}
