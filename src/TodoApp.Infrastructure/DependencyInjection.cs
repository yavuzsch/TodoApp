using Microsoft.Extensions.DependencyInjection;
using TodoApp.Domain.Repositories;
using TodoApp.Infrastructure.Repositories;

namespace TodoApp.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            services.AddScoped<ITodoRepository, EfCoreTodoRepository>();

            return services;
        }
    }
}