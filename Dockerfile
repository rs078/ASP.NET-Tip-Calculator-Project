# Stage 1: Build the app
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy and restore dependencies first (better Docker layer caching)
COPY ["New folder (2).csproj", "New folder (2).csproj"]
RUN dotnet restore "New folder (2).csproj"

# Copy everything else and publish
COPY . .
RUN dotnet publish "New folder (2).csproj" -c Release -o /app/publish

# Stage 2: Runtime image (smaller than SDK image)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# Render injects a PORT environment variable — tell Kestrel to use it
ENV ASPNETCORE_URLS=http://+:10000
EXPOSE 10000

ENTRYPOINT ["dotnet", "New folder (2).dll"]
