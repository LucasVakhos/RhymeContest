# Stage 18: production Docker image for RhymeContest Blazor Server
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY RhymeContest.slnx ./
COPY RhymeContest.Module/RhymeContest.Module.csproj RhymeContest.Module/
COPY RhymeContest.Blazor.Server/RhymeContest.Blazor.Server.csproj RhymeContest.Blazor.Server/
COPY RhymeContest.Win/RhymeContest.Win.csproj RhymeContest.Win/
RUN dotnet restore RhymeContest.Blazor.Server/RhymeContest.Blazor.Server.csproj

COPY . .
RUN dotnet publish RhymeContest.Blazor.Server/RhymeContest.Blazor.Server.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "RhymeContest.Blazor.Server.dll"]
