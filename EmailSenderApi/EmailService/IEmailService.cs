using EmailSenderApi.DTO;

namespace EmailSenderApi.EmailService
{
    public interface IEmailService
    {
        string SendEmail(RequestDTO request);

    }
}
