# Stage 12 — Monetization + Publishing + Anthologies

Добавлено:

- Premium-тарифы автора: Free, Premium, Master, Patron.
- Лимиты дневных публикаций на уровне ApplicationUser.
- Донаты авторам: PoetDonation.
- Патронские подписки: PoetPatronSubscription.
- Сборники: Anthology, AnthologyEntry.
- Издательский режим: PoetBook, PoetBookChapter.
- Заявки на PDF экспорт: PdfExportRequest.
- Видимость конкурса: Public, Private, InviteOnly.
- Страницы Blazor:
  - /premium
  - /donations
  - /anthologies
  - /anthology/{id}
  - /books

После распаковки:

```powershell
powershell -ExecutionPolicy Bypass -File .\UNBLOCK_AND_CLEAN_AFTER_EXTRACT.ps1
```

Потом:

```bash
dotnet clean
dotnet build
```

Для БД нужна миграция EF Core или обновление схемы через XAF.
