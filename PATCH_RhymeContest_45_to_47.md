# RhymeContest 45 -> 47

## Исправление DI для dotnet ef / XAF services

Перевёл сервисы, которые ломали EF Tools при построении Host, с прямого внедрения `IObjectSpace` на `IObjectSpaceFactory`.

Изменены:

- `RhymeContest.Module/Services/Voting/AntiCollusionServiceXaf.cs`
- `RhymeContest.Module/Services/Voting/DeltaLeaderboardCache.cs`
- `RhymeContest.Module/Services/Voting/DeltaLeaderboardServiceXaf.cs`
- `RhymeContest.Module/Services/Voting/TrustScoreServiceXaf.cs`
- `RhymeContest.Module/Services/Voting/VoteRollbackServiceXaf.cs`
- `RhymeContest.Module/Services/Voting/VoteServiceV3_5_Xaf.cs`
- `RhymeContest.Module/Services/Voting/VoteServiceV3_4_Xaf.cs`
- `RhymeContest.Module/Services/Live/LiveVoteStreamService.cs`

Теперь `IObjectSpace` создаётся локально внутри методов через:

```csharp
using var objectSpace = objectSpaceFactory.CreateObjectSpace(typeof(SomeBusinessObject));
```

Это должно убрать ошибки вида:

```text
Unable to resolve service for type 'DevExpress.ExpressApp.IObjectSpace'
```

при выполнении:

```powershell
dotnet ef database update
```

## Проверка

```powershell
cd C:\Users\user\source\repos\RhymeContest

dotnet clean
dotnet restore
dotnet build

dotnet ef database update `
  --project .\RhymeContest.Module\RhymeContest.Module.csproj `
  --startup-project .\RhymeContest.Blazor.Server\RhymeContest.Blazor.Server.csproj
```

Если DbContext находится не в Module, выполнить:

```powershell
dir -Recurse *DbContext*.cs
```
