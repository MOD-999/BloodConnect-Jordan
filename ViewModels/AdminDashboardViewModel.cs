using BloodConnectJordan.Data;
using BloodConnectJordan.Models;
using Microsoft.EntityFrameworkCore;

namespace BloodConnect_Jordan.ViewModels
{
    public class AdminDashboardViewModel
    {
        private readonly AppDbContext _context;

        public List<Campaign> Campaigns { get; set; }
        public List<User> Donors { get; set; }
        public List<VolunteerRegistration> Registrations { get; set; }

        public AdminDashboardViewModel(AppDbContext context)
        {
            _context = context;
            Campaigns = _context.Campaigns.ToList();
            Donors = _context.Users.Where(u => !string.IsNullOrEmpty(u.BloodType)).ToList();
            Registrations = _context.VolunteerRegistrations
                .Include(vr => vr.User)
                .Include(vr => vr.Campaign)
                .ToList();
        }
    }


}
