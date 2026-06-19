# VoteSystem v3.6 Delta Leaderboard XAF

## Что добавлено

- `LeaderboardDelta`
- `DeltaLeaderboardCache`
- `DeltaLeaderboardServiceXaf`
- `LiveLeaderboardRow`
- обновлённый `VoteServiceV3_5_Xaf`
- обновлённый `LiveVoteStreamService`
- совместимая регистрация `AddRhymeContestVotingV36()`

## Принцип

Было:

```text
vote -> invalidate -> full recount
```

Стало:

```text
vote -> calculate delta -> apply cache delta -> optional SignalR broadcast
```

## Безопасность

- Нет IRepository
- Нет UserReputation
- Нет Vote entity
- Нет Entry entity
- Нет Oid
- Нет dynamic
- Новые таблицы БД не нужны

## Подключение

Если уже было:

```csharp
services.AddRhymeContestVotingV34();
```

или:

```csharp
services.AddRhymeContestVotingV35();
```

можно оставить. Они теперь прокидывают v3.6.

Или явно:

```csharp
services.AddRhymeContestVotingV36();
```

## После копирования

```powershell
powershell -ExecutionPolicy Bypass -File .\cleanup_voting_to_v36.ps1
dotnet clean
dotnet build
```
