using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using BloodConnect_Jordan.Models;
using BloodConnect_Jordan.ViewModels;
using BloodConnectJordan.Data;

namespace BloodConnect_Jordan.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var stats = new HomeStatsViewModel
        {
            TotalRegisteredUsers = _context.Users.Count(u => u.Role == "User"),
            TotalCampaignRegistrations = _context.VolunteerRegistrations.Count(),
            TotalActiveCampaigns = _context.Campaigns.Count(c => c.CampaignDate >= DateTime.Now)
        };

        return View(stats);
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
