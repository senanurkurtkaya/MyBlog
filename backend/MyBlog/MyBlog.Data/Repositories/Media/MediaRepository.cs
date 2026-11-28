using Microsoft.EntityFrameworkCore;
using MyBlog.Data.Contexts;
using MyBlog.Domain.Models.Media;
using MyBlog.Domain.Models.Posts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBlog.Data.Repositories.Media
{
    public class MediaRepository : IMediaRepository
    {
        private readonly AddMyBlogData _dbContext;

        public MediaRepository(AddMyBlogData dbContext )
        {
            _dbContext = dbContext;
        }
        public void Add(MediaFile mediaFile)
        {
            _dbContext.MediaFiles.Add(mediaFile);
        }

        public void Detach(MediaFile mediaFile)
        {
            _dbContext.Entry(mediaFile).State = EntityState.Detached;
        }

        public Task<List<string>> GetAllStorageKeysAsync(CancellationToken cancellationToken = default)
        {
            return _dbContext.MediaFiles.AsNoTracking().Select(media => media.StorageKey).ToListAsync(cancellationToken);
        }

        public Task<MediaFile?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return _dbContext.MediaFiles.FirstOrDefaultAsync(media => media.Id == id ,cancellationToken);
        }

        public Task<MediaFile?> GetBySha256Async(string sha256, CancellationToken cancellationToken = default)
        {
            return _dbContext.MediaFiles.FirstOrDefaultAsync(media => media.Sha256 == sha256, cancellationToken);
            
        }

        public Task<List<MediaFile>>GetByStorageKeysAsync(IEnumerable<string> storageKeys, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(storageKeys);
            var keys = storageKeys.Distinct(StringComparer.Ordinal).ToArray();
            return _dbContext.MediaFiles
               .AsNoTracking()
               .Where(media => keys  
               .Contains(media.StorageKey))
               .ToListAsync(cancellationToken);
        }


        public async Task<MediaListResult> GetListAsync(MediaListQuery query, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(query);
            var mediaQuery = _dbContext.MediaFiles.AsNoTracking();

            if (query.Kind.HasValue)
            {
                mediaQuery = mediaQuery.Where(media => media.Kind == query.Kind.Value);
            }
            if (!string.IsNullOrWhiteSpace(query.Q))
            {
                var searchPattern = "%" + query.Q.Trim() + "%";
                mediaQuery = mediaQuery.Where(media =>
                EF.Functions.ILike(media.OriginalFileName, searchPattern) ||
                (media.AltText != null &&
                EF.Functions.ILike(media.AltText, searchPattern)));
            }
            if (query.UnusedOnly)
            {
                mediaQuery = mediaQuery.Where(media => !_dbContext.PostMedia.Any(link => link.MediaFileId == media.Id));

                mediaQuery = mediaQuery.Where(media => !_dbContext.Posts.Any(post => post.CoverImageId == media.Id));

            }
            var totalCount = await mediaQuery.CountAsync(cancellationToken);

            mediaQuery = mediaQuery
                .OrderByDescending(media => media.CreatedAtUtc)
                .ThenByDescending(media => media.Id);
            mediaQuery = mediaQuery
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize);
            var items = await mediaQuery.ToListAsync(cancellationToken);
            return new MediaListResult
            {
                Items = items,
                TotalCount = totalCount,
            };
        }

        public Task<List<MediaUsageRow>> GetUsageAsync(Guid mediaFileId, CancellationToken cancellationToken = default)
        {
            var postsQuery = _dbContext.Posts.AsNoTracking();
            postsQuery = postsQuery.Where(post => post.CoverImageId == mediaFileId || post.PostMedia.Any(link => link.MediaFileId == mediaFileId));

            return postsQuery.Select(post => new MediaUsageRow
            {
                PostId = post.Id,
                Title = post.Title,
                Slug = post.Slug,
            }).ToListAsync(cancellationToken);
        }

        public void Remove(MediaFile mediaFile)
        {
            _dbContext.MediaFiles.Remove(mediaFile);
        }
    }
}
