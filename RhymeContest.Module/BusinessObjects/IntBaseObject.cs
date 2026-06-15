using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.DataLocking;
using DevExpress.ExpressApp.DC;
using DevExpress.ExpressApp.EFCore;
using DevExpress.Persistent.Base;

namespace RhymeContest.Module.BusinessObjects;

/// <summary>
/// Base persistent class with integer primary key.
/// It mirrors the useful parts of DevExpress.Persistent.BaseImpl.EF.BaseObject,
/// but keeps ID as int instead of Guid.
/// </summary>
public abstract class IntBaseObject :
    IXafEntityObject,
    IObjectSpaceLink,
    IDeferredDeletion,
    IEFCoreBaseObject,
    IOptimisticLock
{
    protected IObjectSpace? ObjectSpace;

    [Key]
    [VisibleInListView(false)]
    [VisibleInDetailView(false)]
    [VisibleInLookupListView(false)]
    public virtual int ID { get; set; }

    IObjectSpace IObjectSpaceLink.ObjectSpace
    {
        get => ObjectSpace!;
        set => ObjectSpace = value;
    }

    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public virtual int GCRecord { get; set; }

    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [ConcurrencyCheck]
    [UseInAuditTrail(false)]
    public virtual int OptimisticLockField { get; set; }

    protected IntBaseObject()
    {
        if (this is INotifyPropertyChanged notifyPropertyChanged)
            notifyPropertyChanged.PropertyChanged += OnPropertyChanged;
    }

    public virtual void OnCreated() { }

    public virtual void OnSaving() { }

    public virtual void OnLoaded() { }

    protected virtual void OnPropertyChanged(object? sender, PropertyChangedEventArgs e) { }

    protected void SetPropertyValueWithSecurityBypass<T>(string propertyName, T value)
    {
        SecuredPropertySetter.SetPropertyValueWithSecurityBypass(this, propertyName, value);
    }

    protected T EvaluateAlias<T>([CallerMemberName] string? propertyName = null)
    {
        return new CalculatedPropertyEvaluator().Evaluate<T>(this, propertyName);
    }

    protected object EvaluateAlias([CallerMemberName] string? propertyName = null)
    {
        return new CalculatedPropertyEvaluator().Evaluate(this, propertyName);
    }

    public override string ToString()
    {
        if (ObjectSpace == null || !ObjectSpace.IsDisposed)
        {
            ITypesInfo typesInfo = ObjectSpace?.TypesInfo ?? XafTypesInfo.Instance;
            IMemberInfo? defaultMember = typesInfo.FindTypeInfo(GetType()).DeclaredDefaultMember;

            if (defaultMember != null)
            {
                try
                {
                    object? value = defaultMember.GetValue(this);
                    if (value != null)
                        return value.ToString()!;
                }
                catch
                {
                }
            }
        }

        return base.ToString()!;
    }
}
