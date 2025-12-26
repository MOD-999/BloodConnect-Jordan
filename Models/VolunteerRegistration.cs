namespace BloodConnectJordan.Models
{
    public sealed class VolunteerRegistration
    {
        public int RegistrationId { get; set; }
        public int UserId { get; private set; }
        public int CampaignId { get; private set; }
        public User? User { get; set; } //Foreign key navigation property
        public Campaign? Campaign { get; set; } //Foreign key navigation property
        public DateTime RegisteredAt { get; private set; }

        public VolunteerRegistration(int userId, int campaignId)
        {
            if (userId <= 0) throw new ArgumentOutOfRangeException(nameof(userId));

            if (campaignId <= 0) throw new ArgumentOutOfRangeException(nameof(campaignId));

            UserId = userId;
            CampaignId = campaignId;
            RegisteredAt = DateTime.UtcNow;
        }
    }
}