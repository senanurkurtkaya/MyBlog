using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBlog.Domain.Models.Posts
{
    public class PostMedia
    {
        public Guid PostId { get; private set; }
        public Guid MediaFileId { get; private set; }

        public PostMedia(Guid postId , Guid mediaFileId)
        {
            if(postId == Guid.Empty)
            {
                throw new ArgumentException("Yazı kimliği boş olamaz.",nameof(postId));
            }
            if(mediaFileId == Guid.Empty)
            {
                throw new ArgumentException("Medya kimliği boş olamaz", nameof(mediaFileId));
            }
            this.PostId = postId;
            this.MediaFileId = mediaFileId;
        }
    }
}
