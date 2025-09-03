using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Chat.Web.Controllers;

[Authorize]
public class ChatController : Controller
{
    public IActionResult Room()
    {
        return View();
    }
}