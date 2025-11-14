FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /usr/app

COPY . .

# Restore as distinct layers
RUN dotnet restore MyApp/MyApp.csproj

# Build and publish a release
RUN dotnet publish -o out

# Build runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0

WORKDIR /usr/app

COPY --from=build /usr/app/out .

ENTRYPOINT ["dotnet", "MyApp.dll"]
