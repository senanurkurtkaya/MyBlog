using MyBlog.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBlog.Data.Repositories.Media
{
    public class MediaListQuery
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string?  Q { get; set; }
        public MediaKind? Kind  { get; set; }
        public bool UnusedOnly { get; set; }
    }
}
