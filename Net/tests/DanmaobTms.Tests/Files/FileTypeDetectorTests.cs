using System.Text;
using DanmaobTms.Application.Files;
using Xunit;

namespace DanmaobTms.Tests.Files;

public sealed class FileTypeDetectorTests
{
    [Fact]
    public void Detect_PdfSignature_ReturnsPdf()
    {
        byte[] content = Encoding.ASCII.GetBytes("%PDF-1.7\n");

        FileType? detected = FileTypeDetector.Detect(content);

        Assert.Equal(FileType.Pdf, detected);
    }

    [Fact]
    public void Detect_XmlWithAndWithoutByteOrderMark_ReturnsXml()
    {
        byte[] plain = Encoding.ASCII.GetBytes("<?xml version=\"1.0\" encoding=\"UTF-8\"?><a/>");
        byte[] withMark = new byte[] { 0xEF, 0xBB, 0xBF, 0x3C, 0x3F, 0x78, 0x6D, 0x6C, 0x20 };

        Assert.Equal(FileType.Xml, FileTypeDetector.Detect(plain));
        Assert.Equal(FileType.Xml, FileTypeDetector.Detect(withMark));
    }

    [Fact]
    public void Detect_JpegAndPngSignatures_ReturnTheirTypes()
    {
        byte[] jpeg = new byte[] { 0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x10 };
        byte[] png = new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00 };

        Assert.Equal(FileType.Jpeg, FileTypeDetector.Detect(jpeg));
        Assert.Equal(FileType.Png, FileTypeDetector.Detect(png));
    }

    [Fact]
    public void Detect_UnknownContent_ReturnsNull()
    {
        byte[] text = Encoding.ASCII.GetBytes("<html><body></body></html>");
        byte[] executable = new byte[] { 0x4D, 0x5A, 0x90, 0x00 };

        Assert.Null(FileTypeDetector.Detect(text));
        Assert.Null(FileTypeDetector.Detect(executable));
    }
}
