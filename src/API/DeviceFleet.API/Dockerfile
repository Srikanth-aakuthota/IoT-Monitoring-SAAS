FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 5000
EXPOSE 7001

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["src/API/DeviceFleet.API/DeviceFleet.API.csproj", "src/API/DeviceFleet.API/"]
COPY ["src/Core/DeviceFleet.Application/DeviceFleet.Application.csproj", "src/Core/DeviceFleet.Application/"]
COPY ["src/Core/DeviceFleet.Domain/DeviceFleet.Domain.csproj", "src/Core/DeviceFleet.Domain/"]
COPY ["src/Infrastructure/DeviceFleet.Infrastructure/DeviceFleet.Infrastructure.csproj", "src/Infrastructure/DeviceFleet.Infrastructure/"]
COPY ["src/Infrastructure/DeviceFleet.Persistence/DeviceFleet.Persistence.csproj", "src/Infrastructure/DeviceFleet.Persistence/"]

RUN dotnet restore "src/API/DeviceFleet.API/DeviceFleet.API.csproj"

COPY . .
WORKDIR "/src/src/API/DeviceFleet.API"
RUN dotnet build "DeviceFleet.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "DeviceFleet.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "DeviceFleet.API.dll"]
