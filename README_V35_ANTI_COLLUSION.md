# VoteSystem v3.5 Anti-Collusion XAF

## Что добавлено

- AntiCollusionServiceXaf
- Suspicion score
- Shadow-ban подозрительных голосов
- Live cache invalidation
- Обратная совместимость с VoteServiceV3_4_Xaf

## Принцип

Если голос подозрительный, он сохраняется в ContestRating, но:

```csharp
IsCounted = false;
PenaltyReason = "Anti-collusion shadow ban..."
```

Пользователь видит обычный успех, но leaderboard этот голос не учитывает.

## Не используется

- IRepository<>
- UserReputation
- Vote entity
- Entry entity
- Oid
- dynamic
- новые таблицы БД

## Куда копировать

Содержимое архива разложено по путям проекта.

После копирования:

```powershell
powershell -ExecutionPolicy Bypass -File .\cleanup_voting_to_v35.ps1
dotnet clean
dotnet build
```

## Startup.cs

Если у тебя уже было:

```csharp
services.AddRhymeContestVotingV34();
```

можно оставить. Оно теперь прокидывает v3.5.

Или заменить на:

```csharp
services.AddRhymeContestVotingV35();
```
