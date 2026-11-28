using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBlog.Business.Posts.Dtos
{
    public class UpdatePostDto
    {
        public Guid? CoverImageId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? Summary { get; set; }
        public string? SeoDescription { get; set; }
        public string? SeoTitle { get; set; }
        public string ContentMarkdown { get; set; } = string.Empty;

        public List<Guid> CategoryIds { get; set; } = new();

    }
}
