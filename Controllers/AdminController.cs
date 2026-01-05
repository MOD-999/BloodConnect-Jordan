using Microsoft.AspNetCore.Mvc;
using BloodConnectJordan.Data;
using BloodConnectJordan.Models;
using Microsoft.EntityFrameworkCore;
using BloodConnect_Jordan.ViewModels;
using Microsoft.AspNetCore.Authorization;

namespace BloodConnect_Jordan.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Dashboard()
        {
            var viewModel = new AdminDashboardViewModel(_context);
            return View(viewModel);
        }

        // CREATE - GET
        public IActionResult CreateCampaign()
        {
            return View();
        }

        // CREATE - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateCampaign(string campaignName, string description, DateTime? campaignDate, string city, string centerName, string[] requiredBloodTypes)
        {
            if (string.IsNullOrWhiteSpace(campaignName) ||
                string.IsNullOrWhiteSpace(description) ||
                string.IsNullOrWhiteSpace(city) ||
                string.IsNullOrWhiteSpace(centerName))
            {
                ModelState.AddModelError(string.Empty, "All fields are required.");
                return View();
            }

            if (!campaignDate.HasValue || campaignDate.Value == default(DateTime))
            {
                ModelState.AddModelError(nameof(campaignDate), "Campaign date is required.");
                return View();
            }

            // Check if campaign date is in the past
            if (campaignDate.Value < DateTime.Now)
            {
                ModelState.AddModelError(nameof(campaignDate), "Campaign date cannot be in the past.");
                return View();
            }

            if (requiredBloodTypes == null || requiredBloodTypes.Length == 0)
            {
                ModelState.AddModelError(nameof(requiredBloodTypes), "Please select at least one blood type.");
                return View();
            }

            var bloodTypes = requiredBloodTypes
                .Select(bt => bt.Trim().ToUpperInvariant())
                .Where(bt => !string.IsNullOrWhiteSpace(bt))
                .ToArray();

            if (bloodTypes.Length == 0)
            {
                ModelState.AddModelError(nameof(requiredBloodTypes), "Provide at least one required blood type.");
                return View();
            }

            try
            {
                var campaign = new Campaign(campaignName, description, campaignDate.Value, city, centerName, bloodTypes);
                _context.Campaigns.Add(campaign);
                _context.SaveChanges();
            }
            catch (System.Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View();
            }

            return RedirectToAction(nameof(Dashboard));
        }

        // UPDATE - GET
        public IActionResult EditCampaign(int id)
        {
            var campaign = _context.Campaigns.FirstOrDefault(c => c.CampaignId == id);
            if (campaign == null) return NotFound();
            return View(campaign);
        }

        // UPDATE - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditCampaign(int id, string campaignName, string description, DateTime? campaignDate, string city, string centerName, string[] requiredBloodTypes)
        {
            var campaign = _context.Campaigns.FirstOrDefault(c => c.CampaignId == id);
            if (campaign == null) return NotFound();

            if (string.IsNullOrWhiteSpace(campaignName) ||
                string.IsNullOrWhiteSpace(description) ||
                string.IsNullOrWhiteSpace(city) ||
                string.IsNullOrWhiteSpace(centerName))
            {
                ModelState.AddModelError(string.Empty, "All fields are required.");
                return View(campaign);
            }

            if (!campaignDate.HasValue || campaignDate.Value == default(DateTime))
            {
                ModelState.AddModelError(nameof(campaignDate), "Campaign date is required.");
                return View(campaign);
            }

            // Check if campaign date is in the past
            if (campaignDate.Value < DateTime.Now)
            {
                ModelState.AddModelError(nameof(campaignDate), "Campaign date cannot be in the past.");
                return View(campaign);
            }

            if (requiredBloodTypes == null || requiredBloodTypes.Length == 0)
            {
                ModelState.AddModelError(nameof(requiredBloodTypes), "Please select at least one blood type.");
                return View(campaign);
            }

            var bloodTypes = requiredBloodTypes
                .Select(bt => bt.Trim().ToUpperInvariant())
                .Where(bt => !string.IsNullOrWhiteSpace(bt))
                .ToArray();

            if (bloodTypes.Length == 0)
            {
                ModelState.AddModelError(nameof(requiredBloodTypes), "Provide at least one required blood type.");
                return View(campaign);
            }

            try
            {
                campaign.UpdateName(campaignName);
                campaign.UpdateDescription(description);
                campaign.UpdateDate(campaignDate.Value);
                campaign.UpdateCity(city);
                campaign.UpdateCenterName(centerName);
                campaign.UpdateRequiredBloodTypes(bloodTypes);

                _context.Campaigns.Update(campaign);
                _context.SaveChanges();
            }
            catch (System.Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(campaign);
            }

            return RedirectToAction(nameof(Dashboard));
        }

        // DELETE - GET (confirmation page)
        public IActionResult DeleteCampaign(int id)
        {
            var campaign = _context.Campaigns.FirstOrDefault(c => c.CampaignId == id);
            if (campaign == null) return NotFound();
            return View(campaign);
        }

        // DELETE - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteCampaignConfirmed(int id)
        {
            var campaign = _context.Campaigns.FirstOrDefault(c => c.CampaignId == id);
            if (campaign == null) return NotFound();

            _context.Campaigns.Remove(campaign);
            _context.SaveChanges();

            return RedirectToAction(nameof(Dashboard));
        }
    }
}