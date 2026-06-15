using Microsoft.EntityFrameworkCore;
using RhymeContest.Module.BusinessObjects.Publishing;

namespace RhymeContest.Module.BusinessObjects.Gamification;

public static class PoetGamificationEngine
{
    public static PoetLevel CalculateLevel(int xp)
    {
        if (xp >= 10000) return PoetLevel.Immortal;
        if (xp >= 5000) return PoetLevel.Legend;
        if (xp >= 2500) return PoetLevel.Master;
        if (xp >= 1000) return PoetLevel.Poet;
        if (xp >= 250) return PoetLevel.Author;
        return PoetLevel.Novice;
    }

    public static int NextLevelXp(PoetLevel level) => level switch
    {
        PoetLevel.Novice => 250,
        PoetLevel.Author => 1000,
        PoetLevel.Poet => 2500,
        PoetLevel.Master => 5000,
        PoetLevel.Legend => 10000,
        _ => 10000
    };

    public static void AddXp(ApplicationUser user, int xp)
    {
        if (xp <= 0) return;
        user.Xp += xp;
        user.Level = CalculateLevel(user.Xp);
        user.NextLevelXp = NextLevelXp(user.Level);
        TouchActivity(user);
    }

    public static void TouchActivity(ApplicationUser user, DateTime? utcNow = null)
    {
        var today = (utcNow ?? DateTime.UtcNow).Date;
        if (user.LastActiveOn == today) return;

        if (user.LastActiveOn == today.AddDays(-1))
            user.CurrentStreak++;
        else
            user.CurrentStreak = 1;

        if (user.CurrentStreak > user.BestStreak)
            user.BestStreak = user.CurrentStreak;

        user.LastActiveOn = today;
    }

    public static async Task AwardBadgeIfMissingAsync(RhymeContestDbContext db, ApplicationUser user, BadgeKind kind, string reason = "")
    {
        var exists = await db.PoetBadgeAwards.AnyAsync(x => x.User == user && x.Kind == kind);
        if (exists) return;

        var badge = await db.PoetBadges.FirstOrDefaultAsync(x => x.Kind == kind);
        db.PoetBadgeAwards.Add(new PoetBadgeAward
        {
            User = user,
            Badge = badge,
            Kind = kind,
            Reason = reason,
            AwardedOn = DateTime.UtcNow
        });

        AddXp(user, badge?.XpReward ?? 25);
    }

    public static async Task RecalculateAuthorAsync(RhymeContestDbContext db, ApplicationUser user)
    {
        var publishedPoems = await db.Poems.CountAsync(p => p.Author == user && p.Status == PoemPublicationStatus.Published);
        var likes = await db.PoemLikes.CountAsync(l => l.Poem != null && l.Poem.Author == user);
        var wins = await db.ContestEntries.CountAsync(e => e.Author == user && (e.IsWinner || e.Rank == 1));
        var comments = await db.PoemComments.CountAsync(c => c.Author == user && !c.IsHidden)
            + await db.ContestComments.CountAsync(c => c.Author == user && !c.IsHidden);

        user.Xp = publishedPoems * 20 + likes * 3 + wins * 150 + comments * 5 + user.RatingsGivenCount;
        user.Level = CalculateLevel(user.Xp);
        user.NextLevelXp = NextLevelXp(user.Level);

        if (publishedPoems >= 1) await AwardBadgeIfMissingAsync(db, user, BadgeKind.FirstPublication, "Первый опубликованный стих");
        if (likes >= 1) await AwardBadgeIfMissingAsync(db, user, BadgeKind.FirstLike, "Первый лайк на стих");
        if (wins >= 1) await AwardBadgeIfMissingAsync(db, user, BadgeKind.FirstWin, "Первая победа");
        if (wins >= 10) await AwardBadgeIfMissingAsync(db, user, BadgeKind.TenWins, "10 побед");
        if (publishedPoems >= 100) await AwardBadgeIfMissingAsync(db, user, BadgeKind.HundredPoems, "100 опубликованных стихов");
        if (comments >= 100) await AwardBadgeIfMissingAsync(db, user, BadgeKind.ActiveCritic, "100 комментариев");
        if (user.ReputationScore >= 1000) await AwardBadgeIfMissingAsync(db, user, BadgeKind.LivingClassic, "Репутация 1000+");
    }
}
