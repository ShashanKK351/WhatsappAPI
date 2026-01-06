using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using WhatsAppNotificationAPI.Application.Services;
using WhatsAppNotificationAPI.Core.Interfaces.Services;

namespace WhatsAppNotificationAPI.Application.RegisterBusinessServices
{
    public static class RegisterBusinessServices
    {
        public static IServiceCollection AddBusinessServices(this IServiceCollection services) =>
            services
                .AddScoped<IUserService, UserService>()
                .AddSingleton<IWhatsAppVendorService, WhatsAppVendorService>()
                .AddScoped<IWhatsAppMessageService, WhatsAppMessageService>();
    }
}
