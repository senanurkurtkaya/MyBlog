using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyBlog.Data.Exceptions;


namespace MyBlog.Data.Exceptions
{
    public class DuplicateMediaHashException :Exception 
    {
        public DuplicateMediaHashException(Exception innerException) : base("Aynı dosya daha önce kaydedilmiş." , innerException)
        {
            
        }
    }
}
