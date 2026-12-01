using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Email;
using Microsoft.Extensions.Options;

namespace DanmaobTms.Infrastructure.Email;

public sealed class LocalEmailSender : IEmailSender
{
    private readonly LocalEmailOptions _options;

    public LocalEmailSender(IOptions<LocalEmailOptions> options)
    {
        _options = options.Value;
    }

    public async Task SendAsync(EmailMessage message, CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(_options.OutboxPath);
        string content = "To: " + message.To + "\n" + "Subject: " + message.Subject + "\n" + "\n" + message.Body + "\n";
        string path = Path.Combine(_options.OutboxPath, Guid.NewGuid().ToString("N") + ".txt");
        await File.WriteAllTextAsync(path, content, new UTF8Encoding(false), cancellationToken);
    }
}
