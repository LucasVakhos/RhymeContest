# v3.6 Title / FullName fix

Исправляет ошибки:

- ContestEntry не содержит Title
- ApplicationUser не содержит FullName

Заменено на:

```csharp
Title = $"Работа #{entry.ID}"
AuthorName = entry.Author?.UserName ?? "Автор"
```

Заменить файлы:

- RhymeContest.Module/Services/Voting/DeltaLeaderboardServiceXaf.cs
- RhymeContest.Module/Services/Live/LiveVoteStreamService.cs

Потом:

```powershell
dotnet clean
dotnet build
```
