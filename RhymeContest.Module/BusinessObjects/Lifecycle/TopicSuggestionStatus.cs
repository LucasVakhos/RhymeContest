using DevExpress.ExpressApp.DC;

namespace RhymeContest.Module.BusinessObjects.Lifecycle;

public enum TopicSuggestionStatus
{
    [XafDisplayName("Предложена")]
    Proposed = 0,

    [XafDisplayName("В шорт-листе")]
    ShortListed = 10,

    [XafDisplayName("Отклонена")]
    Rejected = 20,

    [XafDisplayName("Выбрана")]
    Selected = 30
}
