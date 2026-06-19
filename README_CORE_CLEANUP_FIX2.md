# RhymeContest CoreCleanup FIX2

Этот пакет исправляет ошибку после предыдущего cleanup-пака:

`ApplicationUserLoginInfo` должен реализовывать `DevExpress.ExpressApp.Security.ISecurityUserLoginInfo`.

## Что исправлено

- восстановлен XAF/DevExpress-compatible `ApplicationUserLoginInfo`
- убрана ошибка преобразования к `ISecurityUserLoginInfo`
- исправлен nullable warning в `OkAuthService`
- исправлены nullable sender warnings в реальных файлах:
  - `BlazorApplication.cs`
  - `BlazorModule.cs`
  - `WinApplication.cs`
  - `WinModule.cs`
- добавлен скрипт удаления плохих stub-файлов из прошлого cleanup ZIP

## После копирования

```powershell
powershell -ExecutionPolicy Bypass -File .\cleanup_bad_corecleanup_files.ps1
dotnet clean
dotnet build
```
