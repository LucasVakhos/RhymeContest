# Stage 7 — Public Contest UI

Добавлен первый публичный UI-слой для конкурса.

## Новые/обновлённые страницы

### `/contests`
Лента конкурсов:
- активные конкурсы;
- закрытые/раскрытые/архивные конкурсы;
- карточки со статусом, датами и количеством работ;
- ссылки на детальную страницу конкурса.

### `/contest`
Открывает ближайший активный конкурс.

### `/contest/{ContestId}`
Детальная страница конкурса:
- шапка конкурса;
- статус;
- пояснение по текущей фазе;
- таблица результатов;
- если есть snapshot — таблица строится по snapshot;
- если snapshot ещё нет — таблица строится по текущим полям Entry;
- список допущенных работ;
- автор скрыт до Reveal через PublicAuthorName.

## Новые компоненты

Папка:
`RhymeContest.Blazor.Server/Shared/ContestUi`

Компоненты:
- `ContestStatusBadge.razor`
- `ContestEntryCard.razor`
- `ContestScoreboard.razor`

## CSS

Добавлены стили в:
`RhymeContest.Blazor.Server/wwwroot/css/site.css`

Префикс классов: `rc-`.

## Дополнительно исправлено

- Убраны устаревшие enum-алиасы в `/contests`:
  - `Open` → `AcceptingEntries`
  - `VotingOpen` → `Voting`
  - `Results` → `Closed`
- Добавлено `<Nullable>enable</Nullable>` в проекты.
- Исправлен `RhymeContestSecurityProvider`: больше нет бессмысленного `OfType<ApplicationRole>()` поверх `PermissionPolicyRole`.

## Важно

В этой среде нет `dotnet`, поэтому локальную компиляцию я проверить не смог.
После распаковки на Windows, если снова всплывёт `RCSplashScreen.resx` с web-mark, выполнить:

```powershell
Get-ChildItem -Recurse | Unblock-File
```

Потом:

```powershell
dotnet clean
dotnet restore
dotnet build
```
