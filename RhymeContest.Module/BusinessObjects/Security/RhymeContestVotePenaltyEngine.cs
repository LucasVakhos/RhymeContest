using DevExpress.ExpressApp;

namespace RhymeContest.Module.BusinessObjects.Security;

public interface IRhymeContestVotePenaltyEngine
{
    VotePenaltyResult ApplyPenalties(
        IObjectSpace objectSpace,
        Contest contest,
        ContestVotingPenaltyRule? rule = null);
}

public sealed class RhymeContestVotePenaltyEngine : IRhymeContestVotePenaltyEngine
{
    public VotePenaltyResult ApplyPenalties(
        IObjectSpace objectSpace,
        Contest contest,
        ContestVotingPenaltyRule? rule = null)
    {
        rule ??= new ContestVotingPenaltyRule();

        var result = new VotePenaltyResult();

        if (!rule.PoetMustVote)
            return result;

        var entries = objectSpace.GetObjectsQuery<ContestEntry>()
            .Where(x => x.Contest == contest)
            .ToList();

        if (entries.Count == 0)
            return result;

        var poetUsers = GetRequiredPoets(objectSpace, contest, entries, rule)
            .DistinctBy(x => x.ID)
            .ToList();

        foreach (var poet in poetUsers)
        {
            var ownEntries = entries
                .Where(x => x.Author != null && x.Author.ID == poet.ID)
                .ToList();

            if (ownEntries.Count == 0)
                continue;

            var hasVotedInContest = objectSpace.GetObjectsQuery<ContestRating>()
                .Any(x =>
                    x.ContestEntry != null &&
                    x.ContestEntry.Contest == contest &&
                    x.Voter != null &&
                    x.Voter.ID == poet.ID &&
                    !x.IsPenalty);

            if (hasVotedInContest)
                continue;

            result.PenalizedUsersCount++;

            foreach (var ownEntry in ownEntries)
            {
                var alreadyExists = objectSpace.GetObjectsQuery<ContestRating>()
                    .Any(x =>
                        x.ContestEntry != null &&
                        x.ContestEntry.ID == ownEntry.ID &&
                        x.Voter != null &&
                        x.Voter.ID == poet.ID &&
                        x.IsPenalty);

                if (alreadyExists)
                    continue;

                var penalty = objectSpace.CreateObject<ContestRating>();
                penalty.ContestEntry = ownEntry;
                penalty.Voter = poet;
                penalty.Score = -Math.Abs(rule.MaxScore);
                penalty.IsCounted = true;
                penalty.IsPenalty = true;
                penalty.PenaltyReason = $"Поэт не проголосовал до закрытия конкурса. Штраф каждому его стиху: -{Math.Abs(rule.MaxScore)}.";
                penalty.CreatedOn = DateTime.Now;

                result.CreatedPenaltyRatingsCount++;
            }

            result.Messages.Add(
                $"{poet.UserName}: не проголосовал в конкурсе; его работ: {ownEntries.Count}; штраф каждой работе: -{Math.Abs(rule.MaxScore)}.");
        }

        objectSpace.CommitChanges();

        return result;
    }

    private static IEnumerable<ApplicationUser> GetRequiredPoets(
        IObjectSpace objectSpace,
        Contest contest,
        IList<ContestEntry> entries,
        ContestVotingPenaltyRule rule)
    {
        if (rule.PenalizeOnlyContestParticipants)
        {
            return entries
                .Where(x => x.Author != null)
                .Select(x => x.Author!)
                .DistinctBy(x => x.ID);
        }

        return objectSpace.GetObjectsQuery<ApplicationUser>()
            .Where(x => x.IsPoet);
    }
}
