FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Копируем файлы проектов
COPY ["OrderTracking.Api/OrderTracking.Api.csproj", "OrderTracking.Api/"]
COPY ["OrderTracking.Core/OrderTracking.Core.csproj", "OrderTracking.Core/"]
COPY ["OrderTracking.Infrastructure/OrderTracking.Infrastructure.csproj", "OrderTracking.Infrastructure/"]

# Восстанавливаем зависимости
RUN dotnet restore "OrderTracking.Api/OrderTracking.Api.csproj"

# Копируем остальные файлы
COPY . .

# Собираем проект
WORKDIR "/src/OrderTracking.Api"
RUN dotnet build "OrderTracking.Api.csproj" -c Release -o /app/build

# Публикуем проект
FROM build AS publish
RUN dotnet publish "OrderTracking.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Финальный образ
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 80
EXPOSE 443

COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "OrderTracking.Api.dll"]