using Microsoft.EntityFrameworkCore;
using RhymeContest.Module.BusinessObjects.Reveal;

namespace RhymeContest.Module.BusinessObjects.Reputation;

public sealed class PoetReputationEngine
{
    private readonly RhymeContestDbContext dbContext;

    public PoetReputationEngine(RhymeContestDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task RebuildMedalsFromRevealSnapshotsAsync(CancellationToken cancellationToken = default)
    {
        var snapshots = await dbContext.ContestRevealSnapshots
            .Include(snapshot => snapshot.Contest)
            .Include(snapshot => snapshot.Entries)
            .ToListAsync(cancellationToken);

        foreach (var snapshot in snapshots)
            await AwardSnapshotMedalsAsync(snapshot, cancellationToken);

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task AwardSnapshotMedalsAsync(ContestRevealSnapshot snapshot, CancellationToken cancellationToken = default)
    {
        foreach (var entry in snapshot.Entries.Where(entry => entry.OriginalAuthorId.HasValue && entry.Place > 0 && entry.Place <= 3))
        {
            var user = await dbContext.Users.FirstOrDefaultAsync(x => x.ID == entry.OriginalAuthorId.Value, cancellationToken);
            if (user == null)
                continue;

            var medalKind = entry.Place == 1 ? PoetMedalKind.ContestWinner : PoetMedalKind.PrizeWinner;
            var alreadyExists = await dbContext.PoetMedals.AnyAsync(medal =>
                medal.UserId == user.ID &&
                medal.Contest != null && snapshot.Contest != null && medal.Contest.ID == snapshot.Contest.ID &&
                medal.Kind == medalKind &&
                medal.Place == entry.Place,
                cancellationToken);

            if (alreadyExists)
                continue;

            dbContext.PoetMedals.Add(new PoetMedal
            {
                User = user,
                Contest = snapshot.Contest,
                Kind = medalKind,
                Place = entry.Place,
                Score = entry.FinalScore,
                Title = entry.Place == 1 ? "Победитель конкурса" : $"{entry.Place} место",
                Description = $"{entry.EntryTitleSnapshot}: {entry.FinalScore} баллов"
            });
        }
    }
}
