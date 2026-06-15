using System;

namespace RhymeContest.Module.BusinessObjects.LegacyImport;

public class Author
{
    public int Id { get; set; }
    public int OldFirebirdId { get; set; }

    public string Name { get; set; } = "";
    public string? Nickname { get; set; }
    public string? Url { get; set; }
    public string? SiteId { get; set; }
    public string? NameId { get; set; }
}

public class Poem
{
    public int Id { get; set; }
    public int OldFirebirdId { get; set; }

    public int AuthorId { get; set; }
    public Author Author { get; set; } = null!;

    public string Text { get; set; } = "";
    public string? SourceUrl { get; set; }
}

public class Contest
{
    public int Id { get; set; }
    public int OldFirebirdId { get; set; }

    public int? OldContestNameId { get; set; }
    public int? OldOwnerPoetId { get; set; }

    public int? Number { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? VoteDate { get; set; }
    public DateTime? EndDate { get; set; }

    public int Stage { get; set; }

    public bool IsOpened { get; set; }
    public bool IsReceptionClosed { get; set; }
    public bool IsVoteClosed { get; set; }
    public bool IsClosed { get; set; }
}

public class ContestTopic
{
    public int Id { get; set; }
    public int OldFirebirdId { get; set; }

    public int ContestId { get; set; }
    public Contest Contest { get; set; } = null!;

    public int? OldPoetId { get; set; }
    public int? OldTopicTypeId { get; set; }

    public string Name { get; set; } = "";
    public string? AuthorText { get; set; }
}

public class ContestEntry
{
    public int Id { get; set; }
    public int OldFirebirdId { get; set; }

    public int ContestId { get; set; }
    public Contest Contest { get; set; } = null!;

    public int AuthorId { get; set; }
    public Author Author { get; set; } = null!;

    public int PoemId { get; set; }
    public Poem Poem { get; set; } = null!;

    public int? TopicId { get; set; }
    public ContestTopic? Topic { get; set; }

    public int Number { get; set; }
    public bool OutOfContest { get; set; }
    public bool IsClosed { get; set; }
    public int Rate { get; set; }
}

public class VoteSheet
{
    public int Id { get; set; }
    public int OldFirebirdId { get; set; }

    public int ContestId { get; set; }
    public Contest Contest { get; set; } = null!;

    public int VoterId { get; set; }
    public Author Voter { get; set; } = null!;

    public DateTime CreatedAt { get; set; }
    public string? OriginalText { get; set; }

    public bool IsVoted { get; set; }
    public bool HasErrors { get; set; }
    public int Rate { get; set; }
}

public class Vote
{
    public int Id { get; set; }
    public int OldFirebirdId { get; set; }

    public int VoteSheetId { get; set; }
    public VoteSheet VoteSheet { get; set; } = null!;

    public int ContestEntryId { get; set; }
    public ContestEntry ContestEntry { get; set; } = null!;

    public int VoterId { get; set; }
    public Author Voter { get; set; } = null!;

    public int EntryNumber { get; set; }
    public int Rate { get; set; }
    public int PenaltyRate { get; set; }
    public int? OldVoteNoteId { get; set; }
}

public class Winner
{
    public int Id { get; set; }

    public int ContestId { get; set; }
    public Contest Contest { get; set; } = null!;

    public int ContestEntryId { get; set; }
    public ContestEntry ContestEntry { get; set; } = null!;

    public int PlaceFrom { get; set; }
    public int PlaceTo { get; set; }
    public int Rate { get; set; }

    public int? OldTopicId { get; set; }
}