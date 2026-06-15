# Stage 18 CPM Full Restore Fix

Исправляет NU1010 для всех известных PackageReference при включённом Central Package Management.

Что сделано:
- добавлен полный `Directory.Packages.props`;
- удалён/отключён дубль `RhymeContest.Module/DatabaseUpdate.cs`, если рядом есть `DatabaseUpdate/Updater.cs`;
- удалены `bin/obj`;
- добавлен `nuget.config` с nuget.org, не очищающий пользовательские DevExpress sources.

Команды после распаковки:

```powershell
cd E:\CS\26\RhymeContest.Projects\RhymeContest
.\FIX_CPM_FULL_RESTORE.ps1
dotnet restore --no-cache
dotnet build
```

Если после этого DevExpress-пакеты не найдутся, нужно проверить DevExpress NuGet source в Visual Studio / NuGet.Config.
