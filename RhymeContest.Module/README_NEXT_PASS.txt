RhymeContest Security — следующий заход

Что внутри:
1. IntBaseObject.cs — базовый класс с int ID.
2. BusinessObjects/Security/* — предметные роли/права сайта.
3. ApplicationUser.cs — добавлено SiteRoles, автоприсвоение Reader/Poet.
4. RhymeContestDbContext.cs — DbSet и EF mapping для новых security-классов.
5. Updater.cs — seed цепочки Guest -> Reader -> Poet -> Moderator -> Administrator и базовых прав.
6. Module.cs — экспорт новых типов в XAF.

Важно:
- Стандартный DevExpress PermissionPolicyUser/PermissionPolicyRole пока не удалён.
- Это гибридный этап: штатный XAF login продолжает жить, а наша предметная безопасность уже сидится и проверяется через RhymeContestSecurityProvider.
- После копирования файлов нужно создать миграцию EF Core/обновить БД обычным способом проекта.
