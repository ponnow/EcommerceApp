using Microsoft.AspNetCore.Mvc;

namespace EcommerceApp.Admin.Controllers;

public class DashboardController : Controller
{
    public IActionResult Index() => View();
}

