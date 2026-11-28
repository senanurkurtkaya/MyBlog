using MyBlog.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBlog.Business.Media.Dtos
{
    public class MediaFileDto
    {
        public Guid Id { get; init; }
        public string OriginalFileName { get; init; } = string.Empty;
        public string Url { get; init; } = string.Empty;
        public string ContentType { get; init; } = string.Empty;
        public long SizeInBytes { get; init; }
        public string? AltText { get; init; }
        public int? Width { get; init; }
        public int? Height { get; init; }
        public MediaKind Kind { get; init; }
        public DateTime CreatedAtUtc { get; init; }
    }
}
