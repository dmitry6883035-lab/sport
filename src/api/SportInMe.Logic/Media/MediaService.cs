using System.IO.Compression;
using Microsoft.EntityFrameworkCore;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.Processing;
using SportInMe.Data.Db;
using SportInMe.Logic.Media;

namespace SportInMe.Logic.Media;

public sealed class MediaService(AppDbContext db)
{
    public async Task<(byte[] Body, string ContentType)?> GetImageAsync(int imageId, LegacyImageSize size, CancellationToken ct)
    {
        var media = await db.LegacyMedia.AsNoTracking().FirstOrDefaultAsync(x => x.Id == imageId, ct);
        if (media is null) return null;

        var fileInfo = await db.LegacyFileInfos.AsNoTracking().FirstOrDefaultAsync(x => x.Id == media.FileInfoId, ct);
        if (fileInfo is null || !int.TryParse(fileInfo.FileId, out var fileId)) return null;

        var file = await db.LegacyFiles.AsNoTracking().FirstOrDefaultAsync(x => x.Id == fileId, ct);
        if (file is null || file.Body.Length == 0) return null;

        var body = UnzipIfNeeded(file.Body, file.Extension, fileInfo.Extension);
        var contentType = ResolveContentType(fileInfo.MimeType, fileInfo.Extension, file.Extension);
        var (maxWidth, maxHeight) = size.GetMaxSize();

        if (!IsImageExtension(fileInfo.Extension) && !IsImageExtension(file.Extension))
            return (body, contentType);

        try
        {
            using var image = Image.Load(body);
            ResizeIfNeeded(image, maxWidth, maxHeight);

            await using var output = new MemoryStream();
            if (IsJpeg(contentType, fileInfo.Extension, file.Extension))
            {
                var quality = size == LegacyImageSize.PhotoLarge ? 85 : 95;
                await image.SaveAsJpegAsync(output, new JpegEncoder { Quality = quality }, ct);
                return (output.ToArray(), "image/jpeg");
            }

            await image.SaveAsPngAsync(output, new PngEncoder(), ct);
            return (output.ToArray(), "image/png");
        }
        catch
        {
            return (body, contentType);
        }
    }

    private static byte[] UnzipIfNeeded(byte[] body, string fileExtension, string infoExtension)
    {
        if (!string.Equals(fileExtension, "zip", StringComparison.OrdinalIgnoreCase)
            || string.Equals(fileExtension, infoExtension, StringComparison.OrdinalIgnoreCase))
        {
            return body;
        }

        using var archive = new ZipArchive(new MemoryStream(body), ZipArchiveMode.Read);
        var entry = archive.Entries.FirstOrDefault();
        if (entry is null) return body;

        using var entryStream = entry.Open();
        using var output = new MemoryStream();
        entryStream.CopyTo(output);
        return output.ToArray();
    }

    private static void ResizeIfNeeded(Image image, int maxWidth, int maxHeight)
    {
        if (image.Width <= maxWidth && image.Height <= maxHeight) return;

        var widthRatio = (double)image.Width / maxWidth;
        var heightRatio = (double)image.Height / maxHeight;
        var ratio = Math.Max(widthRatio, heightRatio);
        var targetWidth = Math.Max(1, (int)Math.Round(image.Width / ratio));
        var targetHeight = Math.Max(1, (int)Math.Round(image.Height / ratio));
        image.Mutate(ctx => ctx.Resize(targetWidth, targetHeight));
    }

    private static string ResolveContentType(string mimeType, string infoExtension, string fileExtension)
    {
        if (!string.IsNullOrWhiteSpace(mimeType) && mimeType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
            return mimeType;

        var extension = string.IsNullOrWhiteSpace(infoExtension) ? fileExtension : infoExtension;
        return extension.ToLowerInvariant() switch
        {
            "jpg" or "jpeg" => "image/jpeg",
            "gif" => "image/gif",
            "png" => "image/png",
            _ => "application/octet-stream"
        };
    }

    private static bool IsImageExtension(string extension) =>
        extension.Equals("jpg", StringComparison.OrdinalIgnoreCase)
        || extension.Equals("jpeg", StringComparison.OrdinalIgnoreCase)
        || extension.Equals("png", StringComparison.OrdinalIgnoreCase)
        || extension.Equals("gif", StringComparison.OrdinalIgnoreCase);

    private static bool IsJpeg(string contentType, string infoExtension, string fileExtension) =>
        contentType.Equals("image/jpeg", StringComparison.OrdinalIgnoreCase)
        || infoExtension.Equals("jpg", StringComparison.OrdinalIgnoreCase)
        || infoExtension.Equals("jpeg", StringComparison.OrdinalIgnoreCase)
        || fileExtension.Equals("jpg", StringComparison.OrdinalIgnoreCase)
        || fileExtension.Equals("jpeg", StringComparison.OrdinalIgnoreCase);
}
