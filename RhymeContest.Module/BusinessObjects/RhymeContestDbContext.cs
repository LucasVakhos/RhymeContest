using DevExpress.ExpressApp.Design;
using DevExpress.ExpressApp.EFCore.DesignTime;
using DevExpress.ExpressApp.EFCore.Updating;
using DevExpress.Persistent.BaseImpl.EF;
using DevExpress.Persistent.BaseImpl.EF.PermissionPolicy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using RhymeContest.Module.BusinessObjects.Social;
using RhymeContest.Module.BusinessObjects.Reputation;
using RhymeContest.Module.BusinessObjects.Publishing;
using RhymeContest.Module.BusinessObjects.Gamification;
using RhymeContest.Module.BusinessObjects.Monetization;
using RhymeContest.Module.BusinessObjects.Lifecycle;

namespace RhymeContest.Module.BusinessObjects
{
    [TypesInfoInitializer(typeof(DbContextTypesInfoInitializer<RhymeContestDbContext>))]
    public class RhymeContestDbContext : DbContext
    {
        public RhymeContestDbContext(DbContextOptions<RhymeContestDbContext> options) : base(options)
        {
        }

        // Нужен для совместимого алиаса RhymeContestEFCoreDbContext и старых XAF-шаблонов.
        protected RhymeContestDbContext(DbContextOptions options) : base(options)
        {
        }
        //public DbSet<ModuleInfo> ModulesInfo { get; set; }
        public DbSet<ModelDifference> ModelDifferences { get; set; }
        public DbSet<ModelDifferenceAspect> ModelDifferenceAspects { get; set; }
        public DbSet<PermissionPolicyRole> Roles { get; set; }
        public DbSet<RhymeContest.Module.BusinessObjects.ApplicationUser> Users { get; set; }
        public DbSet<RhymeContest.Module.BusinessObjects.ApplicationUserLoginInfo> UserLoginsInfo { get; set; }
        public DbSet<RhymeContest.Module.BusinessObjects.Contest> Contests { get; set; }
        public DbSet<RhymeContest.Module.BusinessObjects.ContestEntry> ContestEntries { get; set; }
        public DbSet<ContestTopic> ContestTopics { get; set; }
        public DbSet<ContestTopicSuggestion> ContestTopicSuggestions { get; set; }
        public DbSet<ContestTopicSelectionVote> ContestTopicSelectionVotes { get; set; }
        public DbSet<RhymeContest.Module.BusinessObjects.ContestRating> ContestRatings { get; set; }
        public DbSet<RhymeContest.Module.BusinessObjects.Audit.VoteAuditTrail> VoteAuditTrails { get; set; }
        public DbSet<RhymeContest.Module.BusinessObjects.Reveal.ContestRevealSnapshot> ContestRevealSnapshots { get; set; }
        public DbSet<RhymeContest.Module.BusinessObjects.Reveal.ContestRevealEntrySnapshot> ContestRevealEntrySnapshots { get; set; }
        public DbSet<RhymeContest.Module.BusinessObjects.Reveal.ContestRevealRatingSnapshot> ContestRevealRatingSnapshots { get; set; }
        public DbSet<RhymeContest.Module.BusinessObjects.Security.ApplicationRole> ApplicationRoles { get; set; }
        public DbSet<RhymeContest.Module.BusinessObjects.Security.ApplicationPermission> ApplicationPermissions { get; set; }
        public DbSet<RhymeContest.Module.BusinessObjects.Security.ContestMembership> ContestMemberships { get; set; }
        public DbSet<ContestComment> ContestComments { get; set; }
        public DbSet<ContestNotification> ContestNotifications { get; set; }
        public DbSet<ContestFavorite> ContestFavorites { get; set; }
        public DbSet<ContestActivityItem> ContestActivityItems { get; set; }
        public DbSet<PoetMedal> PoetMedals { get; set; }
        public DbSet<Poem> Poems { get; set; }
        public DbSet<PoemComment> PoemComments { get; set; }
        public DbSet<PoemLike> PoemLikes { get; set; }
        public DbSet<PoemCommentLike> PoemCommentLikes { get; set; }
        public DbSet<AuthorFollow> AuthorFollows { get; set; }
        public DbSet<PoemCollection> PoemCollections { get; set; }
        public DbSet<PoemCollectionItem> PoemCollectionItems { get; set; }
        public DbSet<PoemTag> PoemTags { get; set; }
        public DbSet<PoemTagLink> PoemTagLinks { get; set; }
        public DbSet<PoetryActivityItem> PoetryActivityItems { get; set; }
        public DbSet<PoetBadge> PoetBadges { get; set; }
        public DbSet<PoetBadgeAward> PoetBadgeAwards { get; set; }
        public DbSet<DailyTask> DailyTasks { get; set; }
        public DbSet<DailyTaskProgress> DailyTaskProgresses { get; set; }
        public DbSet<FeaturedPoem> FeaturedPoems { get; set; }
        public DbSet<PoetDonation> PoetDonations { get; set; }
        public DbSet<Anthology> Anthologies { get; set; }
        public DbSet<AnthologyEntry> AnthologyEntries { get; set; }
        public DbSet<PoetBook> PoetBooks { get; set; }
        public DbSet<PoetBookChapter> PoetBookChapters { get; set; }
        public DbSet<PoetPatronSubscription> PoetPatronSubscriptions { get; set; }
        public DbSet<PdfExportRequest> PdfExportRequests { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Keep the default Snapshot change tracking strategy.
            // Change-tracking proxies are intentionally disabled in Startup.cs because
            // DevExpress/XAF security entities include non-virtual scalar properties.
            base.OnModelCreating(modelBuilder);

            modelBuilder.UseDeferredDeletion(this);
            modelBuilder.UseOptimisticLock();
            modelBuilder.SetOneToManyAssociationDeleteBehavior(DeleteBehavior.SetNull, DeleteBehavior.NoAction);

            modelBuilder.UsePropertyAccessMode(PropertyAccessMode.PreferFieldDuringConstruction);
            modelBuilder.Entity<RhymeContest.Module.BusinessObjects.ApplicationUserLoginInfo>(b =>
            {
                b.HasIndex(nameof(DevExpress.ExpressApp.Security.ISecurityUserLoginInfo.LoginProviderName), nameof(DevExpress.ExpressApp.Security.ISecurityUserLoginInfo.ProviderUserKey)).IsUnique();
            });
            modelBuilder.Entity<RhymeContest.Module.BusinessObjects.ContestRating>(b =>
            {
                b.HasIndex(x => new { x.ContestEntryId, x.VoterId })
                    .IsUnique()
                    .HasFilter("[VoterId] IS NOT NULL");
                b.HasIndex(x => new { x.ContestEntryId, x.VoteFingerprint })
                    .IsUnique()
                    .HasFilter("[VoteFingerprint] IS NOT NULL AND [VoteFingerprint] <> ''");
                b.HasOne(cr => cr.ContestEntry)
                    .WithMany(ce => ce.Ratings)
                    .HasForeignKey(cr => cr.ContestEntryId);
                b.HasOne(cr => cr.Voter)
                    .WithMany(u => u.Ratings)
                    .HasForeignKey(cr => cr.VoterId);
            });

            modelBuilder.Entity<ContestTopic>(b =>
            {
                b.HasOne(x => x.Contest)
                    .WithMany(x => x.Topics);
                b.HasOne(x => x.SourceSuggestion);
                b.HasOne(x => x.ProposedBy);
            });

            modelBuilder.Entity<ContestTopicSuggestion>(b =>
            {
                b.HasOne(x => x.Contest)
                    .WithMany(x => x.TopicSuggestions);
                b.HasOne(x => x.SuggestedBy);
            });

            modelBuilder.Entity<ContestTopicSelectionVote>(b =>
            {
                b.HasOne(x => x.Suggestion)
                    .WithMany(x => x.Votes);
                b.HasOne(x => x.Voter);
            });

            modelBuilder.Entity<ContestEntry>(b =>
            {
                b.HasOne(x => x.Topic)
                    .WithMany(x => x.Entries);
            });

            modelBuilder.Entity<RhymeContest.Module.BusinessObjects.Security.ContestMembership>(b =>
            {
                b.HasOne(x => x.Contest)
                    .WithMany(x => x.Memberships);
                b.HasOne(x => x.User)
                    .WithMany(x => x.ContestMemberships);
            });

            modelBuilder.Entity<RhymeContest.Module.BusinessObjects.Security.ApplicationPermission>(b =>
            {
                b.HasOne(x => x.Role)
                    .WithMany(x => x.Permissions);
            });

            modelBuilder.Entity<ContestComment>(b =>
            {
                b.HasOne(x => x.Entry)
                    .WithMany(x => x.Comments);
                b.HasOne(x => x.Author)
                    .WithMany(x => x.ContestComments);
                b.HasOne(x => x.ParentComment)
                    .WithMany(x => x.Replies);
            });

            modelBuilder.Entity<ContestNotification>(b =>
            {
                b.HasOne(x => x.Contest)
                    .WithMany(x => x.Notifications);
                b.HasOne(x => x.Entry)
                    .WithMany(x => x.Notifications);
                b.HasOne(x => x.Recipient)
                    .WithMany(x => x.ContestNotifications);
            });

            modelBuilder.Entity<ContestFavorite>(b =>
            {
                b.HasOne(x => x.Contest)
                    .WithMany(x => x.Favorites);
                b.HasOne(x => x.Entry)
                    .WithMany(x => x.Favorites);
                b.HasOne(x => x.User)
                    .WithMany(x => x.ContestFavorites);
            });

            modelBuilder.Entity<ContestActivityItem>(b =>
            {
                b.HasOne(x => x.Contest)
                    .WithMany(x => x.ActivityItems);
                b.HasOne(x => x.Entry)
                    .WithMany(x => x.ActivityItems);
            });

            modelBuilder.Entity<PoetMedal>(b =>
            {
                b.HasOne(x => x.User)
                    .WithMany(x => x.PoetMedals);
                b.HasOne(x => x.Contest);
            });

            modelBuilder.Entity<Poem>(b =>
            {
                b.HasOne(x => x.Author)
                    .WithMany(x => x.Poems);
                b.HasIndex(x => x.PublishedOn);
            });

            modelBuilder.Entity<PoemComment>(b =>
            {
                b.HasOne(x => x.Poem)
                    .WithMany(x => x.Comments);
                b.HasOne(x => x.Author)
                    .WithMany(x => x.PoemComments);
                b.HasOne(x => x.ParentComment)
                    .WithMany(x => x.Replies);
            });

            modelBuilder.Entity<PoemLike>(b =>
            {
                b.HasOne(x => x.Poem)
                    .WithMany(x => x.Likes);
                b.HasOne(x => x.User)
                    .WithMany(x => x.PoemLikes);
            });

            modelBuilder.Entity<PoemCommentLike>(b =>
            {
                b.HasOne(x => x.Comment)
                    .WithMany(x => x.Likes);
                b.HasOne(x => x.User);
            });

            modelBuilder.Entity<AuthorFollow>(b =>
            {
                b.HasOne(x => x.Follower)
                    .WithMany(x => x.FollowingAuthors)
                    .OnDelete(DeleteBehavior.NoAction);

                b.HasOne(x => x.Following)
                    .WithMany(x => x.Followers)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<PoemCollection>(b =>
            {
                b.HasOne(x => x.Owner)
                    .WithMany(x => x.PoemCollections);
            });

            modelBuilder.Entity<PoemCollectionItem>(b =>
            {
                b.HasOne(x => x.Collection)
                    .WithMany(x => x.Items);
                b.HasOne(x => x.Poem)
                    .WithMany(x => x.CollectionItems);
            });

            modelBuilder.Entity<PoemTagLink>(b =>
            {
                b.HasOne(x => x.Poem)
                    .WithMany(x => x.Tags);
                b.HasOne(x => x.Tag)
                    .WithMany(x => x.Poems);
            });

            modelBuilder.Entity<PoetryActivityItem>(b =>
            {
                b.HasOne(x => x.Actor);
                b.HasOne(x => x.Poem);
            });




            modelBuilder.Entity<PoetBadgeAward>(b =>
            {
                b.HasOne(x => x.User)
                    .WithMany(x => x.PoetBadgeAwards);
                b.HasOne(x => x.Badge);
                b.HasIndex(x => new { x.Kind, x.AwardedOn });
            });

            modelBuilder.Entity<DailyTaskProgress>(b =>
            {
                b.HasOne(x => x.User)
                    .WithMany(x => x.DailyTaskProgresses);
                b.HasOne(x => x.Task);
                b.HasIndex(x => x.Date);
            });

            modelBuilder.Entity<FeaturedPoem>(b =>
            {
                b.HasOne(x => x.Poem);
                b.HasIndex(x => new { x.Kind, x.StartsOn });
            });


            modelBuilder.Entity<PoetDonation>(b =>
            {
                b.HasOne(x => x.FromUser)
                    .WithMany(x => x.DonationsSent)
                    .OnDelete(DeleteBehavior.NoAction);
                b.HasOne(x => x.ToAuthor)
                    .WithMany(x => x.DonationsReceived)
                    .OnDelete(DeleteBehavior.NoAction);
                b.HasIndex(x => x.CreatedOn);
            });

            modelBuilder.Entity<AnthologyEntry>(b =>
            {
                b.HasOne(x => x.Anthology)
                    .WithMany(x => x.Entries);
                b.HasOne(x => x.Poem);
                b.HasIndex(x => x.SortOrder);
            });

            modelBuilder.Entity<PoetBook>(b =>
            {
                b.HasOne(x => x.Author)
                    .WithMany(x => x.PoetBooks);
            });

            modelBuilder.Entity<PoetBookChapter>(b =>
            {
                b.HasOne(x => x.Book)
                    .WithMany(x => x.Chapters);
                b.HasOne(x => x.Poem);
                b.HasIndex(x => x.SortOrder);
            });

            modelBuilder.Entity<PoetPatronSubscription>(b =>
            {
                b.HasOne(x => x.Patron)
                    .WithMany(x => x.PatronSubscriptions)
                    .OnDelete(DeleteBehavior.NoAction);
                b.HasOne(x => x.Author)
                    .WithMany(x => x.AuthorPatronSubscriptions)
                    .OnDelete(DeleteBehavior.NoAction);
                b.HasIndex(x => x.IsActive);
            });

            modelBuilder.Entity<PdfExportRequest>(b =>
            {
                b.HasOne(x => x.RequestedBy);
                b.HasIndex(x => x.CreatedOn);
            });

            modelBuilder.Entity<RhymeContest.Module.BusinessObjects.Reveal.ContestRevealSnapshot>(b =>
            {
                b.HasOne(x => x.Contest)
                    .WithMany(x => x.RevealSnapshots)
                    .HasForeignKey(x => x.ContestId);
                b.HasIndex(x => x.ContestId).IsUnique();
            });

            modelBuilder.Entity<RhymeContest.Module.BusinessObjects.Reveal.ContestRevealEntrySnapshot>(b =>
            {
                b.HasOne(x => x.Snapshot)
                    .WithMany(x => x.Entries)
                    .HasForeignKey(x => x.SnapshotId);
            });

            modelBuilder.Entity<RhymeContest.Module.BusinessObjects.Reveal.ContestRevealRatingSnapshot>(b =>
            {
                b.HasOne(x => x.EntrySnapshot)
                    .WithMany(x => x.Ratings)
                    .HasForeignKey(x => x.EntrySnapshotId);
            });

            modelBuilder.Entity<ModelDifference>()
                .HasMany(t => t.Aspects)
                .WithOne(t => t.Owner)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ApplicationUser>()
                .HasIndex(x => x.OldFirebirdPoetId)
                .IsUnique()
                .HasFilter("[OldFirebirdPoetId] IS NOT NULL");

            modelBuilder.Entity<Contest>()
                .HasIndex(x => x.OldFirebirdContestId)
                .IsUnique()
                .HasFilter("[OldFirebirdContestId] IS NOT NULL");

            modelBuilder.Entity<ContestEntry>()
                .HasIndex(x => x.OldFirebirdEntryId)
                .IsUnique()
                .HasFilter("[OldFirebirdEntryId] IS NOT NULL");

            modelBuilder.Entity<ContestRating>()
                .HasIndex(x => x.OldFirebirdVoteId)
                .IsUnique()
                .HasFilter("[OldFirebirdVoteId] IS NOT NULL");
        }
    }

    // Совместимый алиас для старого кода/шаблонов XAF, где контекст назывался RhymeContestEFCoreDbContext.
    // Конструктор принимает DbContextOptions старого типа и передает их в общий базовый конструктор.
    public class RhymeContestEFCoreDbContext : RhymeContestDbContext
    {
        public RhymeContestEFCoreDbContext(DbContextOptions<RhymeContestEFCoreDbContext> options) : base(options)
        {
        }
    }

}
