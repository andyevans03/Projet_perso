using Microsoft.Extensions.DependencyInjection;

namespace Sortie.Application
{
    public static class ApplicationServiceRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<IUserService, UserService>();

            services.AddScoped<ISortieService, SortieService>();

            return services;
        }
    }
}
