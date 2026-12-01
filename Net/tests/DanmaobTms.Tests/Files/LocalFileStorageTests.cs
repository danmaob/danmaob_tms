using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Files;
using DanmaobTms.Infrastructure.Files;
using Microsoft.Extensions.Options;
using Xunit;

namespace DanmaobTms.Tests.Files;

public sealed class LocalFileStorageTests : IDisposable
{
    private static readonly byte[] PdfContent = new byte[] { 0x25, 0x50, 0x44, 0x46, 0x2D, 0x31, 0x2E, 0x37, 0x0A, 0x25 };

    private static readonly FileType[] PdfOnly = new FileType[] { FileType.Pdf };

    private readonly DirectoryInfo _folder;

    public LocalFileStorageTests()
    {
        _folder = Directory.CreateDirectory(Path.Combine(AppContext.BaseDirectory, "file-storage-tests", Guid.NewGuid().ToString("N")));
    }

    public void Dispose()
    {
        _folder.Delete(true);
    }

    [Fact]
    public async Task Save_ThenOpenWithSameTenant_ReturnsSameContent()
    {
        LocalFileStorage storage = CreateStorage(1024);
        Guid tenantId = Guid.NewGuid();
        using MemoryStream content = new MemoryStream(PdfContent);

        FileSaveResult saved = await storage.SaveAsync(tenantId, content, PdfOnly, CancellationToken.None);
        using Stream? opened = await storage.OpenReadAsync(tenantId, saved.FileId, CancellationToken.None);

        Assert.True(saved.Succeeded);
        Assert.Equal(FileType.Pdf, saved.DetectedType);
        Assert.NotNull(opened);
        using MemoryStream copy = new MemoryStream();
        await opened.CopyToAsync(copy);
        Assert.Equal(PdfContent, copy.ToArray());
    }

    [Fact]
    public async Task Open_WithOtherTenant_ReturnsNull()
    {
        LocalFileStorage storage = CreateStorage(1024);
        Guid ownerId = Guid.NewGuid();
        Guid otherId = Guid.NewGuid();
        using MemoryStream content = new MemoryStream(PdfContent);
        FileSaveResult saved = await storage.SaveAsync(ownerId, content, PdfOnly, CancellationToken.None);

        using Stream? opened = await storage.OpenReadAsync(otherId, saved.FileId, CancellationToken.None);

        Assert.True(saved.Succeeded);
        Assert.Null(opened);
    }

    [Fact]
    public async Task Save_TypeNotAllowed_FailsWithoutWriting()
    {
        LocalFileStorage storage = CreateStorage(1024);
        using MemoryStream content = new MemoryStream(PdfContent);

        FileSaveResult saved = await storage.SaveAsync(Guid.NewGuid(), content, new FileType[] { FileType.Xml }, CancellationToken.None);

        Assert.False(saved.Succeeded);
        Assert.Equal(FileMessageKeys.TypeNotAllowed, saved.ErrorMessageKey);
        Assert.Empty(_folder.GetFiles("*", SearchOption.AllDirectories));
    }

    [Fact]
    public async Task Save_UnknownContent_FailsWithTypeNotAllowed()
    {
        LocalFileStorage storage = CreateStorage(1024);
        using MemoryStream content = new MemoryStream(new byte[] { 0x4D, 0x5A, 0x90, 0x00 });

        FileSaveResult saved = await storage.SaveAsync(Guid.NewGuid(), content, new FileType[] { FileType.Pdf, FileType.Xml, FileType.Jpeg, FileType.Png }, CancellationToken.None);

        Assert.False(saved.Succeeded);
        Assert.Equal(FileMessageKeys.TypeNotAllowed, saved.ErrorMessageKey);
        Assert.Empty(_folder.GetFiles("*", SearchOption.AllDirectories));
    }

    [Fact]
    public async Task Save_TooLarge_FailsWithoutWriting()
    {
        LocalFileStorage storage = CreateStorage(8);
        using MemoryStream content = new MemoryStream(PdfContent);

        FileSaveResult saved = await storage.SaveAsync(Guid.NewGuid(), content, PdfOnly, CancellationToken.None);

        Assert.False(saved.Succeeded);
        Assert.Equal(FileMessageKeys.TooLarge, saved.ErrorMessageKey);
        Assert.Empty(_folder.GetFiles("*", SearchOption.AllDirectories));
    }

    [Fact]
    public async Task Save_EmptyContent_Fails()
    {
        LocalFileStorage storage = CreateStorage(1024);
        using MemoryStream content = new MemoryStream();

        FileSaveResult saved = await storage.SaveAsync(Guid.NewGuid(), content, PdfOnly, CancellationToken.None);

        Assert.False(saved.Succeeded);
        Assert.Equal(FileMessageKeys.Empty, saved.ErrorMessageKey);
    }

    [Fact]
    public async Task Save_WithoutTenant_Throws()
    {
        LocalFileStorage storage = CreateStorage(1024);
        using MemoryStream content = new MemoryStream(PdfContent);

        await Assert.ThrowsAsync<ArgumentException>(() => storage.SaveAsync(Guid.Empty, content, PdfOnly, CancellationToken.None));
    }

    private LocalFileStorage CreateStorage(long maxFileSizeBytes)
    {
        return new LocalFileStorage(Options.Create(new LocalFileStorageOptions { RootPath = _folder.FullName, MaxFileSizeBytes = maxFileSizeBytes }));
    }
}
