using System;
using DanmaobTms.Infrastructure.Files;
using Microsoft.Extensions.Options;
using Xunit;

namespace DanmaobTms.Tests.Files;

public sealed class LocalFileStorageOptionsValidatorTests
{
    [Fact]
    public void Validate_AbsoluteRootPath_Succeeds()
    {
        LocalFileStorageOptionsValidator validator = new LocalFileStorageOptionsValidator();
        LocalFileStorageOptions options = new LocalFileStorageOptions { RootPath = AppContext.BaseDirectory };

        ValidateOptionsResult result = validator.Validate(null, options);

        Assert.True(result.Succeeded);
    }

    [Fact]
    public void Validate_MissingRootPath_FailsNamingTheVariable()
    {
        LocalFileStorageOptionsValidator validator = new LocalFileStorageOptionsValidator();

        ValidateOptionsResult result = validator.Validate(null, new LocalFileStorageOptions());

        Assert.True(result.Failed);
        Assert.Contains("FileStorage__RootPath", result.FailureMessage);
    }

    [Fact]
    public void Validate_RelativeRootPath_FailsNamingTheVariable()
    {
        LocalFileStorageOptionsValidator validator = new LocalFileStorageOptionsValidator();
        LocalFileStorageOptions options = new LocalFileStorageOptions { RootPath = "files" };

        ValidateOptionsResult result = validator.Validate(null, options);

        Assert.True(result.Failed);
        Assert.Contains("FileStorage__RootPath", result.FailureMessage);
    }

    [Fact]
    public void Validate_NonPositiveMaxFileSize_FailsNamingTheVariable()
    {
        LocalFileStorageOptionsValidator validator = new LocalFileStorageOptionsValidator();
        LocalFileStorageOptions options = new LocalFileStorageOptions { RootPath = AppContext.BaseDirectory, MaxFileSizeBytes = 0 };

        ValidateOptionsResult result = validator.Validate(null, options);

        Assert.True(result.Failed);
        Assert.Contains("FileStorage__MaxFileSizeBytes", result.FailureMessage);
    }
}
