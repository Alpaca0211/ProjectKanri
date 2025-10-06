using Microsoft.AspNetCore.Identity.UI.Services;
using System.Threading.Tasks;

namespace WebApplication1.Services;

public class DummyEmailSender : IEmailSender
{
    private readonly ILogger<DummyEmailSender> _logger;
    public DummyEmailSender(ILogger<DummyEmailSender> logger){ _logger=logger; }
    public Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        _logger.LogInformation("[DummyEmail] To:{Email} Subject:{Subject} BodyLength:{Length}", email, subject, htmlMessage.Length);
        return Task.CompletedTask;
    }
}

