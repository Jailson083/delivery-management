using System.Text.Json.Serialization;
using Application.Interfaces.Repositories;
using DeliveryRental.Application.Interfaces.Services;
using DeliveryRental.Application.Services;
using DeliveryRental.Domain.Interfaces;
using DeliveryRental.Infrastructure.Data;
using DeliveryRental.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using DeliveryRental.API.Messaging.Consumers;
using Serilog;
using Microsoft.OpenApi.Models;

namespace DeliveryRental.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(builder.Configuration)
                .Enrich.FromLogContext()
                .CreateLogger();

            builder.Host.UseSerilog();

            var host = Environment.GetEnvironmentVariable("DB_HOST") ?? "localhost";
            var port = Environment.GetEnvironmentVariable("DB_PORT") ?? "5432";
            var user = Environment.GetEnvironmentVariable("DB_USER") ?? "admin";
            var password = Environment.GetEnvironmentVariable("DB_PASSWORD") ?? "admin123";
            var database = Environment.GetEnvironmentVariable("DB_NAME") ?? "deliveryrental_db";

            var connectionString = $"Host={host};Port={port};Database={database};Username={user};Password={password}";

            builder.Services.AddDbContext<DeliveryRentalDbContext>(options =>
                options.UseNpgsql(connectionString));

            builder.Services.AddControllers()
                .AddJsonOptions(opt =>
                {
                    opt.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
                    opt.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
                    opt.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
                });

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Version = "v1",
                    Title = "DeliveryRental API",
                    Description = "API for managing motorcycles, delivery drivers and rental contracts"
                });
            });

            builder.Services.AddScoped<IMessageBus, RabbitMqMessageBus>();
            builder.Services.AddScoped<IDeliveryDriverService, DeliveryDriverService>();
            builder.Services.AddScoped<IDeliveryDriverRepository, DeliveryDriverRepository>();
            builder.Services.AddScoped<IMotorcycleService, MotorcycleService>();
            builder.Services.AddScoped<IMotorcycleRepository, MotorcycleRepository>();
            builder.Services.AddScoped<IRentalContractService, RentalContractService>();
            builder.Services.AddScoped<IRentalContractRepository, RentalContractRepository>();
            builder.Services.AddHostedService<MotorcycleCreatedConsumer>();

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "DeliveryRental API v1");
                    c.RoutePrefix = string.Empty; 
                });
            }

            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();

            try
            {
                Log.Information("Application starting");
                app.Run();
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "Fatal error during startup");
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }
    }
}
