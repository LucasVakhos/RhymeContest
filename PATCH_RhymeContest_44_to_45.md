# PATCH RhymeContest 44 → 45

Внесено:

1. Подключена регистрация сервисов v4.1 Shadow Moderation/Voting в `Startup.cs`.

```csharp
using RhymeContest.Blazor.Server.Services.Voting;
```

```csharp
services.AddRhymeContestVotingV41();
```

2. Это чинит DI для страницы `/shadow-moderation`, где используется:

```csharp
@inject ShadowModerationReportServiceXaf ReportService
```

Проверка после распаковки:

```powershell
dotnet clean
dotnet build
dotnet run --project .\RhymeContest.Blazor.Server\RhymeContest.Blazor.Server.csproj
```

Открыть:

```text
https://localhost:*/shadow-moderation
```
