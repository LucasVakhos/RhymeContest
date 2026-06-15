using DevExpress.ExpressApp.DC;

namespace RhymeContest.Module.BusinessObjects.Gamification;

public enum PoetLevel
{
    [XafDisplayName("Новичок")] Novice = 0,
    [XafDisplayName("Автор")] Author = 1,
    [XafDisplayName("Поэт")] Poet = 2,
    [XafDisplayName("Мастер")] Master = 3,
    [XafDisplayName("Легенда")] Legend = 4,
    [XafDisplayName("Бессмертный")] Immortal = 5
}

public enum BadgeKind
{
    [XafDisplayName("Первая публикация")] FirstPublication = 0,
    [XafDisplayName("Первый лайк")] FirstLike = 1,
    [XafDisplayName("Первая победа")] FirstWin = 2,
    [XafDisplayName("10 побед")] TenWins = 3,
    [XafDisplayName("100 стихов")] HundredPoems = 4,
    [XafDisplayName("Активный критик")] ActiveCritic = 5,
    [XafDisplayName("Живой классик")] LivingClassic = 6
}

public enum DailyTaskKind
{
    [XafDisplayName("Написать стих")] PublishPoem = 0,
    [XafDisplayName("Оставить комментарий")] Comment = 1,
    [XafDisplayName("Проголосовать")] Vote = 2,
    [XafDisplayName("Поставить лайк")] Like = 3,
    [XafDisplayName("Прочитать стихи")] ReadPoems = 4
}

public enum FeaturedPoemKind
{
    [XafDisplayName("Стих дня")] Day = 0,
    [XafDisplayName("Стих недели")] Week = 1,
    [XafDisplayName("Стих месяца")] Month = 2
}
