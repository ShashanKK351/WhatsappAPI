using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WhatsAppNotificationAPI.Core.Interfaces.Repositories;
using WhatsAppNotificationAPI.Infrastructure.Data;
using WhatsAppNotificationAPI.Infrastructure.Repositories;

namespace WhatsAppNotificationAPI.Infrastructure.RegisterDataServices
{
    public static class RegisterDataServices
    {
        public static IServiceCollection AddDataServices(
            this IServiceCollection services,
            IConfiguration configuration
        ) =>
            services
                .AddDbContext<WhatsAppAPIDbContext>(options =>
                {
                    options
                        .UseNpgsql(configuration.GetConnectionString("WHATSAPP_API_DATABASE"))
                        .UseSnakeCaseNamingConvention();
                })
                .AddScoped<IUserRepository, UserRepository>()
                .AddScoped<IWhatsAppMessageRepository, WhatsAppMessageRepository>();
    }
}
