using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Files;
using Microsoft.Extensions.Options;

namespace DanmaobTms.Infrastructure.Files;

public sealed class LocalFileStorage : IFileStorage
{
    private readonly LocalFileStorageOptions _options;

    public LocalFileStorage(IOptions<LocalFileStorageOptions> options)
    {
        _options = options.Value;
    }

    public async Task<FileSaveResult> SaveAsync(Guid tenantId, Stream content, IReadOnlyCollection<FileType> allowedTypes, CancellationToken cancellationToken)
    {
        RequireTenant(tenantId);
        byte[]? bytes = await ReadWithLimitAsync(content, _options.MaxFileSizeBytes, cancellationToken);
        if (bytes is null)
        {
            return FileSaveResult.Failure(FileMessageKeys.TooLarge);
        }

        if (bytes.Length == 0)
        {
            return FileSaveResult.Failure(FileMessageKeys.Empty);
        }

        FileType? detectedType = FileTypeDetector.Detect(bytes);
        if (detectedType is null || !allowedTypes.Contains(detectedType.Value))
        {
            return FileSaveResult.Failure(FileMessageKeys.TypeNotAllowed);
        }

        Guid fileId = Guid.NewGuid();
        string folder = TenantFolder(tenantId);
        Directory.CreateDirectory(folder);
        await File.WriteAllBytesAsync(Path.Combine(folder, fileId.ToString("N")), bytes, cancellationToken);
        return FileSaveResult.Success(fileId, detectedType.Value);
    }

    public Task<Stream?> OpenReadAsync(Guid tenantId, Guid fileId, CancellationToken cancellationToken)
    {
        RequireTenant(tenantId);
        cancellationToken.ThrowIfCancellationRequested();
        string path = Path.Combine(TenantFolder(tenantId), fileId.ToString("N"));
        if (!File.Exists(path))
        {
            return Task.FromResult<Stream?>(null);
        }

        Stream stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        return Task.FromResult<Stream?>(stream);
    }

    private static void RequireTenant(Guid tenantId)
    {
        if (tenantId == Guid.Empty)
        {
            throw new ArgumentException("A tenant is required.", nameof(tenantId));
        }
    }

    private static async Task<byte[]?> ReadWithLimitAsync(Stream content, long maxBytes, CancellationToken cancellationToken)
    {
        using MemoryStream buffer = new MemoryStream();
        byte[] chunk = new byte[81920];
        int read = await content.ReadAsync(chunk, cancellationToken);
        while (read > 0)
        {
            if (buffer.Length + read > maxBytes)
            {
                return null;
            }

            buffer.Write(chunk, 0, read);
            read = await content.ReadAsync(chunk, cancellationToken);
        }

        return buffer.ToArray();
    }

    private string TenantFolder(Guid tenantId)
    {
        return Path.Combine(_options.RootPath, tenantId.ToString("N"));
    }
}
