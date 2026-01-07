using Microsoft.AspNetCore.Mvc;
using BloodConnectJordan.Data;
using BloodConnectJordan.Models;
using System.Linq;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using BloodConnect_Jordan.Services;

namespace BloodConnect_Jordan.Controllers
{
    public class CampaignController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IEmailService _emailService;

        public CampaignController(AppDbContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        // READ - list
        public IActionResult Index(string searchName, string filterCity, string filterBloodType)
        {
            var campaigns = _context.Campaigns.ToList();

            ViewBag.AllCampaigns = campaigns;
            ViewBag.SearchName = searchName;
            ViewBag.FilterCity = filterCity;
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

            // Check if user is already registered
            if (User.Identity?.IsAuthenticated == true)
            {
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var isRegistered = _context.VolunteerRegistrations
                    .Any(vr => vr.CampaignId == id && vr.UserId == userId);
                ViewBag.IsRegistered = isRegistered;
            }
            else
            {
                ViewBag.IsRegistered = false;
            }

            return View(campaign);
        }

        // REGISTER - GET (shows a simple register page)
        [Authorize]
        public IActionResult Register(int id)
        {
            var campaign = _context.Campaigns.FirstOrDefault(c => c.CampaignId == id);
            if (campaign == null) return NotFound();

            // Check if already registered
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var isRegistered = _context.VolunteerRegistrations
                .Any(vr => vr.CampaignId == id && vr.UserId == userId);

            if (isRegistered)
            {
                TempData["ErrorMessage"] = "You are already registered for this campaign.";
                return RedirectToAction(nameof(Details), new { id });
            }

            return View(campaign);
        }

        // REGISTER - POST
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegisterConfirmed(int campaignId)
        {
            var campaign = _context.Campaigns.FirstOrDefault(c => c.CampaignId == campaignId);
            if (campaign == null) return NotFound();

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            // Check if already registered
            var isRegistered = _context.VolunteerRegistrations
                .Any(vr => vr.CampaignId == campaignId && vr.UserId == userId);

            if (isRegistered)
            {
                TempData["ErrorMessage"] = "You are already registered for this campaign.";
                return RedirectToAction(nameof(Details), new { id = campaignId });
            }

            try
            {
                var registration = new VolunteerRegistration(userId, campaignId);
                _context.VolunteerRegistrations.Add(registration);
                _context.SaveChanges();

                // Get user details for email
                var user = _context.Users.FirstOrDefault(u => u.UserId == userId);
                if (user != null)
                {
                    try
                    {
                        // Send confirmation email
                        await _emailService.SendCampaignRegistrationEmailAsync(
                            user.Email,
                            user.Name,
                            campaign.CampaignName,
                            campaign.CampaignDate,
                            $"{campaign.CenterName}, {campaign.City}"
                        );
                    }
                    catch (Exception emailEx)
                    {
                        // Log email error but don't fail the registration
                        Console.WriteLine($"Failed to send email: {emailEx.Message}");
                    }
                }

                TempData["SuccessMessage"] = "Successfully registered for the campaign! A confirmation email has been sent.";
            }
            catch (System.Exception ex)
            {
                TempData["ErrorMessage"] = $"An error occurred: {ex.Message}";
                return RedirectToAction(nameof(Details), new { id = campaignId });
            }

            return RedirectToAction(nameof(Details), new { id = campaignId });
        }

        // VIEW MY REGISTRATIONS
        [Authorize]
        public IActionResult MyRegistrations()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            
            var registrations = _context.VolunteerRegistrations
                .Include(vr => vr.Campaign)
                .Where(vr => vr.UserId == userId)
                .OrderByDescending(vr => vr.RegisteredAt)
                .ToList();

            return View(registrations);
        }

        // CANCEL REGISTRATION - GET CONFIRMATION
        [Authorize]
        public IActionResult CancelRegistrationConfirm(int id)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            
            var registration = _context.VolunteerRegistrations
                .Include(vr => vr.Campaign)
                .FirstOrDefault(vr => vr.RegistrationId == id && vr.UserId == userId);

            if (registration == null)
            {
                TempData["ErrorMessage"] = "Registration not found.";
                return RedirectToAction(nameof(MyRegistrations));
            }

            if (registration.Campaign != null && registration.Campaign.CampaignDate < DateTime.Now)
            {
                TempData["ErrorMessage"] = "Cannot cancel registration for a completed campaign.";
                return RedirectToAction(nameof(MyRegistrations));
            }

            return View(registration);
        }

        // CANCEL REGISTRATION - POST
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelRegistration(int registrationId)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            
            var registration = _context.VolunteerRegistrations
                .Include(vr => vr.Campaign)
                .Include(vr => vr.User)
                .FirstOrDefault(vr => vr.RegistrationId == registrationId && vr.UserId == userId);

            if (registration == null)
            {
                TempData["ErrorMessage"] = "Registration not found.";
                return RedirectToAction(nameof(MyRegistrations));
            }

            if (registration.Campaign != null && registration.Campaign.CampaignDate < DateTime.Now)
            {
                TempData["ErrorMessage"] = "Cannot cancel registration for a completed campaign.";
                return RedirectToAction(nameof(MyRegistrations));
            }

            try
            {
                _context.VolunteerRegistrations.Remove(registration);
                _context.SaveChanges();

                if (registration.User != null && registration.Campaign != null)
                {
                    try
                    {
                        await _emailService.SendCampaignCancellationEmailAsync(
                            registration.User.Email,
                            registration.User.Name,
                            registration.Campaign.CampaignName,
                            registration.Campaign.CampaignDate
                        );
                    }
                    catch (Exception emailEx)
                    {
                        Console.WriteLine($"Failed to send cancellation email: {emailEx.Message}");
                    }
                }

                TempData["SuccessMessage"] = "Registration cancelled successfully.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"An error occurred: {ex.Message}";
            }

            return RedirectToAction(nameof(MyRegistrations));
        }
    }
}
