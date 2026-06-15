Исправление ambiguous route.

RhymeContest.Win не трогается.

Файл:
- RhymeContest.Blazor.Server/Pages/Home.razor

Что изменено:
- маршрут @page "/" заменён на @page "/home".

Причина:
- корневой маршрут уже занимает XAF MainPage: DevExpress.ExpressApp.Blazor.Pages.MainPage.
- второй @page "/" в Home.razor создавал конфликт маршрутов.

Распаковать поверх проекта с заменой файла.
