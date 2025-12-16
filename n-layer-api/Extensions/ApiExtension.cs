using n_layer_repository.Extensions;
using n_layer_service.Extensions;
using n_layer_service.Filters;

namespace n_layer_api.Extensions
{
    public static class ApiExtension
    {
        public static IServiceCollection AddApis(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddRepositories(configuration);
            services.AddServices(configuration);

            services.AddControllers(options =>
            {
                options.Filters.Add<FluentValidationFilter>();
                options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
            });

            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();

            return services;
        }
    }
}
