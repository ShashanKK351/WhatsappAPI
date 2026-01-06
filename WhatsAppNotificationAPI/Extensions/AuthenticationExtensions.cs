using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using WhatsAppNotificationAPI.Common.Constants;

namespace WhatsAppNotificationAPI.Extensions
{
    public static class AuthenticationExtensions
    {
        public static IServiceCollection AddJwtAuthentication(
            this IServiceCollection services,
            IConfiguration configuration
        )
        {
            services
                .AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
                })
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidIssuer = configuration.GetValue<string>(
                            AppConstants.JWT_ISSUER_CONFIG_KEY
                        ),
                        ValidAudience = configuration.GetValue<string>(
                            AppConstants.JWT_AUDIENCE_CONFIG_KEY
                        ),
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(
                                configuration.GetValue<string>(
                                    AppConstants.JWT_SECRET_KEY_CONFIG_KEY
                                )!
                            )
                        ),
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ClockSkew = TimeSpan.Zero, //Removes the default 5 min grace period for expiration
                    };
                    options.IncludeErrorDetails = true;
                });

            return services;
        }
    }
}
