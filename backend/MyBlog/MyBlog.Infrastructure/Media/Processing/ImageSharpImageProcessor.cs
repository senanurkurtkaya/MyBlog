using MyBlog.Business.Media.Processing;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;

namespace MyBlog.Infrastructure.Media.Processing
{
    public class ImageSharpImageProcessor : IImageProcessor
    {
        public async Task<ProcessedImageResult> ProcessAsync(
            Stream content,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(content);
            cancellationToken.ThrowIfCancellationRequested();

            if (!content.CanSeek)
            {
                throw new ArgumentException(
                    "Görsel akışı yeniden konumlandırılabilir olmalıdır.",
                    nameof(content));
            }

            try
            {
                content.Position = 0;

                var imageInfo = await Image.IdentifyAsync(
                    content, cancellationToken);

                var formatName = imageInfo.Metadata.DecodedImageFormat?.Name;
                var allowedFormats = new[] { "JPEG", "PNG", "WEBP", "GIF" };

                if (!allowedFormats.Contains(
                    formatName, StringComparer.OrdinalIgnoreCase))
                {
                    throw new ArgumentException(
                        "Desteklenmeyen görsel türü. Yalnızca JPG, PNG, WebP ve GIF yüklenebilir.",
                        nameof(content));
                }

                var pixelCount = (long)imageInfo.Width * imageInfo.Height;

                if (pixelCount > 40_000_000)
                {
                    throw new ArgumentException(
                        "Görsel en fazla 40 milyon piksel olabilir.",
                        nameof(content));
                }

                content.Position = 0;

                if (string.Equals(
                    formatName, "GIF", StringComparison.OrdinalIgnoreCase))
                {
                    using var gifOutput = new MemoryStream();
                    await content.CopyToAsync(gifOutput, cancellationToken);

                    return new ProcessedImageResult
                    {
                        Content = gifOutput.ToArray(),
                        ContentType = "image/gif",
                        Extension = ".gif",
                        Width = imageInfo.Width,
                        Height = imageInfo.Height
                    };
                }

                using var image = await Image.LoadAsync(
                    content, cancellationToken);

                image.Mutate(context => context.AutoOrient());
                image.Metadata.ExifProfile = null;

                if (image.Width > 2560 || image.Height > 2560)
                {
                    var resizeOptions = new ResizeOptions
                    {
                        Size = new Size(2560, 2560),
                        Mode = ResizeMode.Max
                    };

                    image.Mutate(context => context.Resize(resizeOptions));
                }

                using var output = new MemoryStream();
                await image.SaveAsWebpAsync(output, cancellationToken);

                return new ProcessedImageResult
                {
                    Content = output.ToArray(),
                    ContentType = "image/webp",
                    Extension = ".webp",
                    Width = image.Width,
                    Height = image.Height
                };
            }
            catch (UnknownImageFormatException exception)
            {
                throw new ArgumentException(
                    "Dosya türü tanınamadı. JPG, PNG, WebP veya GIF yükleyin. HEIC desteklenmiyor; JPG olarak dışa aktarın.",
                    nameof(content),
                    exception);
            }
            catch (InvalidImageContentException exception)
            {
                throw new ArgumentException(
                    "Görsel dosyası bozuk veya geçersiz.",
                    nameof(content),
                    exception);
            }
        }
    }
}