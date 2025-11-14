#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src
COPY ["VirtualAccountPortal.API/VirtualAccountPortal.API.csproj", "VirtualAccountPortal.API/"]
RUN dotnet restore "VirtualAccountPortal.API/VirtualAccountPortal.API.csproj"
COPY . .
WORKDIR "/src/VirtualAccountPortal.API"
RUN dotnet build "VirtualAccountPortal.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "VirtualAccountPortal.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "VirtualAccountPortal.API.dll"]