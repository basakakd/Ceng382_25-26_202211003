using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace PixelEats.Services
{
    public class EmailService
    {
        public void SendEmail(string toEmail, string subject, string body)
        {
            var email = new MimeMessage();

            email.From.Add(new MailboxAddress("PixelEats", "pixeleats.project@gmail.com"));
            email.To.Add(MailboxAddress.Parse(toEmail));
            email.Subject = subject;

            email.Body = new TextPart("plain")
            {
                Text = body
            };

            using var smtp = new SmtpClient();

            smtp.Connect("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
            smtp.Authenticate("pixeleats.project@gmail.com", "ogufizbirppzaavx");
            smtp.Send(email);
            smtp.Disconnect(true);
        }
    }
}