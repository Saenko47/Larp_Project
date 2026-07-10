
using LarpProject.Data;
using LarpProject.Interfaces;
using LarpProject.Repositorys;
using Microsoft.EntityFrameworkCore;

namespace LarpProject
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddDbContext<ApplicationDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddOpenApi();
            builder.Services.AddScoped(typeof(IMediaRepository), typeof(MediaRepository));
            builder.Services.AddScoped(typeof(ITagRepository), typeof(TagRepository));



            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
