using EmailSenderApi.DTO;
using EmailSenderApi.EmailService;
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
        private readonly IEmailService emailService;

        public EmailController(IEmailService emailService)
        {
            this.emailService = emailService;
        }

        [HttpPost("sendEmail")]

        public IActionResult SendEmail(RequestDTO request)
        {
            var result = emailService.SendEmail(request);


            return Ok("mail sent");
        }


    }
}
