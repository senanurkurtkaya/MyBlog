using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBlog.Business.Media.Dtos
{
    public class MediaConsistencyResultDto
    {
        public List<string> OrphanedFiles { get; init; } = new();

        public List<string> MissingFiles { get; init; } = new();


    }
}
