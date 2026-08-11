FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY ["PetCare.slnx", "."]
COPY ["PetCare.Api/PetCare.Api.csproj", "PetCare.Api/"]
COPY ["PetCare.Core/PetCare.Core.csproj", "PetCare.Core/"]
COPY ["PetCare.Infrastructure/PetCare.Infrastructure.csproj", "PetCare.Infrastructure/"]
COPY ["PetCare.Modules/Identity/PetCare.Modules.Identity.csproj", "PetCare.Modules/Identity/"]
COPY ["PetCare.Modules/Pets/PetCare.Modules.Pets.csproj", "PetCare.Modules/Pets/"]
COPY ["PetCare.Modules/Providers/PetCare.Modules.Providers.csproj", "PetCare.Modules/Providers/"]
COPY ["PetCare.Modules/Services/PetCare.Modules.Services.csproj", "PetCare.Modules/Services/"]
COPY ["PetCare.Modules/Booking/PetCare.Modules.Booking.csproj", "PetCare.Modules/Booking/"]
COPY ["PetCare.Modules/Promotions/PetCare.Modules.Promotions.csproj", "PetCare.Modules/Promotions/"]
COPY ["PetCare.BuildingBlocks/PetCare.BuildingBlocks.csproj", "PetCare.BuildingBlocks/"]

RUN dotnet restore "./PetCare.Api/PetCare.Api.csproj"

COPY . .
WORKDIR "/src/PetCare.Api"
RUN dotnet build "./PetCare.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./PetCare.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "PetCare.Api.dll"]
