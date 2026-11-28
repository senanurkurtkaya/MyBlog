using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBlog.Data.Exceptions
{
    public class MediaInUseException : Exception
    {
        public MediaInUseException(Exception innerException) :base ("Medya kullanımda olduğu için silinzemez." , innerException)
        {
            
        }
    }
}
