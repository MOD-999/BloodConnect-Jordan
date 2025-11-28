namespace BloodConnectJordan.Models
{
    public sealed class VolunteerRegistration
    {
        public int RegistrationId { get; private set; }
        public int UserId { get; private set; }
        public int CampaignId { get; private set; }
        public User? User { get; set; } //Foreign key navigation property
        public Campaign? Campaign { get; set; } //Foreign key navigation property
        public DateTime RegisteredAt { get; private set; }
        public string? Notes { get; private set; } = null;
        public VolunteerRegistration(int registrationId, int userId, int campaignId, string notes)
        {
            if (registrationId <= 0) throw new ArgumentOutOfRangeException(nameof(registrationId));

            if (userId <= 0) throw new ArgumentOutOfRangeException(nameof(userId));

            if (campaignId <= 0) throw new ArgumentOutOfRangeException(nameof(campaignId));

            RegistrationId = registrationId;
            UserId = userId;
            CampaignId = campaignId;
            Notes = notes?.Trim();
            RegisteredAt = DateTime.UtcNow;
        }
        public void UpdateNotes(string newNotes)
        {
            Notes = string.IsNullOrWhiteSpace(newNotes) ? null : newNotes.Trim();
        }
    }
}