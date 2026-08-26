using Microsoft.Extensions.DependencyInjection;
using Sales.Application.Interfaces;
using Sales.Infrastructure.Messaging;

namespace Sales.Infrastructure.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            services.AddSingleton<ISaleRepository, InMemorySaleRepository>();

            services.AddSingleton<IEventPublisher, ConsoleEventPublisher>();

            return services;
        }
    }
}
