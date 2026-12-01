using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace DanmaobTms.Application.Files;

public interface IFileStorage
{
    public Task<FileSaveResult> SaveAsync(Guid tenantId, Stream content, IReadOnlyCollection<FileType> allowedTypes, CancellationToken cancellationToken);

    public Task<Stream?> OpenReadAsync(Guid tenantId, Guid fileId, CancellationToken cancellationToken);
}
