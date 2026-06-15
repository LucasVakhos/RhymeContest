using DevExpress.ExpressApp.DC;

namespace RhymeContest.Module.BusinessObjects.Lifecycle;

public enum ContestTopicKind
{
    [XafDisplayName("Строка")]
    Line = 0,

    [XafDisplayName("Строка-тема")]
    LineTopic = 1,

    [XafDisplayName("Тема")]
    Theme = 2,

    [XafDisplayName("Вольная тема")]
    FreeTheme = 3
}
