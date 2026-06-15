Stage 18 hard clean fix

Исправлено:
1. Убран дубликат RhymeContest.Module.DatabaseUpdate.Updater.
   - рабочий файл оставлен только: RhymeContest.Module/DatabaseUpdate/Updater.cs
   - корневой RhymeContest.Module/DatabaseUpdate.cs переименован в DatabaseUpdate.RootDuplicate.cs.disabled.txt

2. Убран Microsoft.AspNetCore.SignalR.Client из RhymeContest.Blazor.Server.csproj.
   Причина: при сборке из offline-only источников Visual Studio не находит этот NuGet-пакет.
   Серверные Hub-классы оставлены, потому что они входят в ASP.NET Core shared framework.
   Blazor-компоненты LiveArena переведены на безопасный локальный режим без HubConnection.

3. Удалены bin/obj, чтобы старые project.assets.json не тянули ошибку метаданных RhymeContest.Module.dll.

После распаковки:
- Clean Solution
- Restore NuGet Packages
- Rebuild Solution

Если потребуется вернуть настоящий SignalR-клиент, нужно включить nuget.org в источниках пакетов Visual Studio или локально положить пакет Microsoft.AspNetCore.SignalR.Client в доступный NuGet source.
