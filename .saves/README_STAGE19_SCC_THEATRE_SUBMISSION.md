# Stage 19 — SCC Theatre Skin + подача стихов в текущий конкурс

Что добавлено:

1. Публичная сцена конкурса на `scc-*` классах:
   - `scc-stage`, `scc-stage-curtain-left/right`, `scc-contest-shell`;
   - `scc-ballot`, `scc-reveal-board`, `scc-results-table`;
   - `scc-entry-card`, `scc-submission-status`, `scc-submit-form`.

2. Страница подачи стиха:
   - маршрут: `/contest/{ContestId}/submit`;
   - автор выбирает тему текущего конкурса;
   - указывает название и текст;
   - работа создаётся со статусом `Pending` и без публичного номера.

3. Авторский статус заявки:
   - `Pending`: “Стих на модерации”;
   - `Approved`: “Стих принят”, показывается номер `001`, `002` и т.д.;
   - `Rejected`: “Стих отклонён”, показывается мотивированная причина отказа из `ModerationComment`.

4. Модераторский сценарий:
   - действие “Допустить” автоматически выдаёт номер;
   - действие “Отклонить” теперь требует заполнить `Комментарий модератора`, иначе отказ не сохраняется.

5. Техническая чистка:
   - отключён старый дублирующий `DatabaseUpdate.cs`;
   - удалены `bin/obj`;
   - убрана зависимость `Microsoft.AspNetCore.SignalR.Client` из Blazor Server;
   - Live Arena переведена в offline-safe режим до подключения реального live-движка;
   - добавлен полный `Directory.Packages.props` для CPM.

После распаковки:

```powershell
cd E:\CS\26\RhymeContest.Projects\RhymeContest
dotnet restore --no-cache
dotnet build
```

Если DevExpress NuGet требует авторизацию, проверьте источник `DevExpress` в `NuGet.config` или в настройках Visual Studio.
