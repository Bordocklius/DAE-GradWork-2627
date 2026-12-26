using ASP.NETCORE_API.Data;
using ASP.NETCORE_API.Middleware;
using ASP.NETCORE_API.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

namespace ASP.NETCORE_API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // 1. Get the connection string from configuration
            string connectionString = builder.Configuration.GetConnectionString("dbconnection");

            // 2. Register the DbContext with the connection string
            builder.Services.AddDbContext<GameDBContext>(options =>
            options.UseSqlServer(connectionString));

            // 3. Register the Repository
            // This tells the framework: "When a controller asks for UsersRepository,
            // give it an instance and provide the GameDbContext to its constructor."
            builder.Services.AddScoped<PlayersRepository>();
            builder.Services.AddScoped<SkillsRepository>();
            builder.Services.AddScoped<PlayerSkillsRepository>();
            builder.Services.AddScoped<PlayerSkillHistoriesRepository>();

            // Add services to the container.

            builder.Services.AddControllers().AddJsonOptions(options =>
            {
                // Tell controllers to not accept strings for number fields
                options.JsonSerializerOptions.NumberHandling = JsonNumberHandling.Strict;
            }); ;
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.ConfigureHttpJsonOptions(options =>
            {
                // Tell OpenApi generator to report number fields as integers/floats only, not strings
                options.SerializerOptions.NumberHandling = JsonNumberHandling.Strict;
            });
            builder.Services.AddOpenApi();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            app.MapOpenApi();
            app.UseSwaggerUI(opts =>
            {
                opts.SwaggerEndpoint("/openapi/v1.json", "v1");
                opts.RoutePrefix = "";
            });

            //app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.UseMiddleware<RequestTimingMiddleware>();

            app.Run();
        }
    }
}
