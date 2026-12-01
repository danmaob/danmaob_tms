using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Email;
using DanmaobTms.Infrastructure.Email;
using Microsoft.Extensions.Options;
using Xunit;

namespace DanmaobTms.Tests.Email;

public sealed class LocalEmailSenderTests : IDisposable
{
    private readonly string _outbox;

    public LocalEmailSenderTests()
    {
        _outbox = Path.Combine(AppContext.BaseDirectory, "email-tests", Guid.NewGuid().ToString("N"));
    }

    public void Dispose()
    {
        if (Directory.Exists(_outbox))
        {
            Directory.Delete(_outbox, true);
        }
    }

    [Fact]
    public async Task Send_Message_WritesItToTheOutbox()
    {
        LocalEmailSender sender = CreateSender();
        EmailMessage message = new EmailMessage("ana@example.com", "Restablece tu acceso", "Usa este enlace.");

        await sender.SendAsync(message, CancellationToken.None);

        string file = Assert.Single(Directory.GetFiles(_outbox, "*.txt"));
        string content = await File.ReadAllTextAsync(file);
        Assert.Equal("To: ana@example.com\nSubject: Restablece tu acceso\n\nUsa este enlace.\n", content);
    }

    [Fact]
    public async Task Send_TwoMessages_WritesTwoFiles()
    {
        LocalEmailSender sender = CreateSender();

        await sender.SendAsync(new EmailMessage("ana@example.com", "Primero", "Uno."), CancellationToken.None);
        await sender.SendAsync(new EmailMessage("luis@example.com", "Segundo", "Dos."), CancellationToken.None);

        Assert.Equal(2, Directory.GetFiles(_outbox, "*.txt").Length);
    }

    private LocalEmailSender CreateSender()
    {
        return new LocalEmailSender(Options.Create(new LocalEmailOptions { OutboxPath = _outbox }));
    }
}
