# RhymeContest Stage 6 — Security masking, scoreboard, moderation, blind numbers

## Что добавлено

### 1. Модерация работ
`ContestEntry` получил статус:

- `Pending` — ожидает модерации;
- `Approved` — допущено;
- `Rejected` — отклонено.

Добавлены поля:

- `ModerationStatus`;
- `ModeratedOn`;
- `ModerationComment`.

Добавлен контроллер `ContestEntryModerationController`:

- `Допустить`;
- `Отклонить`;
- `Выдать номер`.

### 2. Blind numbering
При допуске или открытии голосования одобренные работы получают публичные номера:

```text
001
002
003
...
```

Номер хранится в `ContestEntry.EntryNumber`, отображается через `PublicNumber`.

### 3. Scoreboard engine
`ContestEntry` получил поля:

- `TotalScore`;
- `VoteCount`;
- `AverageScore`;
- `Rank`;
- `IsWinner`.

`ContestLifecycleEngine.CalculateResults()` теперь считает сумму, количество оценок, средний балл, место и победителя только по допущенным работам.

Добавлен `ContestScoreboardController`:

- `Пересчитать таблицу`;
- `Таблица мест`.

### 4. Anti-cheat layer
Усилены проверки в `ContestRating` и `RhymeContestBallotEngine`:

- нельзя голосовать вне стадии Voting;
- нельзя голосовать за свою работу;
- нельзя голосовать за снятую / внеконкурсную / не допущенную работу;
- нельзя голосовать дважды за одну работу;
- нельзя использовать одну оценку дважды по правилу 5-1;
- оценка ограничена диапазоном 1..5.

### 5. Security masking / UI masking
Добавлена первичная XAF-маскировка через `Appearance`:

- автор скрыт для обычных пользователей до reveal;
- голосующий скрыт для обычных пользователей всегда;
- комментарий к оценке скрыт для обычных пользователей до закрытия голосования;
- поля работы блокируются в UI после начала голосования.

Важно: это UI-level masking. Для окончательной промышленной защиты следующим этапом лучше добавить полноценные XAF Security permissions / criteria permissions.

### 6. Snapshot расширен
`ContestRevealEntrySnapshot` теперь фиксирует:

- итоговые баллы;
- количество оценок;
- средний балл;
- место;
- победителя.

## После распаковки

Если Windows ругается на `.resx`, запустить:

```powershell
.\UNBLOCK_AFTER_ZIP_EXTRACT.ps1
```

После изменения модели нужна миграция EF Core.
