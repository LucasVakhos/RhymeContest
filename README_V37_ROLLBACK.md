# VoteSystem v3.7 Rollback XAF

## Что добавлено

- VoteRollbackCommand
- VoteRollbackResult
- VoteRollbackServiceXaf
- rollback одного голоса
- rollback всех голосов пользователя
- rollback по fingerprint
- rollback по IP
- reversible delta leaderboard

## Принцип

Откат не удаляет запись ContestRating.

Он делает:

```csharp
rating.IsCounted = false;
rating.PenaltyReason = "Rollback: ...";
```

И применяет отрицательный delta:

```text
old score 15 -> rollback score 5 -> leaderboard delta -5
```

## Примеры использования

```csharp
rollback.RollbackSingle(entryId, voterId, "Ошибка модерации", moderatorId);
rollback.RollbackByVoter(voterId, "Накрутка", moderatorId);
rollback.RollbackByFingerprint(fp, "Одинаковый fingerprint", moderatorId);
rollback.RollbackByIp(ip, "Одинаковый IP", moderatorId);
```

## Подключение

Если у тебя уже стоит:

```csharp
services.AddRhymeContestVotingV34();
```

или `V35/V36`, можно оставить. Они теперь ведут на v3.7.

Или явно:

```csharp
services.AddRhymeContestVotingV37();
```

## После копирования

```powershell
powershell -ExecutionPolicy Bypass -File .\cleanup_voting_to_v37.ps1
dotnet clean
dotnet build
```

## Важно

Без новых таблиц БД.
Без IRepository.
Без dynamic.
Без Oid.
