# Stage 9 — Reputation / Poets / Medals

Добавлен слой репутации поэтов.

## Что добавлено

### BusinessObjects/Reputation
- `PoetMedal`
- `PoetMedalKind`
- `PoetReputationEngine`

### ApplicationUser
Добавлены вычисляемые публичные показатели:
- `PublicPoetName`
- `ContestEntriesCount`
- `ContestWinsCount`
- `PrizePlacesCount`
- `CommentsCount`
- `RatingsGivenCount`
- `ReputationScore`
- коллекция `PoetMedals`

### DbContext
Добавлен:
- `DbSet<PoetMedal> PoetMedals`
- связь `ApplicationUser -> PoetMedals`

### Blazor UI
Добавлены страницы:
- `/poets` — список поэтов и рейтинг
- `/poet/{id}` — публичный профиль поэта

### CSS
Добавлены стили:
- `rc-poet-*`
- `rc-medal-*`
- `rc-reputation`

## Важно после распаковки

Если Windows снова пометила файлы как скачанные из Интернета, запусти:

```powershell
powershell -ExecutionPolicy Bypass -File .\UNBLOCK_AND_CLEAN_AFTER_EXTRACT.ps1
```

После изменения модели EF Core нужна миграция:

```bash
dotnet ef migrations add Stage9Reputation -p RhymeContest.Module -s RhymeContest.Blazor.Server
dotnet ef database update -p RhymeContest.Module -s RhymeContest.Blazor.Server
```

Если проект использует XAF Database Updater вместо ручных миграций — запусти приложение и дай XAF обновить схему обычным способом.
