# Stage 6 fix 1

Исправления после ошибок сборки:

1. `Author.cs` с legacy POCO-моделями перенесён в namespace `RhymeContest.Module.BusinessObjects.LegacyImport`, чтобы глобальные классы `Contest`, `ContestEntry` и т.п. не перебивали XAF-модели `RhymeContest.Module.BusinessObjects.Contest`.
2. Убраны обращения к `ApplicationUser.Email`, которого нет в текущей модели. Используются `DisplayName`, `Nickname`, `UserName`.
3. `RhymeContestSecurityProvider` теперь обрабатывает только роли типа `ApplicationRole`, потому что обычный `PermissionPolicyRole` не содержит `Permissions` и `ParentRole`.
4. Ошибка `RhymeContest.Module.dll not found` является каскадом от ошибок компиляции Module.
5. Если снова упадёт `RCSplashScreen.resx`, выполните в PowerShell из корня решения:

```powershell
Get-ChildItem -Recurse | Unblock-File
```

После распаковки архива можно также запустить `UNBLOCK_AFTER_ZIP_EXTRACT.ps1`.
