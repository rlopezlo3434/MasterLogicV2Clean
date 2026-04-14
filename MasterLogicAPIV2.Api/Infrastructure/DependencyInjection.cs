using MasterLogicAPIV2.Application.Interfaces.Caching;
using MasterLogicAPIV2.Application.Interfaces.Repositories;
using MasterLogicAPIV2.Infrastructure.Caching;
using MasterLogicAPIV2.Infrastructure.Persistence;
using MasterLogicAPIV2.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace MasterLogicAPIV2.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<MasterLogicDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("SqlServerConnection")));

            services.AddSingleton<IConnectionMultiplexer>(
                ConnectionMultiplexer.Connect(configuration["Redis:Connection"]));

            services.AddScoped<ICacheService, RedisCacheService>();

            services.AddScoped<ISiteRepository, SiteRepository>();
            services.AddScoped<IWarehouseRepository, WarehouseRepository>();
            services.AddScoped<ISubWarehouseRepository, SubWarehouseRepository>();
            services.AddScoped<ILocationRepository, LocationRepository>();
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<IParameterGroupRepository, ParameterGroupRepository>();
            services.AddScoped<IParameterRepository, ParameterRepository>();

            return services;
        }
    }
}


