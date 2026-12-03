# BUILD STAGE
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution files first (IMPORTANT for Core reference)
COPY . .

# Restore API project (Core is included via solution reference)
RUN dotnet restore GLMS.API/GLMS.API.csproj

# Publish API
RUN dotnet publish GLMS.API/GLMS.API.csproj -c Release -o /app/publish

# RUNTIME STAGE
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080

ENTRYPOINT ["dotnet", "GLMS.API.dll"]