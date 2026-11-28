using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBlog.Business.Media.Dtos
{
    public class MediaUsageDto
    {
        public Guid PostId { get; init; }
        public string Title { get; init; } = string.Empty;
        public string Slug { get; init; }=string.Empty;
    }
}
