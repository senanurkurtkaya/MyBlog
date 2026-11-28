using Microsoft.Extensions.DependencyInjection;
using MyBlog.Business.Categories;
using MyBlog.Business.Media.Processing;
using MyBlog.Business.Posts;
using MyBlog.Business.Media;

namespace MyBlog.Business
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddMyBlogBusiness(this IServiceCollection services)
        {
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IPostService, PostService>();
            services.AddScoped<IMediaService ,MediaService>();
            return services;
        }
    }
}
