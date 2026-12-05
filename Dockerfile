FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY AILogAnalyzerResearch/AILogAnalyzerResearch.csproj AILogAnalyzerResearch/
RUN dotnet restore AILogAnalyzerResearch/AILogAnalyzerResearch.csproj

COPY AILogAnalyzerResearch/ AILogAnalyzerResearch/
RUN dotnet publish AILogAnalyzerResearch/AILogAnalyzerResearch.csproj -c Release -o /app/publish --no-restore /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080
ENTRYPOINT ["sh", "-c", "ASPNETCORE_URLS=http://0.0.0.0:${PORT:-8080} exec dotnet AILogAnalyzerResearch.dll"]
