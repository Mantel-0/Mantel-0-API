FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["Mantel-0-API.csproj", "./"]
RUN dotnet restore "Mantel-0-API.csproj"

COPY . .
RUN dotnet publish "Mantel-0-API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Mantel-0-API.dll"]