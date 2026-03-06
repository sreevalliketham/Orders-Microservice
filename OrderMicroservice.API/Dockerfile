# ===============================
# Stage 0: Base (runtime)
# ===============================
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# ===============================
# Stage 1: Build
# ===============================
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy csproj first (restore cache)
COPY ["OrderMicroservice.API/OrderMicroservice.API.csproj", "OrderMicroservice.API/"]
COPY ["BusinessAccessLayer/BusinessAccessLayer.csproj", "BusinessAccessLayer/"]
COPY ["DataAccess Layer/DataAccess Layer.csproj", "DataAccess Layer/"]

# Restore API project
RUN dotnet restore "OrderMicroservice.API/OrderMicroservice.API.csproj"

# Copy remaining source
COPY . .

# Build
WORKDIR /src/OrderMicroservice.API
RUN dotnet build "OrderMicroservice.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

# ===============================
# Stage 2: Publish
# ===============================
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "OrderMicroservice.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# ===============================
# Stage 3: Final
# ===============================
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "OrderMicroservice.API.dll"]