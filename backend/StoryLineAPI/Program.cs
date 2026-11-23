
using Microsoft.EntityFrameworkCore;
using Data;
namespace StoryLineAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";
            // Add services to the container.
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            builder.Services.AddDbContext<Project300DbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("StoryLine")));


            builder.Services.AddCors(options =>
            {
                options.AddPolicy(name: MyAllowSpecificOrigins,
                                  policy =>
                                  {
                                      policy.WithOrigins("http://localhost:4200").AllowAnyHeader().AllowAnyMethod();
                                  });
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();
            app.UseCors(MyAllowSpecificOrigins);
            app.MapGet("/articles", async (int? limit, Project300DbContext db) =>
            {
                int batchLimit = limit ?? 100;

                return db.Articles.Take(batchLimit).ToList();

            })
            .WithName("GetArticles");

            app.MapGet("/articles/{id}", async (Guid id, Project300DbContext db) =>
            {
                return await db.Articles.FindAsync(id);
            })
            .WithName("GetArticleByID");

            app.Run();

        }
    }
}
