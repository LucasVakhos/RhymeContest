# Stage 8 Fix 3 — Contest alias + DbContext compatibility

Исправлено:

- конфликт имени Razor-страницы `Pages/Contest.razor` с бизнес-объектом `RhymeContest.Module.BusinessObjects.Contest`;
- Razor-страницы теперь используют alias `BO.Contest`, `BO.ContestStatus`, `BO.RhymeContestDbContext`;
- `RhymeContestDbContext` теперь принимает общий `DbContextOptions`, чтобы совместимый алиас `RhymeContestEFCoreDbContext` не конфликтовал по generic options;
- добавлен класс-алиас `RhymeContestEFCoreDbContext : RhymeContestDbContext`;
- `bin/obj` удалены из архива.

После распаковки при необходимости:

```powershell
powershell -ExecutionPolicy Bypass -File .\UNBLOCK_AND_CLEAN_AFTER_EXTRACT.ps1
```
