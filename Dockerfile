# Stage 1: Build & Restore
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy project files for layer caching
COPY ["Amlak.Domain/Amlak.Domain.csproj", "Amlak.Domain/"]
COPY ["Amlak.Application/Amlak.Application.csproj", "Amlak.Application/"]
COPY ["Amlak.Infrastructure/Amlak.Infrastructure.csproj", "Amlak.Infrastructure/"]
COPY ["Amlak.API/Amlak.API.csproj", "Amlak.API/"]

# Restore dependencies
RUN dotnet restore "Amlak.API/Amlak.API.csproj"

# Copy full source and build
COPY . .
WORKDIR "/src/Amlak.API"
RUN dotnet build "Amlak.API.csproj" -c Release -o /app/build

# Stage 2: Publish
FROM build AS publish
RUN dotnet publish "Amlak.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 3: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 5000

ENV ASPNETCORE_URLS=http://+:5000
ENV ASPNETCORE_ENVIRONMENT=Production

COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Amlak.API.dll"]
