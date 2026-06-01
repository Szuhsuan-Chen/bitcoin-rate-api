FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["CathayBitcoinApi/CathayBitcoinApi.csproj", "CathayBitcoinApi/"]
RUN dotnet restore "CathayBitcoinApi/CathayBitcoinApi.csproj"
COPY . .
WORKDIR "/src/CathayBitcoinApi"
RUN dotnet build "CathayBitcoinApi.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "CathayBitcoinApi.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "CathayBitcoinApi.dll"]
