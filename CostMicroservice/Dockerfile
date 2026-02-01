# Use Microsoft's official .NET image.
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /source

# Copy everything
COPY MathMicroservice.Client/. ./MathMicroservice.Client/
COPY CostMicroservice/. ./CostMicroservice/

# Build and publish
WORKDIR /source/CostMicroservice
RUN dotnet publish -c Release -o /app

# Build runtime image
FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build /app .
EXPOSE 8080
ENTRYPOINT ["dotnet", "CostMicroservice.dll"]
