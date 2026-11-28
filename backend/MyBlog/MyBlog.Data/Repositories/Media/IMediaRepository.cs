using MyBlog.Domain.Models.Media;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBlog.Data.Repositories.Media
{
    public interface IMediaRepository
    {
        public void Add(MediaFile mediaFile);
        public Task<MediaFile?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        public Task<MediaFile?> GetBySha256Async(string sha256, CancellationToken cancellationToken = default);

        public void Remove(MediaFile mediaFile);

        public Task<MediaListResult> GetListAsync(MediaListQuery query ,CancellationToken cancellationToken=default);

        public Task<List<MediaUsageRow>> GetUsageAsync(Guid mediaFileId , CancellationToken cancellationToken =default);

        public Task<List<MediaFile>> GetByStorageKeysAsync(IEnumerable<string> storageKeys ,CancellationToken cancellationToken=default);
        
        public void Detach (MediaFile mediaFile);

        public Task<List<string>> GetAllStorageKeysAsync(CancellationToken cancellationToken = default);
    }
}
