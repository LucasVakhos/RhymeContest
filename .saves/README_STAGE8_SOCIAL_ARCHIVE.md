# RhymeContest — Stage 8: Social + Archive layer

Добавлено поверх Stage 7:

## BusinessObjects/Social

- `ContestComment` — комментарии к работам, включая ветки ответов через `ParentComment`/`Replies`.
- `ContestNotification` — уведомления по событиям конкурса.
- `ContestFavorite` — избранное для конкурса, работы или автора.
- `ContestActivityItem` — лента событий конкурса.
- `ContestSocialEngine` — helper-движок для создания комментариев, уведомлений, событий и избранного через `IObjectSpace`.

## Связи

Добавлены коллекции:

- `Contest.Notifications`
- `Contest.Favorites`
- `Contest.ActivityItems`
- `Contest.Comments` как вычисляемый список комментариев всех работ
- `ContestEntry.Comments`
- `ContestEntry.Notifications`
- `ContestEntry.Favorites`
- `ContestEntry.ActivityItems`
- `ApplicationUser.ContestComments`
- `ApplicationUser.ContestNotifications`
- `ApplicationUser.ContestFavorites`

## DbContext

Добавлены `DbSet`:

- `ContestComments`
- `ContestNotifications`
- `ContestFavorites`
- `ContestActivityItems`

и связи EF Core.

## Blazor UI

Добавлено:

- `/contest-archive` — архив раскрытых и завершённых конкурсов;
- `/contest-activity` — лента событий;
- `ContestCommentsBlock.razor` — блок комментариев под работой;
- комментарии подключены в `ContestEntryCard.razor`;
- расширены стили `rc-comments`, `rc-activity-*`, `rc-pill`.

## Важный fix из Stage 7

В `Pages/Contest.razor` поле `Contest` переименовано в `CurrentContest`, чтобы не конфликтовало с именем класса страницы `Contest`.

## После распаковки

Если Windows снова ругается на `RCSplashScreen.resx`, выполнить из корня решения:

```powershell
Get-ChildItem -Recurse | Unblock-File
```

После изменения модели EF Core нужна новая миграция.
