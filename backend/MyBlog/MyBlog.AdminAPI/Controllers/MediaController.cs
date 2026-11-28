using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyBlog.Business.Media;
using MyBlog.Business.Media.Dtos;

namespace MyBlog.AdminAPI.Controllers
{
    [ApiController]
    [Route("api/media")]
    [Authorize(Roles = "Admin")]
    public class MediaController:ControllerBase
    {
        private readonly IMediaService _mediaService;

        public MediaController(IMediaService mediaService)
        {
            _mediaService = mediaService;
        }

        [HttpPost]
        [RequestSizeLimitAttribute(21L * 1024 * 1024)]
        public async Task<IActionResult> Upload([FromForm]IFormFile file, [FromForm] string? altText, CancellationToken cancellationToken)
        {
            if(file == null || file.Length == 0)
            {
                return BadRequest("Yüklenecek dosya boş olamaz");
            }

            using var  stream = file.OpenReadStream();
            var result = await _mediaService.UploadAsync(stream ,file.FileName , altText , cancellationToken);

            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetList([FromQuery]MediaListQueryDto query ,CancellationToken cancellationToken)
        {
            var result = await _mediaService.GetListAsync(query, cancellationToken);
           return Ok(result);
        }

        [HttpPatch("{id:guid}/alt")]
        public async Task<IActionResult>UpdateAltText(Guid id , [FromBody]UpdateMediaAltTextDto dto ,CancellationToken cancellationToken)
        {
            var updated = await _mediaService.UpdateAltTextAsync(id, dto, cancellationToken);

            if (!updated)
            {
                return NotFound();
            }
            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id , CancellationToken cancellationToken)
        {
            var result = await _mediaService.DeleteAsync(id ,cancellationToken);

            if(!result.Found)
            {
                return NotFound();
            }
            if (!result.Deleted)
            {
              return Conflict(result);
            }
            return NoContent();
        }

        [HttpGet("consistency")]
        public async Task<IActionResult> CheckConsistency(CancellationToken cancellationToken)
        {
            var result = await _mediaService.CheckConsistencyAsync(cancellationToken);

            return Ok(result);
        }
    }
}
