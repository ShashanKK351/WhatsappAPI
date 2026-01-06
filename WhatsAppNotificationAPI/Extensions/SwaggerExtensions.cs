using System.Reflection;
using Microsoft.OpenApi.Models;
using WhatsAppNotificationAPI.Common.Constants;

namespace WhatsAppNotificationAPI.Extensions
{
    public static class SwaggerExtensions
    {
        public static IServiceCollection AddSwaggerDocumentation(
            this IServiceCollection services
        ) =>
            services.AddSwaggerGen(options =>
            {
                options.UseInlineDefinitionsForEnums();
                options.SwaggerDoc(
                    "v1",
                    new OpenApiInfo()
                    {
                        Title = "Whatsapp API",
                        Description =
                            "This is Whatsapp API which will be used to send Whatsapp messages for all the applications by the IT team.",
                        Version = "v1",
                    }
                );
                options.AddSecurityDefinition(
                    AppConstants.Bearer,
                    new OpenApiSecurityScheme()
                    {
                        Name = "Authorization",
                        Type = SecuritySchemeType.Http,
                        Scheme = "bearer",
                        BearerFormat = "JWT",
                        In = ParameterLocation.Header,
                        Description = "JWT Authorization Header using the Bearer scheme. \r\n\r\n",
                    }
                );
                options.AddSecurityRequirement(
                    new OpenApiSecurityRequirement
                    {
                        {
                            new OpenApiSecurityScheme
                            {
                                Reference = new OpenApiReference
                                {
                                    Id = "Bearer",
                                    Type = ReferenceType.SecurityScheme,
                                },
                            },
                            new string[] { }
                        },
                    }
                );

                //Swagger XML Config
                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

                options.IncludeXmlComments(xmlPath);

                var dtoXmlFile = "WhatsAppNotificationAPI.Common.xml";
                var dtoXmlPath = Path.Combine(AppContext.BaseDirectory, dtoXmlFile);
                if (File.Exists(dtoXmlPath))
                {
                    options.IncludeXmlComments(dtoXmlPath);
                }
            });
    }
}
