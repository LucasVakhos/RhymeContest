# Stage 20 — Live Contest Cycle

Что добавлено:

- `ContestStage20CycleEngine` — единый движок конкурсного цикла:
  - открыть приём работ;
  - принять стих на модерацию;
  - допустить с номером 001/002/003;
  - отклонить с обязательной причиной;
  - открыть голосование;
  - закрыть голосование и пересчитать результаты;
  - раскрыть авторов и создать reveal snapshot.
- `ContestStage20WorkflowController` — XAF-кнопки на карточке конкурса.
- `/contest/{id}/cycle` — публичная scc-страница состояния конкурса и заявки автора.
- Дополнительная защита: удаление `UseChangeTrackingProxies()` из Blazor/Win startup.
- Регистрация `ContestSubmissionRequest` в `RhymeContestDbContext`, если её ещё нет.

Запуск:

```powershell
.\FIX_STAGE20_LIVE_CONTEST_CYCLE.ps1
dotnet restore --no-cache
dotnet build
```

Правило Stage 20:

Автор подаёт стих прямо в текущем конкурсе. Пока работа на модерации, он видит статус ожидания. После допуска видит номер работы. При отказе видит мотивированное сообщение.
