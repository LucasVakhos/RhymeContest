# Stage 8 Fix 1 — DbContext name normalization

Исправлено:

- `RhymeContestEFCoreDbContext` переименован в `RhymeContestDbContext`.
- Все ссылки в Blazor/Win Startup и Razor-страницах переведены на `RhymeContestDbContext`.
- Удалены `bin/obj` из архива, чтобы Visual Studio не брала старые metadata/ref dll.

После распаковки обязательно выполнить в корне решения:

```powershell
Get-ChildItem -Recurse | Unblock-File
```

Затем:

```powershell
dotnet clean
dotnet restore
dotnet build
```

Ошибка `RCSplashScreen.resx находится в Интернете или ограниченной зоне` — это Mark-of-the-Web Windows, не ошибка кода. Она снимается только локально после распаковки командой `Unblock-File`.
