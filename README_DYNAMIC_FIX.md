# Live Reddit Mode v3.4 dynamic fix

Причина текущей ошибки:

`LiveVoteStreamService.cs` использовал:

```csharp
var entry = os.GetObjectByKey<dynamic>(entryId);
entry.Votes?.Sum(v => ...)
```

Из-за `dynamic` компилятор не может принять лямбду внутри `Sum`.

Исправление:
- `Guid entryId` заменён на `int entryId`
- `dynamic` удалён
- используется `ContestEntry`
- live score считается по `entry.Ratings`
- `LiveVoteIntegration.OnVoteChanged(Guid)` заменён на `OnVoteChanged(int)`

Куда копировать:

- `RhymeContest.Module/Services/Live/LiveVoteStreamService.cs`
- `RhymeContest.Module/Services/Live/LiveVoteIntegration.cs`

Потом:

```powershell
dotnet clean
dotnet build
```
