using Microsoft.AspNetCore.Mvc;

namespace Chat.Web.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
