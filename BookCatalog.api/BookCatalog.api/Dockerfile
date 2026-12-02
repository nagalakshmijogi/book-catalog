FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["BookCatalog.api/BookCatalog.api.csproj", "BookCatalog.api/"]
COPY ["BookCatalog.BusinessLogic/BookCatalog.BusinessLogicLayer.csproj", "BookCatalog.BusinessLogic/"]
COPY ["BookCatalog.DataLayer/BookCatalog.DataLayer.csproj", "BookCatalog.DataLayer/"]
COPY ["BookCatalog.Common/BookCatalog.Common.csproj", "BookCatalog.Common/"]

RUN dotnet restore "BookCatalog.api/BookCatalog.api.csproj"

COPY . .
WORKDIR "/src/BookCatalog.api"
RUN dotnet build "BookCatalog.api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "BookCatalog.api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "BookCatalog.api.dll"]