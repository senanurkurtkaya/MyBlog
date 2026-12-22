using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBlog.Business.Posts.Dtos
{
    public class CoverImageDto
    {
        public string Url { get; init; }=string.Empty;
        public int Width { get; init; }
        public int Height { get; init; }
        public  string? AltText { get; init; }
    }
}
