using Serilog;
using StudentManagementAPI.Services;
using Swashbuckle.AspNetCore.SwaggerUI; // <- add this

namespace StudentManagementAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // 1. Setup Serilog using appsettings configuration
            builder.Services.AddSerilog((services, loggerConfig) => loggerConfig
                .ReadFrom.Configuration(builder.Configuration)
                .ReadFrom.Services(services));

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            builder.Services.AddSingleton<IStudentService, StudentService>();

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy =>
                {
                    policy
                        .AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader();
                });
            });
            
            var app = builder.Build();
            app.UseCors("AllowAll");


            // 2. Add middleware to automatically track clean HTTP request metrics
            app.UseSerilogRequestLogging();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();

                // Ensure Swagger JSON/UI middleware from Swashbuckle is registered
                // app.UseSwagger(); // <- add this
                app.UseSwaggerUI(options =>
                {
                    options.SwaggerEndpoint("/openapi/v1.json", "My API v1");
                });
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
