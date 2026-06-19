# RhymeContest 47 -> 48

Фикс зависания на публичных кнопках/ссылках.

## Причина

`_Host.cshtml` для всех путей кроме `/` показывал XAF SplashScreen и прятал Blazor-приложение в `<app class="d-none">`.
При переходе на публичные Razor-маршруты (`/contests`, `/poems`, `/register` и т.п.) Blazor-страница либо не рендерилась, либо runtime-ошибка выглядела как вечная загрузка.

Дополнительно публичные `.razor`-страницы напрямую инжектят `RhymeContestDbContext`, но обычная DI-регистрация DbContext была отключена.

## Что изменено

1. `App.razor`
   - добавлен стандартный Blazor `Router`;
   - публичные `@page` компоненты открываются обычным Blazor-маршрутом;
   - неизвестные маршруты, включая XAF `/LoginPage`, отдаются в `<XafApplication />`.

2. `Pages/_Host.cshtml`
   - убран XAF SplashScreen из общего fallback;
   - убран `class="d-none"` с `<app>`.

3. `Startup.cs`
   - добавлена ручная scoped-регистрация `RhymeContestDbContext` для публичных Razor-страниц;
   - не используется `AddDbContext<RhymeContestDbContext>()`, чтобы не ломать XAF SecuredEFCore.

## Проверка

```powershell
dotnet clean
dotnet restore
dotnet build
dotnet run --project .\RhymeContest.Blazor.Server
```

Проверить:

- `/`
- `/contests`
- `/poems`
- `/register`
- `/LoginPage`
- `/shadow-moderation`
