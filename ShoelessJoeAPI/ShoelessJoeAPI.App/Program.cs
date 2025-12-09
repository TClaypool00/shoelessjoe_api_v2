
using Microsoft.EntityFrameworkCore;
using ShoelessJoeAPI.DataAccess;
using ShoelessJoeAPI.DataAccess.DataModels;

namespace ShoelessJoeAPI.App
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            builder.Services.AddDbContext<ShoelessJoeDbContext>(o => o.UseMySql(SecretConfig.ConnectionString, new MySqlServerVersion(SecretConfig.Version)));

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
