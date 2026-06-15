BIG STEP 4 — int ID ядро конкурса + раскрытие итогов + репутация

Что сделано:

1. Конкурсное ядро переведено с DevExpress BaseObject на собственный IntBaseObject:
   - Contest : IntBaseObject
   - ContestEntry : IntBaseObject
   - ContestRating : IntBaseObject

2. ContestRating.ContestEntryId переведён с Guid? на int?, потому что ContestEntry теперь int-ID.
   VoterId пока остаётся Guid?, потому что ApplicationUser всё ещё наследуется от PermissionPolicyUser DevExpress.

3. IntBaseObject подготовлен как реально маппируемая EF/XAF база:
   - ID int [Key]
   - GCRecord маппируется для deferred deletion
   - OptimisticLockField маппируется как concurrency token

4. DbContext дополнен конфигурацией IntBaseObject для:
   - Contest
   - ContestEntry
   - ContestRating
   - ContestRevealSnapshot
   - ContestRevealEntrySnapshot
   - ReputationEvent

5. Добавлены устойчивые сущности раскрытия итогов:
   - ContestRevealSnapshot
   - ContestRevealEntrySnapshot

6. Добавлен минимальный Reputation Engine:
   - ReputationEventType
   - ReputationEvent
   - IReputationEngine
   - ReputationEngine

7. ContestRevealEngine теперь фиксирует:
   - участие автора
   - победу автора
   - снимок автора, названия, текста, баллов и места

8. Module.cs экспортирует новые XAF-типы:
   - ContestRevealSnapshot
   - ContestRevealEntrySnapshot
   - ReputationEvent

Важное ограничение текущего шага:
ApplicationUser пока оставлен на DevExpress PermissionPolicyUser, поэтому его ID остаётся Guid.
Это сознательно: полный int-ID Security User требует отдельного прохода по XAF Security, LoginInfo и стандартным PermissionPolicyRole.

Проверка:
В контейнере нет dotnet SDK, поэтому dotnet build здесь не запускался.
Команда для локальной проверки:

dotnet clean
dotnet restore
dotnet build

Если после сборки DevExpress попросит явные FK-имена для shadow properties UserID/ContestID/ContestEntryID — следующий проход будет миграционно-конфигурационный.
