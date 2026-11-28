using MyBlog.API.ExceptionHandling;
using MyBlog.Business;
using MyBlog.Data;
using MyBlog.Infrastructure;
using Microsoft.Extensions.FileProviders;

namespace MyBlog.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services
                .AddControllers()
                .ConfigureApiBehaviorOptions(options =>
                {
                    options.ClientErrorMapping[404].Title =
                        "Kaynak bulunamadý";
                });

            builder.Services.AddOpenApi();

            builder.Services.AddMyBlogData(
                builder.Configuration.GetConnectionString("MyBlog"));

            builder.Services.AddMyBlogBusiness();
            builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
            builder.Services.AddProblemDetails();

            var mediaRootPath = builder.Configuration["Media:RootPath"];

            if (string.IsNullOrWhiteSpace(mediaRootPath))
            {
                throw new InvalidOperationException(
                    "Media:RootPath ayarý eksik veya boþ.");
            }

            builder.Services.AddMyBlogInfrastructure(mediaRootPath);

            var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>();

            if(allowedOrigins == null || allowedOrigins.Length == 0)
            {
                throw new InvalidOperationException("Cors:AllowedOrigins ayarý eksik veya boþ.");
            }

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("PublicFrontend", policy =>
                {
                    policy.WithOrigins(allowedOrigins)
                           .AllowAnyHeader()
                           .AllowAnyMethod();
                });
            });

            var app = builder.Build();

            app.UseExceptionHandler();

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseCors("PublicFrontend");

            Directory.CreateDirectory(Path.GetFullPath(mediaRootPath));

            var mediaOptions = new StaticFileOptions
            {
                RequestPath = "/media",
                FileProvider = new PhysicalFileProvider(Path.GetFullPath(mediaRootPath)),
                OnPrepareResponse = context =>
                {
                    context.Context.Response.Headers["Cache-Control"] = "public,max-age=31536000,immutable";
                    if (context.File.Name.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                    {
                        context.Context.Response.Headers["Content-Disposition"] = "inline";
                    }   
                }
            };

            app.UseStaticFiles(mediaOptions);

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}