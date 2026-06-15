# Stage 7 Fix 1

Исправлено:
- В `RhymeContest.Blazor.Server/Pages/Contest.razor` приватное поле `Contest` переименовано в `CurrentContest`.
  Razor генерирует класс `Contest` для страницы `Contest.razor`, поэтому член с именем `Contest` внутри него вызывает ошибку:
  `имена членов не могут совпадать с именами типов, в которых они содержатся`.

Важно:
- Ошибка `RCSplashScreen.resx ... находится в Интернете или ограниченной зоне` не связана с кодом.
  После распаковки архива выполните в корне решения:

```powershell
Get-ChildItem -Recurse | Unblock-File
```

Затем удалите `bin`/`obj` и пересоберите.
