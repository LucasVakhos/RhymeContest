# Stage 19 XAF EFCore Provider Fix

Исправляет runtime-падение XAF `ObjectDisposedException: IServiceProvider` при создании SecuredEFCoreObjectSpaceProvider.

Что меняется:
- `UseConnectionString(connectionString)` заменён на прямой `UseSqlServer(connectionString)`;
- включены XAF EF Core proxies: `UseChangeTrackingProxies()` и `UseObjectSpaceLinkProxies()`;
- патч применён к Blazor и Win startup;
- скрипт чистит `bin/obj`.

Запуск:

```powershell
.\FIX_STAGE19_XAF_EFCORE_PROVIDER.ps1
dotnet clean
dotnet restore --no-cache
dotnet build
```
