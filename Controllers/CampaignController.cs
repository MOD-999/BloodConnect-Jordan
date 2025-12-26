using Microsoft.AspNetCore.Mvc;
using BloodConnectJordan.Data;
using BloodConnectJordan.Models;
using System.Linq;

namespace BloodConnect_Jordan.Controllers
{
    public class CampaignController : Controller
    {
        private readonly AppDbContext _context;

        public CampaignController(AppDbContext context)
        {
            _context = context;
        }

        // READ - list
        public IActionResult Index(string searchName, string filterLocation, string filterBloodType)
        {
            var campaigns = _context.Campaigns.ToList();

            ViewBag.AllCampaigns = campaigns;
            ViewBag.SearchName = searchName;
            ViewBag.FilterLocation = filterLocation;
            ViewBag.FilterBloodType = filterBloodType;

            return View(campaigns);
        }

        // READ - details
        public IActionResult Details(int id)
        {
            var campaign = _context.Campaigns.FirstOrDefault(c => c.CampaignId == id);

            if (campaign == null)
            {
                return NotFound();
            }

            return View(campaign);
        }


        // REGISTER - GET (shows a simple register page; create a VolunteerRegistration on POST)
        public IActionResult Register(int id)
        {
            var campaign = _context.Campaigns.FirstOrDefault(c => c.CampaignId == id);
            if (campaign == null) return NotFound();
            return View(campaign);
        }

        // REGISTER - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RegisterConfirmed(int campaignId, int userId)
        {
            var campaign = _context.Campaigns.FirstOrDefault(c => c.CampaignId == campaignId);
            if (campaign == null) return NotFound();

            var user = _context.Users.FirstOrDefault(u => u.UserId == userId);
            if (user == null) return BadRequest("User not found. Provide a valid userId or integrate authentication.");

            try
            {
                var registration = new VolunteerRegistration(userId, campaignId);
                _context.VolunteerRegistrations.Add(registration);
                _context.SaveChanges();
            }
            catch (System.Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return RedirectToAction(nameof(Details), new { id = campaignId });
            }

            return RedirectToAction(nameof(Details), new { id = campaignId });
        }
    }
}
