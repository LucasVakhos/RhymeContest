RhymeContest Score Limit Rules Patch

Новая модель голосования:

Голосование идёт прямо в конкурсе, под каждым стихотворением:
    оценка + комментарий.

Но допустимое количество оценок задаётся правилами конкурса.

Классическая схема:
    5 — лимит 1
    4 — лимит 2
    3 — без лимита
    2 — лимит 2
    1 — лимит 1

Другая возможная схема:
    5 — лимит 3
    4 — лимит 4
    3 — без лимита
    2 — лимит 5
    1 — лимит 0

Это хранится в ContestScoreLimitRule:
    Score
    Limit
    IsUnlimited
    IsDefaultWhenLimitExceeded

Важно:
    Limit = 0 и IsUnlimited = false означает: оценка запрещена.
    Для схемы "1-0 лимит" это ровно то, что нужно.

Когда лимитная оценка закончилась:
    пользователь пытается поставить 5,
    но лимит 5 уже исчерпан,
    система автоматически меняет оценку на default, обычно 3.

Голос за себя:
    разрешён,
    но IsCounted = false.

Лимит оценок считается по бюллетеню пользователя в рамках конкурса.
Для авторского самоголоса оценка тоже считается частью бюллетеня,
но в итоговую сумму работы не попадает.

Новые файлы:
    BusinessObjects/Security/ContestScoreLimitRule.cs
    BusinessObjects/Security/ScoreLimitDecision.cs
    BusinessObjects/Security/RhymeContestScoreLimitEngine.cs

Изменённые файлы:
    Contest.cs
    ContestEntry.cs
    ContestRating.cs
    RhymeContestDbContext.cs
    Module.cs
    Updater.cs
