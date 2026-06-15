BIG STEP 6: Contest lifecycle + topic shortlist business model

Реализовано по описанному сценарию:

- После закрытия предыдущего конкурса можно открыть фазу сбора тем.
- Сбор тем хранится в ContestTopicSuggestion.
- У предложения есть признак IsWinnerPriority: темы победителей идут с приоритетом.
- Модераторы/админ/ведущий могут голосовать за предложение через ContestTopicSelectionVote.
- ContestLifecycleEngine.BuildShortList выбирает до Contest.MaxMainTopics основных тем, по умолчанию 5.
- ContestTopic хранит уже опубликованные темы конкурса.
- Бонусная тема помечается IsBonus = true.
- Для бонусной темы включены правила:
  AllowsPreviouslyPublished = true,
  RequiresMainEntryBeforeBonus = true.
- ContestLifecycleEngine.CanSubmitEntry запрещает подачу на бонусную тему, если у автора ещё нет принятой работы на основную тему этого же конкурса.
- ContestAnnouncementBuilder генерирует текст объявления в стиле примера из OK.

Новые файлы:
BusinessObjects/Lifecycle/ContestLifecycleStatus.cs
BusinessObjects/Lifecycle/ContestTopicKind.cs
BusinessObjects/Lifecycle/TopicSuggestionStatus.cs
BusinessObjects/Lifecycle/TopicSelectionVoteDecision.cs
BusinessObjects/Lifecycle/TopicSubmissionDecision.cs
BusinessObjects/Lifecycle/ContestTopicSuggestion.cs
BusinessObjects/Lifecycle/ContestTopicSelectionVote.cs
BusinessObjects/Lifecycle/ContestTopic.cs
BusinessObjects/Lifecycle/ContestLifecycleEngine.cs
BusinessObjects/Lifecycle/ContestAnnouncementBuilder.cs
BusinessObjects/Lifecycle/README_CONTEST_LIFECYCLE_TOPICS.txt

Изменены:
BusinessObjects/Contest.cs
BusinessObjects/ContestEntry.cs
BusinessObjects/RhymeContestDbContext.cs
Module.cs

Важно:
- dotnet build в контейнере не запускался: SDK отсутствует.
- Это доменный слой и EF/XAF-экспорт. Следующий шаг: UI Actions / Controllers для кнопок
  "Открыть сбор тем", "Сформировать шорт-лист", "Опубликовать темы", "Проверить бонусную подачу".
