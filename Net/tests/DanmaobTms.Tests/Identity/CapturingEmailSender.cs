using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Email;

namespace DanmaobTms.Tests.Identity;

public sealed class CapturingEmailSender : IEmailSender

{
    public List<EmailMessage> Messages { get; } = new List<EmailMessage>();

    public Task SendAsync(EmailMessage message, CancellationToken cancellationToken)
    {
        Messages.Add(message);
        return Task.CompletedTask;
    }
}
