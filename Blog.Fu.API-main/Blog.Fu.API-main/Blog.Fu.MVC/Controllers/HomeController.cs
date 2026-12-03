using Blog.Fu.MVC.Models;

using Microsoft.AspNetCore.Mvc;

using System.Diagnostics;

namespace Blog.Fu.MVC.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class HomeController : Controller
{


    public HomeController()
    {
    }

    public IActionResult Index(ILogger<HomeController> logger)
    {

        logger.Log(LogLevel.Information, "Œ“ «Àß∏Á");
        return View();

    }
    [HttpPost]
    public IActionResult GetData([FromBody] string name)
    {
        return Ok(name);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}