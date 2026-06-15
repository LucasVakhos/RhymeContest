using DevExpress.ExpressApp.DC;

namespace RhymeContest.Module.BusinessObjects.Submission;

public enum ContestSubmissionStatus
{
    [XafDisplayName("Черновик")]
    Draft = 0,

    [XafDisplayName("Получено ведущим")]
    Received = 1,

    [XafDisplayName("Принято")]
    Accepted = 2,

    [XafDisplayName("Отклонено")]
    Rejected = 3,

    [XafDisplayName("Требует уточнения")]
    NeedsClarification = 4
}
