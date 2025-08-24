FROM mcr.microsoft.com/dotnet/aspnet:8.0@sha256:c149fe7e2be3baccf3cc91e9e6cdcca0ce70f7ca30d5f90796d983ff4f27bd9a AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0@sha256:b56053d0a8f4627047740941396e76cd9e7a9421c83b1d81b68f10e5019862d7 AS build
WORKDIR /src
COPY ["BergeBulk.API/BergeBulk.API.csproj", "BergeBulk.API/"]
COPY ["BergeBulk.Shared/BergeBulk.Shared.csproj", "BergeBulk.Shared/"]
COPY ["Modules/BergeBulk.Modules.Auth/BergeBulk.Modules.Auth.csproj", "BergeBulk.Modules.Auth/"]
COPY ["Modules/BergeBulk.Modules.Users/BergeBulk.Modules.Users.csproj", "BergeBulk.Modules.Users/"]
COPY ["Modules/BergeBulk.Modules.Vessel/BergeBulk.Modules.Vessel.csproj", "BergeBulk.Modules.Vessel/"]
RUN dotnet restore "BergeBulk.API/BergeBulk.API.csproj"
COPY . .
WORKDIR /src/BergeBulk.API
RUN dotnet build BergeBulk.API.csproj -c Release -o /app/build

FROM build AS publish
RUN dotnet publish BergeBulk.API.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "BergeBulk.API.dll"]

