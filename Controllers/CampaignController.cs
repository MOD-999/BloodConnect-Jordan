using Microsoft.AspNetCore.Mvc;
using BloodConnectJordan.Data;
using BloodConnectJordan.Models;

namespace BloodConnect_Jordan.Controllers
{
    public class CampaignController : Controller
    {
        private readonly AppDbContext _context;

        public CampaignController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string searchName, string filterLocation, string filterBloodType)
        {
            var campaigns = _context.Campaigns.ToList();
            
            //if (!campaigns.Any())
            //{
            //    var sampleCampaigns = new List<Campaign>
            //    {
            //        new Campaign(1, "Urgent Blood Drive - Amman", "Critical need for blood donations at King Hussein Medical Center", "King Hussein Medical Center, Amman", new[] { "O+", "A+", "B+" }),
            //        new Campaign(2, "Community Blood Donation", "Regular blood donation event to support local hospitals", "Irbid Medical Complex", new[] { "O-", "AB+" }),
            //        new Campaign(3, "Emergency Campaign", "Support patients in need during emergency situations", "Zarqa Government Hospital", new[] { "A-", "B-" })
            //    };

            //    _context.Campaigns.AddRange(sampleCampaigns);
            //    _context.SaveChanges();
            //    campaigns = sampleCampaigns;
            //}

            ViewBag.AllCampaigns = _context.Campaigns.ToList();
            ViewBag.SearchName = searchName;
            ViewBag.FilterLocation = filterLocation;
            ViewBag.FilterBloodType = filterBloodType;

            return View(campaigns);
        }

        public IActionResult Details(int id)
        {
            var campaign = _context.Campaigns.FirstOrDefault(c => c.CampaignId == id);
            
            if (campaign == null)
            {
                return NotFound();
            }

            return View(campaign);
        }
    }
}
