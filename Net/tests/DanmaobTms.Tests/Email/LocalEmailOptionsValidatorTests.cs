using System;
using DanmaobTms.Infrastructure.Email;
using Microsoft.Extensions.Options;
using Xunit;

namespace DanmaobTms.Tests.Email;

public sealed class LocalEmailOptionsValidatorTests
{
    [Fact]
    public void Validate_AbsoluteOutboxPath_Succeeds()
    {
        LocalEmailOptionsValidator validator = new LocalEmailOptionsValidator();
        LocalEmailOptions options = new LocalEmailOptions { OutboxPath = AppContext.BaseDirectory };

        ValidateOptionsResult result = validator.Validate(null, options);

        Assert.True(result.Succeeded);
    }

    [Fact]
    public void Validate_MissingOutboxPath_FailsNamingTheVariable()
    {
        LocalEmailOptionsValidator validator = new LocalEmailOptionsValidator();

        ValidateOptionsResult result = validator.Validate(null, new LocalEmailOptions());

        Assert.True(result.Failed);
        Assert.Contains("Email__OutboxPath", result.FailureMessage);
    }

    [Fact]
    public void Validate_RelativeOutboxPath_FailsNamingTheVariable()
    {
        LocalEmailOptionsValidator validator = new LocalEmailOptionsValidator();
        LocalEmailOptions options = new LocalEmailOptions { OutboxPath = "outbox" };

        ValidateOptionsResult result = validator.Validate(null, options);

        Assert.True(result.Failed);
        Assert.Contains("Email__OutboxPath", result.FailureMessage);
    }
}
