using DevExpress.ExpressApp.DC;

namespace RhymeContest.Module.BusinessObjects.Lifecycle;

public enum TopicSelectionVoteDecision
{
    [XafDisplayName("За")]
    Approve = 1,

    [XafDisplayName("Против")]
    Reject = -1,

    [XafDisplayName("Воздержался")]
    Abstain = 0
}
