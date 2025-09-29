using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using aitools.Models;
using aitools.Data;
using Microsoft.EntityFrameworkCore;

namespace aitools.Services
{
    public interface IEmailService
    {
        Task<bool> SendAppointmentConfirmationAsync(Patient appointment);
        Task<List<EmailLog>> GetEmailLogsAsync();
        Task<bool> RetryFailedEmailsAsync();
    }

    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailService> _logger;
        private readonly AppDbContext _context;

        public EmailService(IConfiguration configuration, ILogger<EmailService> logger, AppDbContext context)
        {
            _configuration = configuration;
            _logger = logger;
            _context = context;
        }
        public async Task<bool> SendAppointmentConfirmationAsync(Patient appointment)
        {
            try
            {
                _logger.LogInformation("Starting email send to: {Email}", appointment.Email);

                var smtpSettings = _configuration.GetSection("SmtpSettings");
                var host = smtpSettings["Host"] ?? "smtp.gmail.com";
                var port = int.Parse(smtpSettings["Port"] ?? "587");
                var username = smtpSettings["Username"];
                var password = smtpSettings["Password"];
                var fromName = smtpSettings["FromName"] ?? "Medical Clinic";

                // Create simple text email first (no HTML)
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(fromName, username));
                message.To.Add(new MailboxAddress(appointment.PatientName, appointment.Email));
                message.Subject = "Appointment Confirmation - Medical Clinic";

                message.Body = new TextPart("plain")
                {
                    Text = $"Appointment Confirmation\n\n" +
                           $"Hello {appointment.PatientName},\n\n" +
                           $"Your appointment has been confirmed:\n" +
                           $"Doctor: {appointment.DoctorName}\n" +
                           $"Date: {appointment.AppointmentDate:MMMM dd, yyyy}\n" +
                           $"Time: {appointment.AppointmentTime:hh\\:mm}\n\n" +
                           $"Thank you for choosing our clinic!"
                };

                using var client = new MailKit.Net.Smtp.SmtpClient();

                // Remove OAuth2 authentication if not needed
                client.AuthenticationMechanisms.Remove("XOAUTH2");

                await client.ConnectAsync(host, port, SecureSocketOptions.StartTlsWhenAvailable);
                await client.AuthenticateAsync(username, password);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);

                _logger.LogInformation("Email sent successfully to: {Email}", appointment.Email);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send email to {Email}. Error: {ErrorMessage}",
                    appointment.Email, ex.Message);

                // Log detailed error information
                if (ex.InnerException != null)
                {
                    _logger.LogError("Inner exception: {InnerException}", ex.InnerException.Message);
                }

                return false;
            }
        }

        public async Task<List<EmailLog>> GetEmailLogsAsync()
        {
            return await _context.EmailLogs
                .Include(e => e.Patient)
                .OrderByDescending(e => e.CreatedAt)
                .ToListAsync();
        }

        public async Task<bool> RetryFailedEmailsAsync()
        {
            var failedEmails = await _context.EmailLogs
                .Where(e => e.Status == "Failed" && e.AttemptCount < 3)
                .Include(e => e.Patient)
                .ToListAsync();

            var successCount = 0;

            foreach (var emailLog in failedEmails)
            {
                if (emailLog.Patient != null)
                {
                    var success = await SendAppointmentConfirmationAsync(emailLog.Patient);
                    if (success) successCount++;
                }
            }

            return successCount > 0;
        }

        private string CreateAppointmentEmailTemplate(Patient appointment)
        {
            return $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); color: white; padding: 20px; text-align: center; border-radius: 10px 10px 0 0; }}
        .content {{ background: #f9f9f9; padding: 20px; border-radius: 0 0 10px 10px; }}
        .details {{ background: white; padding: 20px; border-radius: 5px; margin: 10px 0; }}
        .success-icon {{ color: #28a745; font-size: 48px; text-align: center; }}
        .footer {{ text-align: center; margin-top: 20px; color: #666; font-size: 12px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>Medical Clinic</h1>
            <p>Quality Healthcare Services</p>
        </div>
        
        <div class='content'>
            <div class='success-icon'>✅</div>
            <h2 style='text-align: center; color: #28a745;'>Appointment Confirmed!</h2>
            
            <div class='details'>
                <h3>Hello {appointment.PatientName},</h3>
                <p>Your appointment has been successfully booked. Here are your appointment details:</p>
                
                <table style='width: 100%; border-collapse: collapse;'>
                    <tr>
                        <td style='padding: 8px; border-bottom: 1px solid #eee;'><strong>Appointment ID:</strong></td>
                        <td style='padding: 8px; border-bottom: 1px solid #eee;'>{appointment.PatientId}</td>
                    </tr>
                    <tr>
                        <td style='padding: 8px; border-bottom: 1px solid #eee;'><strong>Doctor:</strong></td>
                        <td style='padding: 8px; border-bottom: 1px solid #eee;'>{appointment.DoctorName}</td>
                    </tr>
                    <tr>
                        <td style='padding: 8px; border-bottom: 1px solid #eee;'><strong>Date:</strong></td>
                        <td style='padding: 8px; border-bottom: 1px solid #eee;'>{appointment.AppointmentDate:MMMM dd, yyyy}</td>
                    </tr>
                    <tr>
                        <td style='padding: 8px; border-bottom: 1px solid #eee;'><strong>Time:</strong></td>
                        <td style='padding: 8px; border-bottom: 1px solid #eee;'>{appointment.AppointmentTime:hh\\:mm} hrs</td>
                    </tr>
                    <tr>
                        <td style='padding: 8px;'><strong>Status:</strong></td>
                        <td style='padding: 8px;'><span style='color: #28a745; font-weight: bold;'>Confirmed</span></td>
                    </tr>
                </table>
            </div>
        </div>
        
        <div class='footer'>
            <p>© 2024 Medical Clinic. All rights reserved.</p>
            <p>123 Health Street, Medical City | Phone: (555) 123-4567</p>
            <p>This is an automated message, please do not reply to this email.</p>
        </div>
    </div>
</body>
</html>";
        }
    }
}