# ==============================================
# FAME v2 API — Multi-stage Dockerfile
# ==============================================
# Builds a minimal production image for the API.
# Stage 1: Restore & Build
# Stage 2: Publish
# Stage 3: Runtime

FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
WORKDIR /src

# Copy central package management and solution files
COPY Directory.Build.props Directory.Packages.props FAME.slnx ./

# Copy project files for restore (layer caching)
COPY src/FAME.SharedKernel/FAME.SharedKernel.csproj src/FAME.SharedKernel/
COPY src/FAME.Infrastructure/FAME.Infrastructure.csproj src/FAME.Infrastructure/
COPY src/FAME.Api/FAME.Api.csproj src/FAME.Api/
COPY src/Modules/Identity/FAME.Modules.Identity.csproj src/Modules/Identity/
COPY src/Modules/Catalog/FAME.Modules.Catalog.csproj src/Modules/Catalog/
COPY src/Modules/Assessment/FAME.Modules.Assessment.csproj src/Modules/Assessment/
COPY src/Modules/Enrollment/FAME.Modules.Enrollment.csproj src/Modules/Enrollment/
COPY src/Modules/Payment/FAME.Modules.Payment.csproj src/Modules/Payment/
COPY src/Modules/Communication/FAME.Modules.Communication.csproj src/Modules/Communication/
COPY src/Modules/Certificate/FAME.Modules.Certificate.csproj src/Modules/Certificate/
COPY src/Modules/Ambassador/FAME.Modules.Ambassador.csproj src/Modules/Ambassador/
COPY src/Modules/Content/FAME.Modules.Content.csproj src/Modules/Content/
COPY src/Modules/Analytics/FAME.Modules.Analytics.csproj src/Modules/Analytics/
COPY src/Modules/Admin/FAME.Modules.Admin.csproj src/Modules/Admin/

# Restore dependencies
RUN dotnet restore src/FAME.Api/FAME.Api.csproj

# Copy all source code
COPY src/ src/

# Build
RUN dotnet build src/FAME.Api/FAME.Api.csproj -c Release --no-restore

# Publish
FROM build AS publish
RUN dotnet publish src/FAME.Api/FAME.Api.csproj -c Release --no-build -o /app/publish

# Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS runtime
WORKDIR /app

# Security: run as non-root
RUN addgroup -g 1001 -S fame && adduser -u 1001 -S fame -G fame
USER fame

COPY --from=publish /app/publish .

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "FAME.Api.dll"]
