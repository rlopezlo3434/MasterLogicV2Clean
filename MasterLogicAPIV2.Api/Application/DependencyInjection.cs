using MasterLogicAPIV2.Application.Interfaces.Services;
using MasterLogicAPIV2.Application.Services.Configuration;
using MasterLogicAPIV2.Application.Services.Logistics;
using MasterLogicAPIV2.Application.Services.Products;
using Microsoft.Extensions.DependencyInjection;

namespace MasterLogicAPIV2.Application
{
	public static class DependencyInjection
	{
		public static IServiceCollection AddApplicationServices(this IServiceCollection services)
		{
			services.AddScoped<IParameterGroupService, ParameterGroupService>();
			services.AddScoped<IParameterService, ParameterService>();
			services.AddScoped<ISiteService, SiteService>();
			services.AddScoped<IWarehouseService, WarehouseService>();
			services.AddScoped<ISubWarehouseService, SubWarehouseService>();
			services.AddScoped<ILocationService, LocationService>();
			services.AddScoped<IProductService, ProductService>();

			return services;
		}
	}
}
