FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build-env

WORKDIR /app

ENV ASPNETCORE_ENVIRONMENT=Development

COPY src/IMS.API/IMS.API.csproj ./IMS.API/
COPY src/IMS.Application/IMS.Application.csproj ./IMS.Application/
COPY src/IMS.Domain/IMS.Domain.csproj ./IMS.Domain/
COPY src/IMS.Infrastructure/IMS.Infrastructure.csproj ./IMS.Infrastructure/

RUN dotnet restore ./IMS.API/IMS.API.csproj

COPY src ./src

RUN dotnet publish ./src/IMS.API/IMS.API.csproj -c Release -o /app/out

COPY src/IMS.API/SeedData /app/out/SeedData

# Runtime image
FROM mcr.microsoft.com/dotnet/aspnet:9.0

RUN apt-get update && apt-get install -y libgdiplus

WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080

EXPOSE 8080

COPY --from=build-env /app/out .

ENTRYPOINT ["dotnet", "IMS.API.dll"]
