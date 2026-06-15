# Stage 8 Fix 2 — DbContext/Razor cleanup

Исправлено:

- Razor-страницы теперь инжектят контекст полным именем:
  `RhymeContest.Module.BusinessObjects.RhymeContestDbContext`.
- Добавлен совместимый alias-класс `RhymeContestEFCoreDbContext`, чтобы старые generated/partial ссылки не падали.
- Из архива исключены `bin/obj`.

После распаковки обязательно выполнить из корня решения:

```powershell
Get-ChildItem -Recurse | Unblock-File
Get-ChildItem -Recurse -Directory -Include bin,obj | Remove-Item -Recurse -Force
dotnet clean
dotnet restore
dotnet build
```

Ошибка `RCSplashScreen.resx ... web-метка` не относится к C#-коду. Это Windows Mark-of-the-Web на распакованных файлах. Команда `Unblock-File` снимает её.
