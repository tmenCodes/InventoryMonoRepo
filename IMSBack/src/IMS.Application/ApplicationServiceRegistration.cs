using Hangfire;
using IMS.Application.BackgroundServices;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace IMS.Application
{
    public static class ApplicationServiceRegistration
    {        
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddMediatR(Assembly.GetExecutingAssembly());
            services.AddAutoMapper(Assembly.GetExecutingAssembly());

            return services;
        }
    }

    public static class ApplicationMiddleware
    {
        const string ITEM_EXPIRATION_EXCEEDED = "ItemExpirationExceeded";
        public static void UseBackgroundJobs()
        {
            // NOTE - BS - hangfire will replace with an actual cancellationtoken at runtime
            //             source: https://docs.hangfire.io/en/latest/background-methods/using-cancellation-tokens.html
            RecurringJob.AddOrUpdate<ExpirationExceededBackgroundJob>(
                ITEM_EXPIRATION_EXCEEDED,
                service => service.ExecuteAsync(CancellationToken.None),
                 Cron.Daily);
        }
    }
}
