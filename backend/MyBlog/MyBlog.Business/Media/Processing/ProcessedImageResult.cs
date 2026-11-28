using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBlog.Business.Media.Processing
{
    public class ProcessedImageResult
    {
        public byte[] Content { get; init; } = Array.Empty<byte>();

        public string ContentType { get; init; } = string.Empty;
        public string Extension { get; init; } = string.Empty;

        public int Width { get; init; }
        public int Height { get; init; }
    }
}
