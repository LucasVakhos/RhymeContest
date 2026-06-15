RhymeContest Reveal Engine Big Step

Назначение:
    Зафиксировать историческую правду конкурса после полного завершения.

Что делает:
    - снимает авторскую анонимность после полного завершения;
    - фиксирует авторов, тексты, баллы, места и победителей в snapshot-таблицах;
    - не раскрывает авторов голосов;
    - начисляет репутационные события за участие и победу;
    - запрещает повторное раскрытие уже раскрытого конкурса.

Почему нужен snapshot:
    Автор может позже изменить псевдоним, удалить профиль или отредактировать текст.
    История конкурса должна оставаться неизменной.

Добавлены:
    ContestRevealState.cs
    ContestRevealSnapshot.cs
    ContestRevealEntrySnapshot.cs
    ContestRevealResult.cs
    ContestRevealEngine.cs

Сценарий применения:
    1. Закрыть приём работ.
    2. Закрыть голосование.
    3. Применить штрафы за неполные бюллетени.
    4. Пересчитать суммы.
    5. RevealContest(...).
    6. Показать архивные результаты из ContestRevealSnapshot.

Пример:

var revealEngine = new ContestRevealEngine();

var result = revealEngine.RevealContest(
    objectSpace,
    contest,
    SecuritySystem.CurrentUser as ApplicationUser,
    "Финальное раскрытие конкурса.");

if (!result.Success)
{
    throw new UserFriendlyException(result.Message);
}

Главный принцип:
    Голоса остаются инкогнито навсегда.
    Авторы работ раскрываются после полного окончания.
    История результата фиксируется отдельно от живых сущностей.
