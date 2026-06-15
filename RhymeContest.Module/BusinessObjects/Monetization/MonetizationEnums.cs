using DevExpress.ExpressApp.DC;

namespace RhymeContest.Module.BusinessObjects.Monetization;

public enum PoetSubscriptionType
{
    [XafDisplayName("Free")]
    Free = 0,
    [XafDisplayName("Premium")]
    Premium = 1,
    [XafDisplayName("Master")]
    Master = 2,
    [XafDisplayName("Patron")]
    Patron = 3
}

public enum AnthologyKind
{
    [XafDisplayName("Лучшие за месяц")]
    BestOfMonth = 0,
    [XafDisplayName("Победители сезона")]
    SeasonWinners = 1,
    [XafDisplayName("Золотой фонд")]
    GoldenFund = 2,
    [XafDisplayName("Выбор редакции")]
    EditorsChoice = 3,
    [XafDisplayName("Пользовательский сборник")]
    Custom = 4
}

public enum PoetBookStatus
{
    [XafDisplayName("Черновик")]
    Draft = 0,
    [XafDisplayName("Готовится")]
    Preparing = 1,
    [XafDisplayName("Опубликована")]
    Published = 2,
    [XafDisplayName("Скрыта")]
    Hidden = 3
}

public enum ContestVisibility
{
    [XafDisplayName("Публичный")]
    Public = 0,
    [XafDisplayName("Приватный")]
    Private = 1,
    [XafDisplayName("Только по приглашению")]
    InviteOnly = 2
}

public enum ExportTargetKind
{
    [XafDisplayName("Стих")]
    Poem = 0,
    [XafDisplayName("Конкурс")]
    Contest = 1,
    [XafDisplayName("Автор")]
    Author = 2,
    [XafDisplayName("Сборник")]
    Anthology = 3,
    [XafDisplayName("Книга")]
    Book = 4
}
