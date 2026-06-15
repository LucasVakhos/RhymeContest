RhymeContest Workflow Controllers Patch

Назначение:
    Сделать XAF-кнопки поверх наших движков.

Добавлены контроллеры:
    Controllers/ContestWorkflowController.cs
    Controllers/VoteWorkflowController.cs
    Controllers/ModeratorWorkflowController.cs
    Controllers/RevealWorkflowController.cs

ContestWorkflowController:
    - Открыть приём
    - Закрыть приём
    - Открыть голосование
    - Закрыть голосование
    - Завершить и раскрыть
    - Архивировать

VoteWorkflowController:
    - Проверить мой бюллетень
    - Показать лимиты оценок

ModeratorWorkflowController:
    - Пересчитать репутацию
    - Модераторская сводка

RevealWorkflowController:
    - Показать победителей
    - Сводка раскрытия

Главный принцип:
    UI больше не меняет Contest.Status напрямую.
    UI вызывает Controller -> Engine -> Logs.

Что проверить после вставки:
    1. namespace проекта;
    2. наличие ContestStatus значений:
        Announced, Open, VotingOpen, Results, Closed
    3. наличие полей Contest:
        Status, IsOpened, IsReceptionClosed, IsVoteClosed, IsClosed,
        StartDate, VoteDate, EndDate
    4. наличие движков:
        ContestLifecycleEngine,
        RhymeContestBallotEngine,
        ReputationEngine,
        ContestRevealEngine.
