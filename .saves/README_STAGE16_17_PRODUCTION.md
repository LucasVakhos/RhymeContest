# RhymeContest Stage 16 + 17 — Live Arena UI + Production Hardening

## Stage 16

Добавлены файлы Live Arena:

- `RhymeContest.Blazor.Server/Pages/LiveArena.razor`
- `RhymeContest.Blazor.Server/Shared/LiveArena/LiveLeaderboard.razor`
- `RhymeContest.Blazor.Server/Shared/LiveArena/LiveChat.razor`
- `RhymeContest.Blazor.Server/Shared/LiveArena/LivePresence.razor`
- `RhymeContest.Blazor.Server/Shared/LiveArena/VoteFxLayer.razor`

Маршрут:

```text
/arena/{ContestId}
```

## Stage 17

Добавлены production-службы:

- `VoteGuard` — антиспам голосования;
- `SignalRRateLimiter` — ограничение частоты вызовов Hub;
- `LeaderboardCache` — кеш лидерборда;
- `LiveLeaderboardService` — live leaderboard backend;
- `appsettings.Production.json` — production defaults.

`LiveContestHub` переведён на группы вида:

```text
contest_{id}
```

И зарегистрирован endpoint:

```csharp
endpoints.MapHub<LiveContestHub>("/hubs/live-contest");
```

## После распаковки

```powershell
powershell -ExecutionPolicy Bypass -File .\UNBLOCK_AND_CLEAN_AFTER_EXTRACT.ps1
```

Потом:

```bash
dotnet clean
dotnet restore
dotnet build
```

## Важно

Это цельный пакет поверх Stage 15/последнего архива `RhymeContest(14).zip`.
