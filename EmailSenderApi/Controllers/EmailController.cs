using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MimeKit;
using MimeKit.Text;

namespace EmailSenderApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmailController : ControllerBase
    {

        [HttpPost("sendEmail")]

        public IActionResult SendEmail(string body)
        {

            var email = new MimeMessage();
            email.From.Add(MailboxAddress.Parse("jordan.gerhold90@ethereal.email"));
            email.To.Add(MailboxAddress.Parse("jordan.gerhold90@ethereal.email"));

            var message = "<b>Hello,</b><br><br>This is a test email sent from the EmailSenderApi.<br><br>Best regards,<br>EmailSenderApi Team";
            email.Subject = "Testing  Email";
            email.Body = new TextPart(TextFormat.Html) { Text = body };

            using var smtp = new SmtpClient();
            smtp.Connect("smtp.ethereal.email", 587, SecureSocketOptions.StartTls);

            smtp.Authenticate("jordan.gerhold90@ethereal.email", "WcrMRM8SZRWUCsJRdZ");
            smtp.Send(new SmtpSendRequest(email));
            smtp.Disconnect(true);

            return Ok("mail sent");
        }


    }
}
