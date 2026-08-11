FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY ["PetCare.slnx", "."]
COPY ["PetCare.Services.Billing.Api/PetCare.Services.Billing.Api.csproj", "PetCare.Services.Billing.Api/"]
COPY ["PetCare.BuildingBlocks/PetCare.BuildingBlocks.csproj", "PetCare.BuildingBlocks/"]

RUN dotnet restore "./PetCare.Services.Billing.Api/PetCare.Services.Billing.Api.csproj"

COPY . .
WORKDIR "/src/PetCare.Services.Billing.Api"
RUN dotnet build "./PetCare.Services.Billing.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./PetCare.Services.Billing.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "PetCare.Services.Billing.Api.dll"]
