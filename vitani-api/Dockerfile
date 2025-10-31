FROM mcr.microsoft.com/dotnet/sdk:9.0.10 AS build
WORKDIR /App

COPY . ./
# Restore as distinct layers
RUN dotnet restore

# Build and publish a release
RUN dotnet publish -c Release -o out

FROM mcr.microsoft.com/dotnet/aspnet:9.0.10
WORKDIR /App
COPY --from=build /App/out .
ENTRYPOINT ["dotnet", "vitani-api.dll"]
