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

#COPY src/IMS.API/SeedData /app/out/SeedData

#RUN dotnet tool install --global dotnet-ef --version 7.0.5
#ENV PATH="$PATH:/root/.dotnet/tools"
#
#RUN dotnet ef migrations bundle \
#    --project ./src/IMS.Infrastructure/IMS.Infrastructure.csproj \
#    --startup-project ./src/IMS.API/IMS.API.csproj \
#    --context IMSDbContext \
#    --configuration Release \
#    --output /app/out/efbundle-ims
#
#RUN dotnet ef migrations bundle \
#    --project ./src/IMS.Infrastructure/IMS.Infrastructure.csproj \
#    --startup-project ./src/IMS.API/IMS.API.csproj \
#    --context IMSDbProjectionsContext \
#    --configuration Release \
#    --output /app/out/efbundle-projections

# Runtime image
FROM mcr.microsoft.com/dotnet/aspnet:9.0

RUN apt-get update && apt-get install -y libgdiplus

WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080

EXPOSE 8080

#COPY --from=build-env /app/out .
#COPY docker-entrypoint.sh .
#RUN chmod +x docker-entrypoint.sh efbundle-ims efbundle-projections

#ENTRYPOINT ["./docker-entrypoint.sh"]