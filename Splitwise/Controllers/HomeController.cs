using Microsoft.AspNetCore.Mvc;

namespace Splitwise.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}