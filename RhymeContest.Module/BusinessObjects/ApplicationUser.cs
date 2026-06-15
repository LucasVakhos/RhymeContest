using DevExpress.ExpressApp;
using DevExpress.ExpressApp.ConditionalAppearance;
using DevExpress.ExpressApp.DC;
using DevExpress.ExpressApp.Model;
using DevExpress.ExpressApp.Security;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.EF.PermissionPolicy;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using RhymeContest.Module.BusinessObjects.Social;
using RhymeContest.Module.BusinessObjects.Reputation;
using RhymeContest.Module.BusinessObjects.Publishing;
using RhymeContest.Module.BusinessObjects.Gamification;
using RhymeContest.Module.BusinessObjects.Monetization;

namespace RhymeContest.Module.BusinessObjects;

[NavigationItem("Администрирование")]
public class ApplicationUser : PermissionPolicyUser, ISecurityUserWithLoginInfo, ISecurityUserLockout
{
    [Browsable(true), DisplayName("Имя для отображения")]
    public virtual string DisplayName { get; set; } = "DisplayName";

    [Browsable(false)]
    public virtual int AccessFailedCount { get; set; }

    [Browsable(false)]
    public virtual DateTime LockoutEnd { get; set; }

    [Browsable(false)]
    [NonCloneable]
    [DevExpress.ExpressApp.DC.Aggregated]
    public virtual IList<ApplicationUserLoginInfo> UserLogins { get; set; } = new ObservableCollection<ApplicationUserLoginInfo>();

    [Browsable(false)]
    [InverseProperty(nameof(ContestRating.Voter))]
    public virtual IList<ContestRating> Ratings { get; set; } = new ObservableCollection<ContestRating>();

    [Browsable(false)]
    [InverseProperty(nameof(ContestEntry.Author))]
    public virtual IList<ContestEntry> ContestEntries { get; set; } = new ObservableCollection<ContestEntry>();

    [Browsable(false)]
    [InverseProperty(nameof(Security.ContestMembership.User))]
    public virtual IList<Security.ContestMembership> ContestMemberships { get; set; } = new ObservableCollection<Security.ContestMembership>();

    [Browsable(false)]
    [XafDisplayName("Роли сайта RhymeContest")]
    public virtual IList<Security.ApplicationRole> SiteRoles { get; set; } = new ObservableCollection<Security.ApplicationRole>();

    [Browsable(false)]
    [InverseProperty(nameof(ContestComment.Author))]
    public virtual IList<ContestComment> ContestComments { get; set; } = new ObservableCollection<ContestComment>();

    [Browsable(false)]
    [InverseProperty(nameof(ContestNotification.Recipient))]
    public virtual IList<ContestNotification> ContestNotifications { get; set; } = new ObservableCollection<ContestNotification>();

    [Browsable(false)]
    [InverseProperty(nameof(ContestFavorite.User))]
    public virtual IList<ContestFavorite> ContestFavorites { get; set; } = new ObservableCollection<ContestFavorite>();


    [Browsable(false)]
    [InverseProperty(nameof(PoetMedal.User))]
    public virtual IList<PoetMedal> PoetMedals { get; set; } = new ObservableCollection<PoetMedal>();

    [Browsable(false)]
    [InverseProperty(nameof(Poem.Author))]
    public virtual IList<Poem> Poems { get; set; } = new ObservableCollection<Poem>();

    [Browsable(false)]
    [InverseProperty(nameof(PoemLike.User))]
    public virtual IList<PoemLike> PoemLikes { get; set; } = new ObservableCollection<PoemLike>();

    [Browsable(false)]
    [InverseProperty(nameof(PoemComment.Author))]
    public virtual IList<PoemComment> PoemComments { get; set; } = new ObservableCollection<PoemComment>();

    [Browsable(false)]
    [InverseProperty(nameof(AuthorFollow.Follower))]
    public virtual IList<AuthorFollow> FollowingAuthors { get; set; } = new ObservableCollection<AuthorFollow>();

    [Browsable(false)]
    [InverseProperty(nameof(AuthorFollow.Following))]
    public virtual IList<AuthorFollow> Followers { get; set; } = new ObservableCollection<AuthorFollow>();

    [Browsable(false)]
    [InverseProperty(nameof(PoemCollection.Owner))]
    public virtual IList<PoemCollection> PoemCollections { get; set; } = new ObservableCollection<PoemCollection>();



    [Browsable(false)]
    [InverseProperty(nameof(PoetBadgeAward.User))]
    public virtual IList<PoetBadgeAward> PoetBadgeAwards { get; set; } = new ObservableCollection<PoetBadgeAward>();

    [Browsable(false)]
    [InverseProperty(nameof(DailyTaskProgress.User))]
    public virtual IList<DailyTaskProgress> DailyTaskProgresses { get; set; } = new ObservableCollection<DailyTaskProgress>();


    [Browsable(false)]
    [InverseProperty(nameof(PoetDonation.FromUser))]
    public virtual IList<PoetDonation> DonationsSent { get; set; } = new ObservableCollection<PoetDonation>();

    [Browsable(false)]
    [InverseProperty(nameof(PoetDonation.ToAuthor))]
    public virtual IList<PoetDonation> DonationsReceived { get; set; } = new ObservableCollection<PoetDonation>();

    [Browsable(false)]
    [InverseProperty(nameof(PoetBook.Author))]
    public virtual IList<PoetBook> PoetBooks { get; set; } = new ObservableCollection<PoetBook>();

    [Browsable(false)]
    [InverseProperty(nameof(PoetPatronSubscription.Patron))]
    public virtual IList<PoetPatronSubscription> PatronSubscriptions { get; set; } = new ObservableCollection<PoetPatronSubscription>();

    [Browsable(false)]
    [InverseProperty(nameof(PoetPatronSubscription.Author))]
    public virtual IList<PoetPatronSubscription> AuthorPatronSubscriptions { get; set; } = new ObservableCollection<PoetPatronSubscription>();

    [XafDisplayName("Тариф")]
    public virtual PoetSubscriptionType SubscriptionType { get; set; } = PoetSubscriptionType.Free;

    [XafDisplayName("Подписка до")]
    public virtual DateTime? SubscriptionUntil { get; set; }

    [NotMapped]
    [XafDisplayName("Активный Premium")]
    public virtual bool HasActiveSubscription => SubscriptionType != PoetSubscriptionType.Free && (SubscriptionUntil == null || SubscriptionUntil >= DateTime.UtcNow);

    [NotMapped]
    [XafDisplayName("Лимит публикаций в день")]
    public virtual int DailyPublicationLimit => SubscriptionType switch
    {
        PoetSubscriptionType.Patron => 50,
        PoetSubscriptionType.Master => 30,
        PoetSubscriptionType.Premium => 10,
        _ => 3
    };

    [NotMapped]
    [XafDisplayName("Донатов получено")]
    public virtual decimal DonationsReceivedTotal => DonationsReceived?.Where(x => !x.IsHidden).Sum(x => x.Amount) ?? 0m;

    [XafDisplayName("XP")]
    public virtual int Xp { get; set; }

    [XafDisplayName("Уровень")]
    public virtual PoetLevel Level { get; set; } = PoetLevel.Novice;

    [XafDisplayName("XP до следующего уровня")]
    public virtual int NextLevelXp { get; set; } = 250;

    [XafDisplayName("Текущая серия дней")]
    public virtual int CurrentStreak { get; set; }

    [XafDisplayName("Лучшая серия дней")]
    public virtual int BestStreak { get; set; }

    [XafDisplayName("Последняя активность")]
    public virtual DateTime? LastActiveOn { get; set; }

    [NotMapped]
    [XafDisplayName("Публичное имя")]
    public virtual string PublicPoetName => !string.IsNullOrWhiteSpace(DisplayName)
        ? DisplayName
        : (!string.IsNullOrWhiteSpace(Nickname) ? Nickname! : UserName);

    [NotMapped]
    [XafDisplayName("Работ на конкурсах")]
    public virtual int ContestEntriesCount => ContestEntries?.Count ?? 0;

    [NotMapped]
    [XafDisplayName("Побед")]
    public virtual int ContestWinsCount => ContestEntries?.Count(entry => entry.IsWinner || entry.Rank == 1) ?? 0;

    [NotMapped]
    [XafDisplayName("Призовых мест")]
    public virtual int PrizePlacesCount => ContestEntries?.Count(entry => entry.Rank > 0 && entry.Rank <= 3) ?? 0;

    [NotMapped]
    [XafDisplayName("Комментариев")]
    public virtual int CommentsCount => (ContestComments?.Count(comment => !comment.IsHidden) ?? 0) + (PoemComments?.Count(comment => !comment.IsHidden) ?? 0);

    [NotMapped]
    [XafDisplayName("Опубликованных стихов")]
    public virtual int PublishedPoemsCount => Poems?.Count(poem => poem.Status == PoemPublicationStatus.Published) ?? 0;

    [NotMapped]
    [XafDisplayName("Подписчиков")]
    public virtual int FollowersCount => Followers?.Count ?? 0;

    [NotMapped]
    [XafDisplayName("Оценок поставлено")]
    public virtual int RatingsGivenCount => Ratings?.Count ?? 0;

    [NotMapped]
    [XafDisplayName("Репутация")]
    public virtual int ReputationScore => ContestWinsCount * 100
        + PrizePlacesCount * 40
        + ContestEntriesCount * 10
        + PublishedPoemsCount * 8
        + FollowersCount * 3
        + CommentsCount * 2
        + RatingsGivenCount;

    [XafDisplayName("Firebird P_ID")]
    public virtual int? OldFirebirdPoetId { get; set; }

    [XafDisplayName("Site ID")]
    public virtual string? OldSiteId { get; set; }

    [XafDisplayName("Name ID")]
    public virtual string? OldNameId { get; set; }

    [XafDisplayName("Псевдоним")]
    public virtual string? Nickname { get; set; }

    [XafDisplayName("URL автора")]
    public virtual string? PoetUrl { get; set; }

    [XafDisplayName("Поэт")]
    public virtual bool IsPoet { get; set; }

    public override void OnSaving()
    {
        base.OnSaving();
        AssignDefaultReaderRole();
    }

    private void AssignDefaultReaderRole()
    {
        if (Roles != null && Roles.Count > 0)
            return;

        var objectSpace = ((IObjectSpaceLink)this).ObjectSpace;
        if (objectSpace == null)
            return;

        var readerRole = objectSpace.FirstOrDefault<PermissionPolicyRole>(role => role.Name == "Reader");

        if (readerRole != null)
            Roles.Add(readerRole);
    }

    IEnumerable<ISecurityUserLoginInfo> IOAuthSecurityUser.UserLogins => UserLogins.OfType<ISecurityUserLoginInfo>();

    ISecurityUserLoginInfo ISecurityUserWithLoginInfo.CreateUserLoginInfo(string loginProviderName, string providerUserKey)
    {
        ApplicationUserLoginInfo result = ((IObjectSpaceLink)this).ObjectSpace.CreateObject<ApplicationUserLoginInfo>();
        result.LoginProviderName = loginProviderName;
        result.ProviderUserKey = providerUserKey;
        result.User = this;
        return result;
    }
}