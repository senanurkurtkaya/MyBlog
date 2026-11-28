using MyBlog.Business.Media.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBlog.Business.Media
{
    public interface IMediaService
    {
       Task<MediaFileDto> UploadAsync(Stream content , string originalFileName , string? altText , CancellationToken cancellationToken = default);
        Task<MediaListResultDto> GetListAsync(MediaListQueryDto query, CancellationToken cancellationToken=default);
        Task<bool> UpdateAltTextAsync(Guid id , UpdateMediaAltTextDto dto ,CancellationToken cancellationToken=default);
        Task<DeleteMediaResultDto> DeleteAsync(Guid id ,CancellationToken cancellationToken=default);
        Task<MediaConsistencyResultDto> CheckConsistencyAsync(CancellationToken cancellationToken = default);
    }
}
