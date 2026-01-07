using System.Net;
using System.Net.Mail;

namespace BloodConnect_Jordan.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task SendCampaignRegistrationEmailAsync(string recipientEmail, string recipientName, string campaignName, DateTime campaignDate, string location)
        {
            try
            {
                var smtpSettings = _configuration.GetSection("EmailSettings");
                var smtpHost = smtpSettings["SmtpHost"];
                var smtpPort = int.Parse(smtpSettings["SmtpPort"] ?? "587");
                var senderEmail = smtpSettings["SenderEmail"];
                var senderName = smtpSettings["SenderName"];
                var username = smtpSettings["Username"];
                var password = smtpSettings["Password"];
                var enableSsl = bool.Parse(smtpSettings["EnableSsl"] ?? "true");

                using (var client = new SmtpClient(smtpHost, smtpPort))
                {
                    client.EnableSsl = enableSsl;
                    client.UseDefaultCredentials = false;
                    client.Credentials = new NetworkCredential(username, password);
                    client.DeliveryMethod = SmtpDeliveryMethod.Network;

                    var mailMessage = new MailMessage
                    {
                        From = new MailAddress(senderEmail, senderName),
                        Subject = $"Campaign Registration Confirmation - {campaignName}",
                        Body = GenerateEmailBody(recipientName, campaignName, campaignDate, location),
                        IsBodyHtml = true
                    };

                    mailMessage.To.Add(recipientEmail);

                    await client.SendMailAsync(mailMessage);
                    _logger.LogInformation($"Email sent successfully to {recipientEmail} for campaign: {campaignName}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to send email to {recipientEmail}");
                throw;
            }
        }

        public async Task SendCampaignCancellationEmailAsync(string recipientEmail, string recipientName, string campaignName, DateTime campaignDate)
        {
            try
            {
                var smtpSettings = _configuration.GetSection("EmailSettings");
                var smtpHost = smtpSettings["SmtpHost"];
                var smtpPort = int.Parse(smtpSettings["SmtpPort"] ?? "587");
                var senderEmail = smtpSettings["SenderEmail"];
                var senderName = smtpSettings["SenderName"];
                var username = smtpSettings["Username"];
                var password = smtpSettings["Password"];
                var enableSsl = bool.Parse(smtpSettings["EnableSsl"] ?? "true");

                using (var client = new SmtpClient(smtpHost, smtpPort))
                {
                    client.EnableSsl = enableSsl;
                    client.UseDefaultCredentials = false;
                    client.Credentials = new NetworkCredential(username, password);
                    client.DeliveryMethod = SmtpDeliveryMethod.Network;

                    var mailMessage = new MailMessage
                    {
                        From = new MailAddress(senderEmail, senderName),
                        Subject = $"Campaign Registration Cancelled - {campaignName}",
                        Body = GenerateCancellationEmailBody(recipientName, campaignName, campaignDate),
                        IsBodyHtml = true
                    };

                    mailMessage.To.Add(recipientEmail);

                    await client.SendMailAsync(mailMessage);
                    _logger.LogInformation($"Cancellation email sent successfully to {recipientEmail} for campaign: {campaignName}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to send cancellation email to {recipientEmail}");
                throw;
            }
        }

        private string GenerateEmailBody(string recipientName, string campaignName, DateTime campaignDate, string location)
        {
            return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background-color: #c41e3a; color: white; padding: 20px; text-align: center; border-radius: 5px 5px 0 0; }}
        .content {{ background-color: #f9f9f9; padding: 30px; border: 1px solid #ddd; }}
        .details {{ background-color: white; padding: 20px; margin: 20px 0; border-left: 4px solid #c41e3a; }}
        .details p {{ margin: 10px 0; }}
        .footer {{ background-color: #333; color: white; padding: 15px; text-align: center; font-size: 12px; border-radius: 0 0 5px 5px; }}
        .btn {{ display: inline-block; padding: 12px 30px; background-color: #c41e3a; color: white; text-decoration: none; border-radius: 5px; margin-top: 20px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>BloodConnect Jordan</h1>
        </div>
        <div class='content'>
            <h2>Campaign Registration Confirmed!</h2>
            <p>Dear {recipientName},</p>
            <p>Thank you for registering as a volunteer for our blood donation campaign. Your commitment to saving lives is greatly appreciated!</p>
            
            <div class='details'>
                <h3>Campaign Details:</h3>
                <p><strong>Campaign Name:</strong> {campaignName}</p>
                <p><strong>Date:</strong> {campaignDate:dddd, MMMM dd, yyyy}</p>
                <p><strong>Time:</strong> {campaignDate:hh:mm tt}</p>
                <p><strong>Location:</strong> {location}</p>
            </div>
            
            <h3>Important Reminders:</h3>
            <ul>
                <li>Please bring a valid ID on the day of donation</li>
                <li>Ensure you have eaten a proper meal before donating</li>
                <li>Stay hydrated - drink plenty of water</li>
                <li>Get adequate rest the night before</li>
                <li>Avoid heavy exercise 24 hours before donation</li>
            </ul>
            
            <p>If you have any questions or need to cancel your registration, please contact us as soon as possible.</p>
            
            <p style='margin-top: 30px;'>Thank you for making a difference!</p>
            <p><strong>BloodConnect Jordan Team</strong></p>
        </div>
        <div class='footer'>
            <p>&copy; {DateTime.Now.Year} BloodConnect Jordan. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";
        }

        private string GenerateCancellationEmailBody(string recipientName, string campaignName, DateTime campaignDate)
        {
            return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background-color: #c41e3a; color: white; padding: 20px; text-align: center; border-radius: 5px 5px 0 0; }}
        .content {{ background-color: #f9f9f9; padding: 30px; border: 1px solid #ddd; }}
        .details {{ background-color: white; padding: 20px; margin: 20px 0; border-left: 4px solid #666; }}
        .details p {{ margin: 10px 0; }}
        .footer {{ background-color: #333; color: white; padding: 15px; text-align: center; font-size: 12px; border-radius: 0 0 5px 5px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>BloodConnect Jordan</h1>
        </div>
        <div class='content'>
            <h2>Registration Cancelled</h2>
            <p>Dear {recipientName},</p>
            <p>This email confirms that your registration for the following campaign has been cancelled:</p>
            
            <div class='details'>
                <h3>Campaign Details:</h3>
                <p><strong>Campaign Name:</strong> {campaignName}</p>
                <p><strong>Date:</strong> {campaignDate:dddd, MMMM dd, yyyy}</p>
                <p><strong>Time:</strong> {campaignDate:hh:mm tt}</p>
            </div>
            
            <p>We're sorry you can't make it to this campaign. We hope to see you at future blood donation events!</p>
            <p>You can always register for other upcoming campaigns through our website.</p>
            
            <p style='margin-top: 30px;'>Thank you for your interest in saving lives!</p>
            <p><strong>BloodConnect Jordan Team</strong></p>
        </div>
        <div class='footer'>
            <p>&copy; {DateTime.Now.Year} BloodConnect Jordan. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";
        }
    }
}
