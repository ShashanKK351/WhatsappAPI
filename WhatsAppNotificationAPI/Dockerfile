FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
# DELETE the line: USER app
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["WhatsAppNotificationAPI/WhatsAppNotificationAPI.csproj", "WhatsAppNotificationAPI/"]
RUN dotnet restore "./WhatsAppNotificationAPI/./WhatsAppNotificationAPI.csproj"
COPY . .
WORKDIR "/src/WhatsAppNotificationAPI"
RUN dotnet build "./WhatsAppNotificationAPI.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./WhatsAppNotificationAPI.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "WhatsAppNotificationAPI.dll"]