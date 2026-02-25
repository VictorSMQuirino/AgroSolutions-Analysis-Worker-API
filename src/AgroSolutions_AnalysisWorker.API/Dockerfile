FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/AgroSolutions_AnalysisWorker.API/AgroSolutions_AnalysisWorker.API.csproj", "src/AgroSolutions_AnalysisWorker.API/"]
COPY ["src/AgroSolutions_AnalysisWorker.Application/AgroSolutions_AnalysisWorker.Application.csproj", "src/AgroSolutions_AnalysisWorker.Application/"]
COPY ["src/AgroSolutions_AnalysisWorker.Domain/AgroSolutions_AnalysisWorker.Domain.csproj", "src/AgroSolutions_AnalysisWorker.Domain/"]
COPY ["src/AgroSolutions_AnalysisWorker.Infrastructure/AgroSolutions_AnalysisWorker.Infrastructure.csproj", "src/AgroSolutions_AnalysisWorker.Infrastructure/"]
RUN dotnet restore "src/AgroSolutions_AnalysisWorker.API/AgroSolutions_AnalysisWorker.API.csproj"
COPY src/ .
WORKDIR "/src/AgroSolutions_AnalysisWorker.API"
RUN dotnet build "./AgroSolutions_AnalysisWorker.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./AgroSolutions_AnalysisWorker.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "AgroSolutions_AnalysisWorker.API.dll"]
