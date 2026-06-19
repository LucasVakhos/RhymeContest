# VoteSystem v4.0 Trust Score Engine XAF

## Что добавлено

- `TrustScoreBreakdown`
- `TrustScoreServiceXaf`
- обновлённый `ReputationServiceXaf`
- обновлённый `VoteServiceV3_5_Xaf`
- обновлённая регистрация `AddRhymeContestVotingV40()`

## Что учитывает trust score

Плюсы:

- ReputationScore
- XP
- streak
- количество работ
- количество оценок
- комментарии
- доля засчитанных голосов

Минусы:

- rollback голосов
- anti-collusion shadow-ban
- длительная неактивность

## Уровни

- `Blocked` < 20
- `Limited` < 35
- `Normal` < 70
- `Trusted` < 90
- `Elite` >= 90

## Поведение

Если trust слишком низкий, голос принимается, но:

```csharp
IsCounted = false;
PenaltyReason = "Trust score too low..."
```

То есть пользователь не получает прямого конфликта, но leaderboard не искажается.

## Безопасность

- без новых таблиц БД
- без IRepository
- без dynamic
- без Oid
- совместимо с v3.7 rollback

## После копирования

```powershell
powershell -ExecutionPolicy Bypass -File .\cleanup_voting_to_v40.ps1
dotnet clean
dotnet build
```

## Startup.cs

Можно оставить старое:

```csharp
services.AddRhymeContestVotingV34();
```

или явно поставить:

```csharp
services.AddRhymeContestVotingV40();
```
