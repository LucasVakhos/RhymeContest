BIG STEP 7: Submission Engine

Добавлен слой приёма конкурсных работ от ведущего:

1) BusinessObjects/Submission/ContestSubmissionRequest.cs
   - заявка на работу до публикации в конкурсе;
   - автор, конкурс, тема, название, текст, ссылка-источник;
   - флаг ранее опубликованного стиха;
   - статус: Received / Accepted / Rejected / NeedsClarification;
   - связь с принятой ContestEntry.

2) BusinessObjects/Submission/ContestSubmissionEngine.cs
   - проверяет фазу конкурса: приём работ должен быть открыт;
   - проверяет дедлайн SubmissionEndsAt;
   - запрещает ранее опубликованные работы на основных темах;
   - разрешает ранее опубликованные работы только на бонусной теме;
   - требует сначала принятую работу на основную тему перед бонусом;
   - запрещает вторую принятую работу автора на ту же тему;
   - создаёт ContestEntry из заявки и присваивает следующий номер.

3) Contest.cs
   - добавлена коллекция SubmissionRequests.

4) RhymeContestDbContext.cs
   - добавлен DbSet<ContestSubmissionRequest>;
   - добавлена EF-конфигурация статуса, связей, индексов.

Сборка в контейнере не запускалась: dotnet SDK здесь отсутствует.
