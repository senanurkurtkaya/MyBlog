using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyBlog.Business.Media.Storage;
using MyBlog.Infrastructure.Media.Storage;
using MyBlog.Business.Media.Processing;
using MyBlog.Infrastructure.Media.Processing;

namespace MyBlog.Infrastructure
{
    public static class DependencyInjection 
    {
        public static IServiceCollection AddMyBlogInfrastructure(this IServiceCollection services , string mediaRootPath)
        {
            services.AddSingleton<IFileStorage>(_ => new LocalDiskFileStorage(mediaRootPath));
            services.AddScoped<IImageProcessor, ImageSharpImageProcessor>();
            return services;
        } 
    }
}
