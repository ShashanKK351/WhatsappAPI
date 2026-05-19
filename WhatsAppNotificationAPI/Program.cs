using System.Reflection;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using WhatsAppNotificationAPI.Application.RegisterBusinessServices;
using WhatsAppNotificationAPI.Common.Constants;
using WhatsAppNotificationAPI.Extensions;
using WhatsAppNotificationAPI.Infrastructure.RegisterDataServices;
using WhatsAppNotificationAPI.Middlewares;

var builder = WebApplication.CreateBuilder(args);

var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

//serilog Config
builder.Host.UseSerilog(
    (context, configuration) => configuration.ReadFrom.Configuration(context.Configuration)
);

builder.Services.AddControllers();

//swagger and jwt registration
builder.Services.AddSwaggerDocumentation().AddJwtAuthentication(builder.Configuration);

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

//Infra Services(Http related)
builder.Services.AddHttpContextAccessor();
builder.Services.AddHttpClient();
builder.Services.AddHttpClient(
    AppConstants.WaMessageClient,
    client =>
    {
        client.BaseAddress = new Uri(
            builder.Configuration.GetValue<string>(AppConstants.VENDOR_API_BASE_URL_KEY)!
        );
    }
);

//Layer Specific Services
builder.Services.AddBusinessServices().AddDataServices(builder.Configuration);

var app = builder.Build();

//Middleware registration
app.UseMiddleware<RequestLoggingMiddleware>();
app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseSwagger();
app.UseSwaggerUI();

//app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

try
{
    Log.Information("Starting web app");
    await app.RunAsync();
}
catch (Exception ex)
{
    Log.Fatal(ex, "App terminated unexpectedly");
}
finally
{
    await Log.CloseAndFlushAsync();
}
