namespace FastKart101.Migrations.Abstraction;

public interface IEmailService
{
    Task SendEmailAsync(string email, string subject, string body);


}
