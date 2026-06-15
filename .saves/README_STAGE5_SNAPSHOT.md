# RhymeContest — Stage 5 Snapshot

Добавлен полноценный слой snapshot для фиксации итогов конкурса на момент раскрытия.

## Что добавлено/усилено

1. `ContestRevealSnapshot`
   - хранит название конкурса, статус, даты открытия/голосования/закрытия/раскрытия;
   - хранит сводку: количество работ, количество оценок, количество штрафов;
   - имеет `IsLocked`, чтобы явно помечать снимок как финальный.

2. `ContestRevealEntrySnapshot`
   - хранит ID исходной работы;
   - номер работы;
   - тему;
   - название;
   - текст стиха на момент раскрытия;
   - имя автора на момент раскрытия;
   - ID исходного автора;
   - итоговые баллы, место, признак победителя.

3. `ContestRevealRatingSnapshot`
   - хранит ID исходной оценки;
   - оценку;
   - штраф;
   - итог к зачёту;
   - комментарий;
   - дату оценки;
   - флаг `VoterHiddenForever = true`.

4. `ContestRevealEngine`
   - теперь не создаёт второй снимок для того же конкурса;
   - если снимок уже есть, возвращает существующий;
   - фиксирует все данные в отдельные поля, чтобы дальнейшие правки живых объектов не меняли итоги.

5. `Contest`
   - добавлена коллекция `RevealSnapshots`.

6. `RhymeContestEFCoreDbContext`
   - добавлена связь `Contest -> RevealSnapshots`;
   - добавлен уникальный индекс по `ContestId`, чтобы один конкурс имел один финальный snapshot.

## После распаковки

Если Windows пометила файлы как скачанные из интернета:

```powershell
Get-ChildItem -Recurse | Unblock-File
```

## EF Core

После патча нужна миграция, потому что изменены бизнес-объекты:

```powershell
Add-Migration Stage5RevealSnapshot
Update-Database
```

или через CLI, если у проекта настроен design-time context:

```bash
dotnet ef migrations add Stage5RevealSnapshot -p RhymeContest.Module -s RhymeContest.Blazor.Server
dotnet ef database update -p RhymeContest.Module -s RhymeContest.Blazor.Server
```

## Важно

`dotnet` в среде сборки патча недоступен, поэтому локальную компиляцию нужно выполнить в Visual Studio.
Если появится ошибка компиляции, первым делом сделай:

```bash
dotnet clean
dotnet restore
dotnet build
```

и удали старые `bin/obj`, если Visual Studio тащит кэш.
