using MyBlog.Domain.Models.Media;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBlog.Data.Repositories.Media
{
    public class MediaListResult
    {
        public List<MediaFile>Items { get; init; } = new();
        public  int TotalCount { get; init; }
    }
}
