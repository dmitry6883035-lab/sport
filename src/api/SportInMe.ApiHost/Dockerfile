FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY src/api/SportInMe.ApiContracts/SportInMe.ApiContracts.csproj api/SportInMe.ApiContracts/
COPY src/api/SportInMe.Core/SportInMe.Core.csproj api/SportInMe.Core/
COPY src/api/SportInMe.Data/SportInMe.Data.csproj api/SportInMe.Data/
COPY src/api/SportInMe.Logic/SportInMe.Logic.csproj api/SportInMe.Logic/
COPY src/api/SportInMe.ApiHost/SportInMe.ApiHost.csproj api/SportInMe.ApiHost/

RUN dotnet restore api/SportInMe.ApiHost/SportInMe.ApiHost.csproj

COPY src/api/SportInMe.ApiContracts/ api/SportInMe.ApiContracts/
COPY src/api/SportInMe.Core/ api/SportInMe.Core/
COPY src/api/SportInMe.Data/ api/SportInMe.Data/
COPY src/api/SportInMe.Logic/ api/SportInMe.Logic/
COPY src/api/SportInMe.ApiHost/ api/SportInMe.ApiHost/

WORKDIR /src/api/SportInMe.ApiHost
RUN dotnet publish -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8088
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8088
ENTRYPOINT ["dotnet", "SportInMe.ApiHost.dll"]
