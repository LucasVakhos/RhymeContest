# Stage 19 Routing Ambiguity Fix

Исправляет runtime-ошибку:

`AmbiguousMatchException: The request matched multiple endpoints. Matches: /_Host /Index /_Host`

Что делает скрипт:

1. Отключает `RhymeContest.Blazor.Server\Pages\Index.cshtml`, переименовывая его в `Index.cshtml.disabled`.
2. Меняет маршрут в `Pages\_Host.cshtml` с `@page "/"` на `@page "/_Host"`.
3. Оставляет `endpoints.MapFallbackToPage("/_Host")` главным входом Blazor.

Команды:

```powershell
.\FIX_STAGE19_ROUTING_AMBIGUITY.ps1
dotnet restore --no-cache
dotnet build
dotnet run --project .\RhymeContest.Blazor.Server\RhymeContest.Blazor.Server.csproj
```
