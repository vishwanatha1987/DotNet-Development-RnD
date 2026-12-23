using Microsoft.AspNetCore.Mvc;
using NextTestApp.Models;

namespace NextTestApp.Controllers;

public sealed class LoginController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View(new LoginViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Index(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        model.Message = "Demo form submitted. Authentication is not configured.";
        return View(model);
    }
}
