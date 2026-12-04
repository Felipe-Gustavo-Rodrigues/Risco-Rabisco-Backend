FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["RiscoERabisco.csproj", "./"]
RUN dotnet restore "RiscoERabisco.csproj"

COPY . .
RUN dotnet publish "RiscoERabisco.csproj" -c Release -o /app/publish

# Estágio de execução
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:${PORT:-8080}
EXPOSE 8080

ENTRYPOINT ["dotnet", "RiscoERabisco.dll"]
