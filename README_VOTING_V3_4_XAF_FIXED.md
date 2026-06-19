# VoteSystem v3.4 Reddit Scale XAF Fixed

Исправлено под реальную модель RhymeContest:

- нет IRepository<>
- нет UserReputation
- нет Vote entity
- нет Entry entity
- нет Oid
- нет Contest.IsVotingHidden
- нет ContestRating.CreatedAt
- используется ContestRating.CreatedOn / RatedOn
- используется ApplicationUser.ID (Guid)
- используется ContestEntry.ID (int)
- используется Contest.Status == Voting и Contest.IsVoteClosed

## Куда класть

Файлы из `RhymeContest.Module/Services/Voting/` положить сюда:

`RhymeContest.Module\Services\Voting\`

Файл:

`RhymeContest.Blazor.Server/Services/Voting/VoteServiceRegistration.cs`

положить сюда:

`RhymeContest.Blazor.Server\Services\Voting\`

## Подключение в Startup.cs

Добавь using:

```csharp
using RhymeContest.Blazor.Server.Services.Voting;
```

И в ConfigureServices:

```csharp
services.AddRhymeContestVotingV34();
```

## UI правило

Под работами автора панель голосования не показывать:

```csharp
@if (voteService.CanShowVotePanel(currentUser, entry))
{
    // Vote panel
}
```

## Команды

```powershell
.\cleanup_voting_legacy.ps1
dotnet clean
dotnet build
```
