using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBlog.Business.Media.Dtos
{
    public class DeleteMediaResultDto
    {
        public bool Found { get; init; }
        public bool Deleted { get; init; }
        public List<MediaUsageDto> UsedByPosts { get; init; } = new();
    }
}
