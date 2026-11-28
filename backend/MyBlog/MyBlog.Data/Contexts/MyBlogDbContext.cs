using Microsoft.EntityFrameworkCore;
using MyBlog.Domain.Models.Analytics;
using MyBlog.Domain.Models.Categories;
using MyBlog.Domain.Models.Comments;
using MyBlog.Domain.Models.Media;
using MyBlog.Domain.Models.Posts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBlog.Data.Contexts
{
    public class AddMyBlogData:DbContext
    {
        public AddMyBlogData(DbContextOptions<AddMyBlogData> options ):base(options)
        {

        }
        public DbSet<Post> Posts => Set<Post>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<PostCategory> PostCategories => Set<PostCategory>();
        public DbSet<Comment> Comments => Set<Comment>();
        public DbSet<MediaFile> MediaFiles => Set<MediaFile>();
        public DbSet<PostVisit> PostVisits => Set<PostVisit>();

        public DbSet<PostMedia>PostMedia => Set<PostMedia>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AddMyBlogData).Assembly);
        }
    }
}
