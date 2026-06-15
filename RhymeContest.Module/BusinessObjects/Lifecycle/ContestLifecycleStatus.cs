using DevExpress.ExpressApp.DC;

namespace RhymeContest.Module.BusinessObjects.Lifecycle;

public enum ContestLifecycleStatus
{
    [XafDisplayName("Черновик")]
    Draft = 0,

    [XafDisplayName("Сбор тем")]
    TopicCollection = 10,

    [XafDisplayName("Голосование за темы")]
    TopicShortListVoting = 20,

    [XafDisplayName("Приём работ")]
    Submission = 30,

    [XafDisplayName("Голосование за работы")]
    Voting = 40,

    [XafDisplayName("Reveal / итоги")]
    Reveal = 50,

    [XafDisplayName("Архив")]
    Archived = 60
}
