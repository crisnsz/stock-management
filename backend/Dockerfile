FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY StockManagement.Domain/StockManagement.Domain.csproj StockManagement.Domain/
COPY StockManagement.Application/StockManagement.Application.csproj StockManagement.Application/
COPY StockManagement.Infrastructure/StockManagement.Infrastructure.csproj StockManagement.Infrastructure/
COPY StockManagement.Api/StockManagement.Api.csproj StockManagement.Api/
RUN dotnet restore StockManagement.Api/StockManagement.Api.csproj

COPY . .
RUN dotnet publish StockManagement.Api/StockManagement.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
RUN mkdir -p /data
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "StockManagement.Api.dll"]
