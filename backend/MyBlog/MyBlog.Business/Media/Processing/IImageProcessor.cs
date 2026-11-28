using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBlog.Business.Media.Processing
{
    public interface IImageProcessor
    {
        Task<ProcessedImageResult> ProcessAsync(Stream content, CancellationToken cancellationToken = default);
      
    }
}
