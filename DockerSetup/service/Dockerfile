# Build
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY . ./
# If your solution has multiple projects, adjust restore/build to the service csproj
RUN dotnet restore
RUN dotnet publish -c Release -o /out

# Run
FROM mcr.microsoft.com/dotnet/runtime:9.0
WORKDIR /app
COPY --from=build /out ./
# config.json is mounted at runtime
EXPOSE 8080
ENTRYPOINT ["dotnet", "Matchmaking.Service.dll"]
