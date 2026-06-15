using DevExpress.Data.Filtering;
using DevExpress.ExpressApp;

namespace RhymeContest.Module.BusinessObjects.Reveal;

public sealed class ContestRevealEngine
{
    public ContestRevealSnapshot CreateSnapshot(IObjectSpace objectSpace, Contest contest, ApplicationUser? user, string? note)
    {
        var existing = objectSpace.FindObject<ContestRevealSnapshot>(
            CriteriaOperator.Parse("Contest = ?", contest));

        if (existing != null)
            return existing;

        var snapshot = objectSpace.CreateObject<ContestRevealSnapshot>();
        snapshot.Contest = contest;
        snapshot.ContestTitleSnapshot = contest.Title;
        snapshot.ContestStatusSnapshot = contest.Status;
        snapshot.StartDateSnapshot = contest.StartDate;
        snapshot.VoteDateSnapshot = contest.VoteDate;
        snapshot.EndDateSnapshot = contest.EndDate;
        snapshot.RevealedOn = DateTime.Now;
        snapshot.RevealedBySnapshot = user?.DisplayName ?? user?.UserName;
        snapshot.Note = note;

        var entries = contest.Entries
            .Where(entry => !entry.OutOfContest && !entry.IsClosed && entry.ModerationStatus == ContestEntryModerationStatus.Approved)
            .OrderBy(entry => entry.Rank == 0 ? int.MaxValue : entry.Rank)
            .ThenBy(entry => entry.EntryNumber)
            .ThenBy(entry => entry.PoemTitle)
            .ToList();

        foreach (var entry in entries)
        {
            var entrySnapshot = objectSpace.CreateObject<ContestRevealEntrySnapshot>();
            entrySnapshot.Snapshot = snapshot;
            entrySnapshot.OriginalEntryId = entry.ID;
            entrySnapshot.EntryNumber = entry.EntryNumber;
            entrySnapshot.TopicNameSnapshot = entry.TopicName;
            entrySnapshot.EntryTitleSnapshot = entry.PoemTitle;
            entrySnapshot.PoemTextSnapshot = entry.PoemText;
            entrySnapshot.OriginalAuthorId = entry.Author?.ID;
            entrySnapshot.AuthorDisplayNameSnapshot = GetAuthorDisplayName(entry.Author);
            entrySnapshot.FinalScore = entry.TotalScore;
            entrySnapshot.VoteCount = entry.VoteCount;
            entrySnapshot.AverageScore = entry.AverageScore;
            entrySnapshot.Place = entry.Rank;
            entrySnapshot.IsWinner = entry.IsWinner;
            snapshot.Entries.Add(entrySnapshot);

            foreach (var rating in entry.Ratings.OrderByDescending(r => r.Score).ThenBy(r => r.RatedOn))
            {
                var ratingSnapshot = objectSpace.CreateObject<ContestRevealRatingSnapshot>();
                ratingSnapshot.EntrySnapshot = entrySnapshot;
                ratingSnapshot.OriginalRatingId = rating.ID;
                ratingSnapshot.Score = rating.Score;
                ratingSnapshot.PenaltyScore = rating.PenaltyScore;
                ratingSnapshot.CountedScore = rating.Score + rating.PenaltyScore;
                ratingSnapshot.Comment = rating.Comment;
                ratingSnapshot.RatedOn = rating.RatedOn;
                ratingSnapshot.VoterHiddenForever = true;
                entrySnapshot.Ratings.Add(ratingSnapshot);
            }
        }

        snapshot.TotalEntries = snapshot.Entries.Count;
        snapshot.TotalCountedRatings = snapshot.Entries.Sum(entry => entry.Ratings.Count);
        snapshot.TotalPenalties = snapshot.Entries.Sum(entry => entry.Ratings.Count(rating => rating.PenaltyScore != 0));
        snapshot.IsLocked = true;
        return snapshot;
    }

    private static string GetAuthorDisplayName(ApplicationUser? author)
    {
        if (author == null)
            return "Автор неизвестен";

        if (!string.IsNullOrWhiteSpace(author.DisplayName))
            return author.DisplayName;

        if (!string.IsNullOrWhiteSpace(author.Nickname))
            return author.Nickname;

        if (!string.IsNullOrWhiteSpace(author.UserName))
            return author.UserName;


        return "Автор неизвестен";
    }
}
