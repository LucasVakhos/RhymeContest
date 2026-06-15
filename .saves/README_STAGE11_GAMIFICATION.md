# Stage 11 — Gamification

Добавлено:

- `BusinessObjects/Gamification`:
  - `PoetBadge`, `PoetBadgeAward`
  - `DailyTask`, `DailyTaskProgress`
  - `FeaturedPoem`
  - `PoetGamificationEngine`
  - enum-ы уровней, значков, задач и редакционных подборок
- Расширен `ApplicationUser`:
  - `Xp`
  - `Level`
  - `NextLevelXp`
  - `CurrentStreak`
  - `BestStreak`
  - `LastActiveOn`
  - коллекции значков и прогресса задач
- Расширен `RhymeContestDbContext`:
  - DbSet-ы новых сущностей
  - связи EF Core
- Добавлены страницы:
  - `/hall-of-fame`
  - `/trending`
  - `/daily-tasks`
- Добавлены стили для игровых карточек.

После распаковки:

```powershell
powershell -ExecutionPolicy Bypass -File .\UNBLOCK_AND_CLEAN_AFTER_EXTRACT.ps1
```

Потом:

```bash
dotnet clean
dotnet build
```

Нужна миграция EF/XAF database update для новых таблиц.
