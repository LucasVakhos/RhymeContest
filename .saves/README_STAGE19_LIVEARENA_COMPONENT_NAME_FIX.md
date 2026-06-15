# Stage 19 LiveArena component-name fix

Исправляет конфликт двух Razor-компонентов с именем `LiveLeaderboard`:

- `Pages/LiveLeaderboard.razor` остаётся страницей.
- `Shared/LiveArena/LiveLeaderboard.razor` заменяется на `Shared/LiveArena/LiveArenaLeaderboard.razor`.
- `Pages/LiveArena.razor` теперь вызывает `<LiveArenaLeaderboard ContestId="@ContestId" />`.
- В `Startup.cs` регистрация `LiveLeaderboardService` указана полным именем класса.

Запуск:

```powershell
.\FIX_STAGE19_LIVEARENA_COMPONENT_NAME.ps1
dotnet restore --no-cache
dotnet build
```
