# VoteSystem v4.1 Shadow Moderation Dashboard XAF

## Что добавлено

- ShadowVoteModerationRow
- ShadowModerationSummary
- ShadowModerationReport
- ShadowModerationReportServiceXaf
- Blazor page `/shadow-moderation`
- DI extension `AddRhymeContestVotingV41()`

## Что показывает dashboard

- всего оценок
- засчитанные оценки
- shadow-banned votes
- rollback votes
- группы с одинаковым IP
- группы с одинаковым fingerprint
- suspicious score
- trust score / trust level
- penalty reason

## Безопасность

- без новых таблиц БД
- без IRepository
- без dynamic
- без Oid
- только IObjectSpace + существующий ContestRating

## Подключение

Если уже есть:

```csharp
services.AddRhymeContestVotingV40();
```

можно оставить — оно теперь ведёт на v4.1.

Или явно:

```csharp
services.AddRhymeContestVotingV41();
```

## После копирования

```powershell
powershell -ExecutionPolicy Bypass -File .\cleanup_voting_to_v41.ps1
dotnet clean
dotnet build
```

Открыть:

```text
/shadow-moderation
```
