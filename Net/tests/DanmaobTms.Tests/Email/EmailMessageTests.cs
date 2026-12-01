using System;
using DanmaobTms.Application.Email;
using Xunit;

namespace DanmaobTms.Tests.Email;

public sealed class EmailMessageTests
{
    [Fact]
    public void Constructor_ValidValues_KeepsThem()
    {
        EmailMessage message = new EmailMessage("ana@example.com", "Restablece tu acceso", "Usa este enlace.");

        Assert.Equal("ana@example.com", message.To);
        Assert.Equal("Restablece tu acceso", message.Subject);
        Assert.Equal("Usa este enlace.", message.Body);
    }

    [Fact]
    public void Constructor_InvalidRecipient_Throws()
    {
        Assert.Throws<ArgumentException>(() => new EmailMessage("not-an-address", "Asunto", "Cuerpo"));
        Assert.Throws<ArgumentException>(() => new EmailMessage("Ana <ana@example.com>", "Asunto", "Cuerpo"));
    }

    [Fact]
    public void Constructor_SubjectWithLineBreak_Throws()
    {
        Assert.Throws<ArgumentException>(() => new EmailMessage("ana@example.com", "Asunto\nBcc: otro@example.com", "Cuerpo"));
    }

    [Fact]
    public void Constructor_BlankBody_Throws()
    {
        Assert.Throws<ArgumentException>(() => new EmailMessage("ana@example.com", "Asunto", " "));
    }
}
