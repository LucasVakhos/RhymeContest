# RhymeContest Voting System Patch

Что изменено:

1. `ContestRating` стал страховочным валидатором, а не главным движком голосования.
   - self-vote больше не падает исключением;
   - self-vote сохраняется с `IsCounted = false`;
   - дубликаты блокируются по `Voter` и `VoteFingerprint`.

2. Добавлен единый сервис:
   - `IRhymeContestVotingService`
   - `RhymeContestVotingService`

   Все UI/API/SignalR должны создавать голоса только через:

   ```csharp
   var service = new RhymeContestVotingService();
   var result = service.SubmitVote(ObjectSpace, entry, currentUser, score, comment, ip);
   ```

3. `VoteGuard` стал атомарным и больше не пропускает два быстрых параллельных клика.

4. В `DbContext` добавлены боевые уникальные индексы:
   - `ContestEntryId + VoterId`, если `VoterId IS NOT NULL`;
   - `ContestEntryId + VoteFingerprint`, если отпечаток задан.

5. Добавлен `VoteAuditTrail` в `DbContext` и `Module.AdditionalExportedTypes`.

После применения обязательно сделать миграцию:

```powershell
dotnet ef migrations add VotingSystemHardening -p RhymeContest.Module -s RhymeContest.Blazor.Server
dotnet ef database update -p RhymeContest.Module -s RhymeContest.Blazor.Server
```

Главное правило: больше не создавать `ContestRating` напрямую из UI/API/SignalR. Только через `RhymeContestVotingService`.
