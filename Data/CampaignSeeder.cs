using BloodConnectJordan.Models;
using Microsoft.EntityFrameworkCore;

namespace BloodConnectJordan.Data
{
    public static class CampaignSeeder
    {
        public static async Task SeedCampaignsAsync(AppDbContext context)
        {
            // Check if campaigns already exist
            if (await context.Campaigns.AnyAsync())
            {
                return; // Database has been seeded
            }

            var baseDate = DateTime.Now.AddDays(7); // Start campaigns a week from now

            var campaigns = new List<Campaign>
            {
                new Campaign(
                    "Emergency Blood Drive - Amman",
                    "Urgent need for blood donations to support emergency cases at King Hussein Medical Center. All blood types needed.",
                    baseDate,
                    "Amman",
                    "King Hussein Medical Center",
                    new[] { "A+", "A-", "B+", "B-", "O+", "O-", "AB+", "AB-" }
                ),

                new Campaign(
                    "Thalassemia Support Campaign",
                    "Monthly blood collection drive to support thalassemia patients requiring regular transfusions.",
                    baseDate.AddDays(2),
                    "Amman",
                    "Queen Alia Heart Institute",
                    new[] { "O-", "A-", "B-" }
                ),

                new Campaign(
                    "Cancer Patients Support Drive",
                    "Blood donation campaign to help cancer patients undergoing chemotherapy at King Hussein Cancer Center.",
                    baseDate.AddDays(5),
                    "Amman",
                    "King Hussein Cancer Center",
                    new[] { "O+", "O-", "A+", "A-" }
                ),

                new Campaign(
                    "Irbid City Blood Drive",
                    "Community blood donation event at Princess Basma Teaching Hospital serving northern region patients.",
                    baseDate.AddDays(7),
                    "Irbid",
                    "Princess Basma Teaching Hospital",
                    new[] { "O+", "A+", "B+" }
                ),

                new Campaign(
                    "Zarqa Emergency Reserve",
                    "Building emergency blood reserve for Zarqa Governmental Hospital to handle trauma cases.",
                    baseDate.AddDays(10),
                    "Zarqa",
                    "Zarqa Governmental Hospital",
                    new[] { "O+", "O-", "A+" }
                ),

                new Campaign(
                    "Aqaba Summer Blood Campaign",
                    "Summer blood donation drive at Prince Hashem Military Hospital to maintain adequate blood supply.",
                    baseDate.AddDays(14),
                    "Aqaba",
                    "Prince Hashem Military Hospital",
                    new[] { "A+", "B+", "O+", "AB+" }
                ),

                new Campaign(
                    "Ramadan Blood Donation Drive",
                    "Special Ramadan campaign encouraging blood donations to help patients during the holy month.",
                    baseDate.AddDays(21),
                    "Amman",
                    "Al-Bashir Hospital",
                    new[] { "A+", "A-", "B+", "B-", "O+", "O-", "AB+", "AB-" }
                ),

                new Campaign(
                    "University Students Blood Drive",
                    "Blood donation campaign targeting university students at Jordan University Hospital.",
                    baseDate.AddDays(28),
                    "Amman",
                    "Jordan University Hospital",
                    new[] { "O+", "A+", "B+", "AB+" }
                ),

                new Campaign(
                    "Karak Regional Blood Campaign",
                    "Regional blood collection drive serving Karak Governmental Hospital and surrounding areas.",
                    baseDate.AddDays(35),
                    "Karak",
                    "Karak Governmental Hospital",
                    new[] { "O+", "A+", "B+" }
                ),

                new Campaign(
                    "Salt City Health Initiative",
                    "Community health initiative with blood donation component at Salt Governmental Hospital.",
                    baseDate.AddDays(42),
                    "Salt",
                    "Salt Governmental Hospital",
                    new[] { "A+", "O+", "B+" }
                ),

                new Campaign(
                    "Ma'an Desert Region Drive",
                    "Blood donation campaign serving the southern desert region at Ma'an Governmental Hospital.",
                    baseDate.AddDays(49),
                    "Ma'an",
                    "Ma'an Governmental Hospital",
                    new[] { "O+", "A+", "B+", "AB+" }
                ),

                new Campaign(
                    "Madaba Heritage Blood Drive",
                    "Cultural and health event combining heritage celebration with blood donation.",
                    baseDate.AddDays(56),
                    "Madaba",
                    "Madaba Governmental Hospital",
                    new[] { "O+", "A+", "O-" }
                ),

                new Campaign(
                    "Jerash Ancient City Campaign",
                    "Blood donation campaign during Jerash Festival supporting local hospital needs.",
                    baseDate.AddDays(63),
                    "Jerash",
                    "Jerash Governmental Hospital",
                    new[] { "A+", "B+", "O+", "AB+" }
                ),

                new Campaign(
                    "Ajloun Green Mountain Drive",
                    "Environmental and health initiative with blood donation at Ajloun Governmental Hospital.",
                    baseDate.AddDays(70),
                    "Ajloun",
                    "Ajloun Governmental Hospital",
                    new[] { "O+", "A+", "B+" }
                ),

                new Campaign(
                    "Mafraq Border Region Support",
                    "Critical blood supply campaign for Mafraq Governmental Hospital serving border communities.",
                    baseDate.AddDays(77),
                    "Mafraq",
                    "Mafraq Governmental Hospital",
                    new[] { "O+", "O-", "A+", "A-" }
                ),

                new Campaign(
                    "Tafilah Highland Health Drive",
                    "Blood donation campaign for highland region residents at Tafilah Governmental Hospital.",
                    baseDate.AddDays(84),
                    "Tafilah",
                    "Tafilah Governmental Hospital",
                    new[] { "A+", "B+", "O+" }
                ),

                new Campaign(
                    "Children's Hospital Special Drive",
                    "Dedicated blood donation campaign for pediatric patients at Amman Pediatric Hospital.",
                    baseDate.AddDays(91),
                    "Amman",
                    "Amman Pediatric Hospital",
                    new[] { "O-", "A-", "B-", "AB-" }
                ),

                new Campaign(
                    "Road Safety Blood Reserve",
                    "Building blood reserve for road accident victims at Prince Faisal Hospital.",
                    baseDate.AddDays(98),
                    "Amman",
                    "Prince Faisal Hospital",
                    new[] { "O+", "O-", "A+", "A-", "B+", "B-" }
                ),

                new Campaign(
                    "Maternal Health Blood Drive",
                    "Blood collection supporting maternal and newborn care at Princess Rahma Hospital.",
                    baseDate.AddDays(105),
                    "Irbid",
                    "Princess Rahma Hospital",
                    new[] { "O+", "A+", "O-", "A-" }
                ),

                new Campaign(
                    "Military Hospital Annual Drive",
                    "Annual blood donation campaign at Royal Medical Services Hospital for military personnel and families.",
                    baseDate.AddDays(112),
                    "Amman",
                    "Royal Medical Services Hospital",
                    new[] { "A+", "B+", "O+", "AB+", "O-" }
                ),

                new Campaign(
                    "Red Crescent Partnership Campaign",
                    "Joint campaign with Jordan Red Crescent to build national blood reserve.",
                    baseDate.AddDays(119),
                    "Amman",
                    "Jordan Red Crescent Blood Bank",
                    new[] { "A+", "A-", "B+", "B-", "O+", "O-", "AB+", "AB-" }
                ),

                new Campaign(
                    "Youth Volunteer Blood Drive",
                    "Youth-led initiative encouraging first-time donors at Al-Karak Community Center.",
                    baseDate.AddDays(126),
                    "Karak",
                    "Al-Karak Community Health Center",
                    new[] { "O+", "A+", "B+" }
                ),

                new Campaign(
                    "Corporate Social Responsibility Drive",
                    "Business community blood donation event at Specialty Hospital supporting employee engagement.",
                    baseDate.AddDays(133),
                    "Amman",
                    "Specialty Hospital",
                    new[] { "A+", "B+", "O+", "AB+" }
                ),

                new Campaign(
                    "National Blood Donor Day",
                    "Annual celebration of blood donors with collection drive at National Blood Bank.",
                    baseDate.AddDays(140),
                    "Amman",
                    "National Blood Transfusion Center",
                    new[] { "A+", "A-", "B+", "B-", "O+", "O-", "AB+", "AB-" }
                ),

                new Campaign(
                    "Winter Health Preparedness",
                    "Pre-winter blood collection campaign to prepare for seasonal health challenges.",
                    baseDate.AddDays(147),
                    "Amman",
                    "Islamic Hospital",
                    new[] { "O+", "A+", "B+", "AB+", "O-", "A-" }
                )
            };

            await context.Campaigns.AddRangeAsync(campaigns);
            await context.SaveChangesAsync();
        }
    }
}
