using DevExpress.ExpressApp.DC;

namespace RhymeContest.Module.BusinessObjects.Security;

public enum PermissionScope
{
    [XafDisplayName("Любой объект")]
    Any = 0,

    [XafDisplayName("Только свой объект")]
    Own = 1,

    [XafDisplayName("В рамках конкурса")]
    Contest = 2
}
