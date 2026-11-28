using MyBlog.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBlog.Domain.Models.Media
{
    public class MediaFile
    {
        public Guid Id { get;private set; }
        public string OriginalFileName { get; private set; }
        public string StorageKey { get; private set; }
        public string ContentType { get; private set; }
        public long SizeInBytes { get; private set; }

        public string? AltText { get; private set; }
        public int? Width { get; private set; }
        public int? Height { get; private set; }
        public string Sha256 { get; private set; } = string.Empty;
        public MediaKind Kind { get; private set; }
        public DateTime CreatedAtUtc { get; private set; }
        public DateTime? UpdatedAtUtc { get; private set; }



        public MediaFile(string originalFileName, string storageKey, string contentType,long sizeInBytes, string? altText, int? width,int? height,string sha256, MediaKind kind)
        {
            if (string.IsNullOrWhiteSpace(originalFileName))
            {
                throw new ArgumentException("Dosya Adı Boş Olamaz.",nameof(originalFileName));
            }
            if (string.IsNullOrWhiteSpace(storageKey))
            {
                throw new ArgumentException("Depolama anahtarı boş olamaz.", nameof(storageKey));
            }
            if (string.IsNullOrWhiteSpace(contentType))
            {
                throw new ArgumentException("Dosya Türü Boş olamaz.",nameof(contentType));
            }
            if(sizeInBytes <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(sizeInBytes),"Dosya boyutu sıfırdan büyük olmalıdır.");
            }
            if (string.IsNullOrWhiteSpace(sha256))
            {
                throw new ArgumentException("Dosya hash değeri boş olamaz.", nameof(sha256));
            }
            
            var normalizedSha256 =sha256.Trim().ToLowerInvariant();
            if(normalizedSha256.Length != 64)
            {
                throw new ArgumentException("Dosya hash değeri 64 karakter olmalıdır", nameof(sha256));
            }

            if(normalizedSha256.Any(character => !Uri.IsHexDigit(character)))
            {
                throw new ArgumentException("Dosya hash değeri yalnızca hexadecimal karakterler içermelidir.", nameof(sha256));
            }

            if(!Enum.IsDefined(kind))
            {
                throw new ArgumentException("Geçersiz medya türü.", nameof(kind));
            }
            if (kind == MediaKind.Image )
            {
                if(!width.HasValue || width.Value <= 0)
                {
                    throw new ArgumentException("Görsel genişliği sıfırdan büyük olmalıdır.", nameof(width));
                }

                if(!height.HasValue || height.Value <= 0)
                {
                    throw new ArgumentException("Görsel yüksekliği sıfırdan büyük olmalıdır.", nameof(height));
                }
            }

            if (kind == MediaKind.Pdf)
            {
                if(width.HasValue || height.HasValue)
                {
                    throw new ArgumentException("PDF dosyalarında genişlik ve yükseklik boş olmalıdır.");
                }
            }

            Id = Guid.NewGuid();
            OriginalFileName = originalFileName.Trim();
            StorageKey = storageKey.Trim();
            ContentType = contentType.Trim();
            SizeInBytes = sizeInBytes;
            Width = width;
            Height = height;
            Sha256 = normalizedSha256;
            Kind = kind;

            if (string.IsNullOrWhiteSpace(altText))
            {
                AltText = null; 
            }
            else
            {
                AltText = altText.Trim();
            }
            CreatedAtUtc = DateTime.UtcNow;
        }

        public void ChangeAltText(string? altText)
        {
            if (string.IsNullOrWhiteSpace(altText))
            {
                AltText = null;
                
            }
            else
            {
                AltText = altText.Trim();
            }
            UpdatedAtUtc = DateTime.UtcNow;
        }
    }
}
