using System;

namespace DanmaobTms.Application.Files;

public sealed class FileSaveResult
{
    private FileSaveResult(Guid fileId, FileType? detectedType, string? errorMessageKey)
    {
        FileId = fileId;
        DetectedType = detectedType;
        ErrorMessageKey = errorMessageKey;
    }

    public Guid FileId { get; }

    public FileType? DetectedType { get; }

    public string? ErrorMessageKey { get; }

    public bool Succeeded
    {
        get { return ErrorMessageKey is null; }
    }

    public static FileSaveResult Success(Guid fileId, FileType detectedType)
    {
        return new FileSaveResult(fileId, detectedType, null);
    }

    public static FileSaveResult Failure(string errorMessageKey)
    {
        return new FileSaveResult(Guid.Empty, null, errorMessageKey);
    }
}
