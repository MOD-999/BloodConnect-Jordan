using Microsoft.AspNetCore.Mvc;
using BloodConnectJordan.Data;
using BloodConnectJordan.Models;
using Microsoft.EntityFrameworkCore;
using BloodConnect_Jordan.ViewModels;

namespace BloodConnect_Jordan.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;
        private readonly AdminDashboardViewModel _viewModel;
        

        public AdminController(AppDbContext context)
        {
            _context = context;
            _viewModel = new AdminDashboardViewModel(_context);
        }

        public IActionResult Dashboard()
        {
            return View(_viewModel);
        }

        public IActionResult CreateCampaign()
        {
            return View();
        }

        public IActionResult EditCampaign(int id)
        {
            var campaign = _context.Campaigns.FirstOrDefault(c => c.CampaignId == id);
            return View(campaign);
        }

        public IActionResult DeleteCampaign(int id)
        {
            var campaign = _context.Campaigns.FirstOrDefault(c => c.CampaignId == id);
            return View(campaign);
        }
    }
}
