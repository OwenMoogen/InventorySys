using Microsoft.AspNetCore.Identity.UI.Services;
using System.Net.Mail;
using System.Net;
using Microsoft.CodeAnalysis.FlowAnalysis;

namespace MonitoringList.Services
{
    public class EmailSender: IEmailSender
    {
        // Our private configuration variables
        private string userName;
        private string password;

        // Get our parameterized configuration
        public EmailSender()
        {
            this.userName = "support@mtgoldsms.com";
            this.password = "nXupw0eC798K";
        }

        // Use our configuration to send the email by using SmtpClient
        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            MailMessage message = new MailMessage();
            message.From = new MailAddress(userName);
            message.To.Add(new MailAddress(email));
            message.Subject = subject;
            message.Body = htmlMessage;
            message.IsBodyHtml = true;

            var smtpClient = new SmtpClient("smtp.zoho.com")
            {
                Port = 587,
                Credentials = new NetworkCredential(userName, password),
                EnableSsl = true
            };

            return smtpClient.SendMailAsync(message);
        }
    }
}
