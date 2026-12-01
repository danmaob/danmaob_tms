using System;

namespace DanmaobTms.Application.Files;

public static class FileTypeDetector
{
    private static ReadOnlySpan<byte> PdfSignature => new byte[] { 0x25, 0x50, 0x44, 0x46, 0x2D };

    private static ReadOnlySpan<byte> PngSignature => new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };

    private static ReadOnlySpan<byte> JpegSignature => new byte[] { 0xFF, 0xD8, 0xFF };

    private static ReadOnlySpan<byte> XmlSignature => new byte[] { 0x3C, 0x3F, 0x78, 0x6D, 0x6C };

    private static ReadOnlySpan<byte> Utf8ByteOrderMark => new byte[] { 0xEF, 0xBB, 0xBF };

    public static FileType? Detect(ReadOnlySpan<byte> content)
    {
        if (content.StartsWith(PdfSignature))
        {
            return FileType.Pdf;
        }

        if (content.StartsWith(PngSignature))
        {
            return FileType.Png;
        }

        if (content.StartsWith(JpegSignature))
        {
            return FileType.Jpeg;
        }

        ReadOnlySpan<byte> text = content.StartsWith(Utf8ByteOrderMark) ? content.Slice(Utf8ByteOrderMark.Length) : content;
        if (text.StartsWith(XmlSignature))
        {
            return FileType.Xml;
        }

        return null;
    }
}
