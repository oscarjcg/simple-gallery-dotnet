#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["sg-dotnet/sg-dotnet.csproj", "sg-dotnet/"]
RUN dotnet restore "sg-dotnet/sg-dotnet.csproj"
COPY . .
WORKDIR "/src/sg-dotnet"

FROM build AS publish
RUN dotnet publish "sg-dotnet.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "sg-dotnet.dll"]
