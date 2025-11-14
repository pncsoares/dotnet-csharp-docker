FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /usr/app

COPY . .

# Restore as distinct layers
RUN dotnet restore TodoApi/TodoApi.csproj

# Build and publish a release
RUN dotnet publish -o out

# Build runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0

WORKDIR /usr/app

COPY --from=build /usr/app/out .

EXPOSE $API_PORT

ENTRYPOINT ["dotnet", "TodoApi.dll"]
