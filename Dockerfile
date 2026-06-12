FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["StockManagement.Api/StockManagement.Api.csproj", "StockManagement.Api/"]
COPY ["StockManagement.Client/StockManagement.Client.csproj", "StockManagement.Client/"]
COPY ["StockManagement.Shared/StockManagement.Shared.csproj", "StockManagement.Shared/"]
RUN dotnet restore "StockManagement.Api/StockManagement.Api.csproj"
COPY . .
WORKDIR "/src/StockManagement.Api"
RUN dotnet build "StockManagement.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "StockManagement.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "StockManagement.Api.dll"]
