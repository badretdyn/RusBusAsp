using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

[Route("/")]
public class HomeController : Controller
{
    private readonly IWebHostEnvironment _env;

    public HomeController(IWebHostEnvironment env)
    {
        _env = env;
    }

    [HttpGet]
    public IActionResult SendIndexPage()
    {
        return PhysicalFile(
            Path.Combine(_env.WebRootPath, "index.html"),
            "text/html");
    }

    [HttpGet("index")]
    public IActionResult SendIndexPageAlias()
    {
        return SendIndexPage();
    }

    [HttpGet("reglog")]
    public IActionResult SendReglogPage()
    {
        return PhysicalFile(
            Path.Combine(_env.WebRootPath, "reglog.html"),
            "text/html");
    }

    [HttpGet("profile")]
    public IActionResult SendProfilePage()
    {
        return PhysicalFile(
            Path.Combine(_env.WebRootPath, "profile.html"),
            "text/html");
    }

    [HttpGet("adminpanel")]
    public IActionResult SendAdminpanelPage()
    {
        return PhysicalFile(
            Path.Combine(_env.WebRootPath, "adminpanel.html"),
            "text/html");
    }


    [HttpGet("buy")]
    public IActionResult SendBuyPage()
    {
        return PhysicalFile(
            Path.Combine(_env.WebRootPath, "buy.html"),
            "text/html");
    }
}