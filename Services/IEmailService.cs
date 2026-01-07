namespace BloodConnect_Jordan.Services
{
    public interface IEmailService
    {
        Task SendCampaignRegistrationEmailAsync(string recipientEmail, string recipientName, string campaignName, DateTime campaignDate, string location);
        Task SendCampaignCancellationEmailAsync(string recipientEmail, string recipientName, string campaignName, DateTime campaignDate);
    }
}
