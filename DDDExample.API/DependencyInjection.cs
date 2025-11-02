using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using DDDExample.Infrastructure.Persistence;
using DDDExample.Domain.Repositories;
using DDDExample.Infrastructure.Repositories;
using DDDExample.Application.Services;

namespace DDDExample.API
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services, 
            IConfiguration configuration,
            IWebHostEnvironment environment)
        {
            // Configuración de MongoDB
            services.Configure<MongoDBSettings>(
                configuration.GetSection("MongoDB"));

            // Cliente MongoDB singleton
            services.AddSingleton<IMongoClient>(sp =>
            {
                var settings = sp.GetRequiredService<IOptions<MongoDBSettings>>().Value;

                var mongoClientSettings = MongoClientSettings.FromUrl(
                    new MongoUrl(settings.ConnectionString));

                mongoClientSettings.ServerApi = new ServerApi(ServerApiVersion.V1);

                // Logging en desarrollo
                mongoClientSettings.ClusterConfigurator = cb =>
                {
                    if (environment.IsDevelopment())
                    {
                        cb.Subscribe<CommandSucceededEvent>(e =>
                        {
                            Console.WriteLine($"MongoDB Command: {e.CommandName} - {e.Duration}");
                        });
                    }
                };

                return new MongoClient(mongoClientSettings);
            });

            // Base de datos
            services.AddScoped(sp =>
            {
                var client = sp.GetRequiredService<IMongoClient>();
                var settings = sp.GetRequiredService<IOptions<MongoDBSettings>>().Value;
                return client.GetDatabase(settings.DatabaseName);
            });

            // Repositorios
            services.AddScoped<IProductRepository, ProductRepository>();

            // Servicios de aplicación
            services.AddScoped<IProductService, ProductService>();

            return services;
        }
    }
}