using MyBlog.Business.Media.Dtos;
using MyBlog.Business.Media.Processing;
using MyBlog.Business.Media.Storage;
using MyBlog.Data.Exceptions;
using MyBlog.Data.Repositories.Media;
using MyBlog.Data.UnitOfWork;
using MyBlog.Domain.Enums;
using MyBlog.Domain.Models.Media;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mime;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;


namespace MyBlog.Business.Media
{
    public class MediaService : IMediaService
    {
        private readonly IMediaRepository _mediaRepository;
        private readonly IFileStorage _fileStorage;
        private readonly IImageProcessor _imageProcessor;
        private readonly IUnitOfWork _unitOfWork;

        public MediaService(IMediaRepository mediaRepository ,IFileStorage fileStorage ,IImageProcessor imageProcessor ,IUnitOfWork unitOfWork)
        {
            _mediaRepository = mediaRepository;
            _fileStorage = fileStorage;
            _imageProcessor = imageProcessor;
            _unitOfWork = unitOfWork;
        }
        public async Task<MediaFileDto> UploadAsync(Stream content, string originalFileName, string? altText, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(content);
            cancellationToken.ThrowIfCancellationRequested();
            if (string.IsNullOrWhiteSpace(originalFileName))
            {
                throw new ArgumentException("Dosya Adı Boş Olamaz",nameof(originalFileName));
            }
            altText = altText?.Trim();
            if (altText != null && altText.Length > 500)
            {
                throw new ArgumentException("Alt metin en fazla 500 karakter olabilir.",nameof(altText));
            }
            if (!content.CanRead)
            {
                throw new ArgumentException("Dosya içerigi okunabilir olmalıdır.",nameof(content));
            }

            const long maxUploadBytes=20L * 1024 *1024;
            using var uploadBuffer = new MemoryStream();
            var buffer = new byte[81920];
            int bytesRead;
            bytesRead = await content.ReadAsync(buffer.AsMemory(), cancellationToken);

            while (bytesRead > 0 )
            {
               if (uploadBuffer.Length + bytesRead > maxUploadBytes)
                {
                    throw new ArgumentException("Dosya boyutu 20 MB sınırını aşamaz.", nameof(content));
                }

                await uploadBuffer.WriteAsync(buffer.AsMemory(0 ,bytesRead), cancellationToken);
                bytesRead = await content.ReadAsync(buffer.AsMemory(), cancellationToken);

            }

            if (uploadBuffer.Length == 0)
            {
                throw new ArgumentException("Boş dosya yüklenemez.", nameof(content));
            }
            var fileBytes = uploadBuffer.ToArray();
            var isPdf = fileBytes.Length >= 5 && Encoding.ASCII.GetString(fileBytes, 0, 5) == "%PDF-";

            if (!isPdf && fileBytes.Length > 10L * 1024 *1024 )
            {
                throw new ArgumentException("Görsel boyutu 10MB sınırını aşamaz", nameof(content));
            }

            var hashBytes = SHA256.HashData(fileBytes);
            var sha256 = Convert.ToHexString(hashBytes).ToLowerInvariant();
            var existingMedia = await _mediaRepository.GetBySha256Async(sha256, cancellationToken);

            if (existingMedia != null)
            {
                return new MediaFileDto
                {
                    Id = existingMedia.Id,
                    OriginalFileName = existingMedia.OriginalFileName,
                    Url = "/media/" + existingMedia.StorageKey,
                    ContentType = existingMedia.ContentType,
                    SizeInBytes = existingMedia.SizeInBytes,
                    AltText = existingMedia.AltText,
                    Width = existingMedia.Width,
                    Height = existingMedia.Height,
                    Kind = existingMedia.Kind,
                    CreatedAtUtc = existingMedia.CreatedAtUtc,
                };
            }
            byte[] storedBytes;
            string contentType;
            string extension;
            int? width;
            int? height;
            MediaKind kind;

            if (isPdf)
            {
                storedBytes = fileBytes;
                contentType = "application/pdf";
                extension = ".pdf";
                width = null;
                height = null;
                kind = MediaKind.Pdf;

            }
            else
            {
                uploadBuffer.Position = 0;
                var processedImage = await _imageProcessor.ProcessAsync(uploadBuffer, cancellationToken);
                storedBytes = processedImage.Content;
                contentType = processedImage.ContentType;
                extension = processedImage.Extension;
                width = processedImage.Width;
                height = processedImage.Height;
                kind = MediaKind.Image;

            }

            var safeOriginalFileName = Path.GetFileName(originalFileName.Trim());
            if (string.IsNullOrWhiteSpace(safeOriginalFileName) || safeOriginalFileName.Length > 255)
            {
                throw new ArgumentException("Dosya adı boş olamaz ve 255 karakteri aşamaz.",nameof(originalFileName));
            }
            var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(safeOriginalFileName);
            var fileSlug = CreateFileSlug(fileNameWithoutExtension);
            var uniqueId = Guid.NewGuid().ToString("N");
            var now = DateTime.UtcNow;
            var storageKey = $"{now:yyyy/MM}/{uniqueId}-{fileSlug}{extension}";

            var mediaFile = new MediaFile(safeOriginalFileName, storageKey, contentType, storedBytes.LongLength, altText, width, height, sha256, kind);
            using var storedStream = new MemoryStream(storedBytes, false);
            await _fileStorage.SaveAsync(storageKey , storedStream,cancellationToken);
            try
            {
                _mediaRepository.Add(mediaFile);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (DuplicateMediaHashException)
            {
                _mediaRepository.Detach(mediaFile);

                await _fileStorage.DeleteAsync(
                    storageKey, CancellationToken.None);

                existingMedia = await _mediaRepository.GetBySha256Async(
                    sha256, CancellationToken.None);

                if (existingMedia == null)
                {
                    throw;
                }

                return new MediaFileDto
                {
                    Id = existingMedia.Id,
                    OriginalFileName = existingMedia.OriginalFileName,
                    Url = "/media/" + existingMedia.StorageKey,
                    ContentType = existingMedia.ContentType,
                    SizeInBytes = existingMedia.SizeInBytes,
                    AltText = existingMedia.AltText,
                    Width = existingMedia.Width,
                    Height = existingMedia.Height,
                    Kind = existingMedia.Kind,
                    CreatedAtUtc = existingMedia.CreatedAtUtc
                };
            }
            catch (Exception)
            {
                await _fileStorage.DeleteAsync(
                    storageKey, CancellationToken.None);

                throw;
            }

            return new MediaFileDto
            {
                Id = mediaFile.Id,
                OriginalFileName = mediaFile.OriginalFileName,
                Url = "/media/" + mediaFile.StorageKey,
                ContentType = mediaFile.ContentType,
                SizeInBytes = mediaFile.SizeInBytes,
                AltText = mediaFile.AltText,
                Width = mediaFile.Width,
                Height = mediaFile.Height,
                Kind = mediaFile.Kind,
                CreatedAtUtc = mediaFile.CreatedAtUtc,
            };

        }

        private static string CreateFileSlug(string fileName)
        {
            var normalized = fileName.ToLowerInvariant();
            normalized = normalized.Replace('ı', 'i');
            normalized = normalized.Replace('ç', 'c');
            normalized = normalized.Replace('ğ', 'g');
            normalized = normalized.Replace('ö', 'o');
            normalized = normalized.Replace('ş', 's');
            normalized = normalized.Replace('ü', 'u');
            normalized = Regex.Replace(normalized, "[^a-z0-9]+", "-");
            normalized = normalized.Trim('-');

            if (string.IsNullOrEmpty(normalized))
            {
                normalized = "dosya";

            }
            if (normalized.Length > 80 )
            {
               normalized =  normalized.Substring(0 , 80).TrimEnd('-');
            }
            return normalized;

        }

        public async Task<MediaListResultDto> GetListAsync(MediaListQueryDto query, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(query);
            if(query.Page < 1)
            {
                throw new ArgumentException("sayfa numarası en az 1 olmalıdır.",nameof(query.Page));
            }
            if(query.PageSize < 1 || query.PageSize > 100)
            {
                throw new ArgumentException("Sayfa boyutu 1 ile 100 arasında olmalıdır", nameof(query.PageSize));
            }
            if (query.Kind.HasValue && !Enum.IsDefined(query.Kind.Value))
            {
                throw new ArgumentException("Geçersiz medya türü.",nameof(query.Kind));
            }

            var repositoryQuery = new MediaListQuery
            {
                Page = query.Page,
                PageSize = query.PageSize,
                Q = query.Q?.Trim(),
                Kind = query.Kind,
                UnusedOnly = query.UnusedOnly                
            };
            var result =await _mediaRepository.GetListAsync(repositoryQuery, cancellationToken);

            var items = result.Items.Select(media => new MediaFileDto
            {
                Id = media.Id,
                OriginalFileName = media.OriginalFileName,
                Url = "/media/" + media.StorageKey,
                ContentType = media.ContentType,
                SizeInBytes = media.SizeInBytes,
                AltText = media.AltText,
                Width = media.Width,
                Height = media.Height,
                Kind = media.Kind,
                CreatedAtUtc = media.CreatedAtUtc,  
            }).ToList();

            return new MediaListResultDto
            {
                Items = items,
                TotalCount =result.TotalCount,
                Page = query.Page,
                PageSize = query.PageSize,
            };
            
        }

        public async Task<bool> UpdateAltTextAsync(Guid id, UpdateMediaAltTextDto dto, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);
            var altText = dto.AltText?.Trim();
            if(altText != null && altText.Length > 500)
            {
               throw new ArgumentException("Alt metin en fazla 500 karakter olabilir", nameof(dto.AltText));
            }
            var mediaFile = await _mediaRepository.GetByIdAsync(id ,cancellationToken);
            if(mediaFile == null)
            {
                return false;
            }
            mediaFile.ChangeAltText(altText);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<DeleteMediaResultDto> DeleteAsync(
      Guid id,
      CancellationToken cancellationToken = default)
        {
            var mediaFile = await _mediaRepository.GetByIdAsync(
                id, cancellationToken);

            if (mediaFile == null)
            {
                return new DeleteMediaResultDto
                {
                    Found = false,
                    Deleted = false
                };
            }

            var usage = await _mediaRepository.GetUsageAsync(
                id, cancellationToken);

            if (usage.Count > 0)
            {
                return new DeleteMediaResultDto
                {
                    Found = true,
                    Deleted = false,
                    UsedByPosts = usage.Select(post => new MediaUsageDto
                    {
                        PostId = post.PostId,
                        Title = post.Title,
                        Slug = post.Slug
                    }).ToList()
                };
            }

            try
            {
                _mediaRepository.Remove(mediaFile);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (MediaInUseException)
            {
                _mediaRepository.Detach(mediaFile);

                usage = await _mediaRepository.GetUsageAsync(
                    id, CancellationToken.None);

                return new DeleteMediaResultDto
                {
                    Found = true,
                    Deleted = false,
                    UsedByPosts = usage.Select(post => new MediaUsageDto
                    {
                        PostId = post.PostId,
                        Title = post.Title,
                        Slug = post.Slug
                    }).ToList()
                };
            }

            await _fileStorage.DeleteAsync(
                mediaFile.StorageKey, CancellationToken.None);

            return new DeleteMediaResultDto
            {
                Found = true,
                Deleted = true
            };
        }

        public async Task<MediaConsistencyResultDto> CheckConsistencyAsync(CancellationToken cancellationToken = default)
        {
            var diskKeys = await _fileStorage.GetStorageKeysAsync(cancellationToken);
            var databaseKeys = await _mediaRepository.GetAllStorageKeysAsync(cancellationToken);
            var orphanedFiles = diskKeys.Except(databaseKeys, StringComparer.Ordinal).ToList();

            var missingFiles = databaseKeys.Except(diskKeys, StringComparer.Ordinal).ToList();

            return new MediaConsistencyResultDto
            {
                OrphanedFiles = orphanedFiles,
                MissingFiles = missingFiles
            };
        }
    }
}
