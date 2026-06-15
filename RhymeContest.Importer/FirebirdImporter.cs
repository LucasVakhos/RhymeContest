using FirebirdSql.Data.FirebirdClient;
using Microsoft.EntityFrameworkCore;
using RhymeContest.Module.BusinessObjects;

namespace RhymeContest.Importer;

public sealed class FirebirdImporter
{
    private readonly FbConnection _fb;
    private readonly RhymeContestEFCoreDbContext _db;

    public FirebirdImporter(FbConnection fb, RhymeContestEFCoreDbContext db)
    {
        _fb = fb;
        _db = db;
    }

    public async Task ImportAsync()
    {
        await ImportPoetsAsync();
        await ImportContestsAsync();
        await ImportEntriesAsync();
        await ImportVotesAsync();
    }

    private async Task ImportPoetsAsync()
    {
        await using var cmd = new FbCommand("""
            select P_ID, P_NAME, P_NICKNAME, P_URL, P_SITE_ID, P_NAME_ID, P_IS_POET
            from POETS
            order by P_ID
        """, _fb);

        await using var reader = await cmd.ExecuteReaderAsync();

        int count = 0;

        while (await reader.ReadAsync())
        {
            var oldPoetId = reader.GetInt32(0);

            if (await _db.Users.AnyAsync(x => x.OldFirebirdPoetId == oldPoetId))
                continue;

            var name = GetString(reader, 1) ?? $"Poet {oldPoetId}";

            var user = new ApplicationUser
            {
                UserName = $"poet_{oldPoetId}",
                DisplayName = name,

                OldFirebirdPoetId = oldPoetId,
                Nickname = GetString(reader, 2),
                PoetUrl = GetString(reader, 3),
                OldSiteId = GetString(reader, 4),
                OldNameId = GetString(reader, 5),
                IsPoet = GetBool(reader, 6)
            };

            _db.Users.Add(user);
            count++;
        }

        await _db.SaveChangesAsync();
        Console.WriteLine($"POETS: {count}");
    }

    private async Task ImportContestsAsync()
    {
        await using var cmd = new FbCommand("""
            select C_ID, C_CN_ID, C_NUM, C_DATE, C_DATE_VOTE, C_DATE_END,
                   C_P_ID, C_STADIA, C_OPENED, C_RECEPT_CLOSED, C_VOTE_CLOSED, C_CLOSED
            from CONCURSES
            order by C_ID
        """, _fb);

        await using var reader = await cmd.ExecuteReaderAsync();

        int count = 0;

        while (await reader.ReadAsync())
        {
            var oldContestId = reader.GetInt32(0);

            if (await _db.Contests.AnyAsync(x => x.OldFirebirdContestId == oldContestId))
                continue;

            var number = GetNullableInt(reader, 2) ?? oldContestId;

            var contest = new Contest
            {
                OldFirebirdContestId = oldContestId,
                OldFirebirdContestNameId = GetNullableInt(reader, 1),
                ContestNumber = number,

                Title = $"Конкурс №{number}",
                Description = $"Импортировано из Firebird. Старый C_ID={oldContestId}",

                StartDate = GetNullableDateTime(reader, 3),
                VoteDate = GetNullableDateTime(reader, 4),
                EndDate = GetNullableDateTime(reader, 5),

                OldOwnerPoetId = GetNullableInt(reader, 6),
                Status = MapStatus(GetNullableInt(reader, 7)),

                IsOpened = GetBool(reader, 8),
                IsReceptionClosed = GetBool(reader, 9),
                IsVoteClosed = GetBool(reader, 10),
                IsClosed = GetBool(reader, 11)
            };

            _db.Contests.Add(contest);
            count++;
        }

        await _db.SaveChangesAsync();
        Console.WriteLine($"CONCURSES: {count}");
    }

    private async Task ImportEntriesAsync()
    {
        await using var cmd = new FbCommand("""
            select
                cd.CD_ID,
                cd.CD_C_ID,
                cd.CD_R_NO,
                cd.CD_OUTOF_CONTEST,
                cd.CD_CLOSED,
                cd.CD_P_ID,
                cd.CD_CT_ID,
                cd.CD_R_ID,
                cd.CD_RATE,
                r.R_CONTENT,
                r.R_URL,
                ct.CT_NAME
            from CONCURS_DTL cd
            inner join RHYMES r on r.R_ID = cd.CD_R_ID
            left join CONCURSES_TOPICS ct on ct.CT_ID = cd.CD_CT_ID
            order by cd.CD_ID
        """, _fb);

        await using var reader = await cmd.ExecuteReaderAsync();

        int count = 0;

        while (await reader.ReadAsync())
        {
            var oldEntryId = reader.GetInt32(0);

            if (await _db.ContestEntries.AnyAsync(x => x.OldFirebirdEntryId == oldEntryId))
                continue;

            var oldContestId = reader.GetInt32(1);
            var oldPoetId = reader.GetInt32(5);

            var contest = await _db.Contests
                .FirstOrDefaultAsync(x => x.OldFirebirdContestId == oldContestId);

            var author = await _db.Users
                .FirstOrDefaultAsync(x => x.OldFirebirdPoetId == oldPoetId);

            if (contest == null || author == null)
            {
                Console.WriteLine($"SKIP CD_ID={oldEntryId}: contest={oldContestId}, poet={oldPoetId}");
                continue;
            }

            var entryNumber = GetNullableInt(reader, 2) ?? 0;

            var entry = new ContestEntry
            {
                OldFirebirdEntryId = oldEntryId,
                OldFirebirdPoetId = oldPoetId,
                OldFirebirdTopicId = GetNullableInt(reader, 6),
                OldFirebirdRhymeId = GetNullableInt(reader, 7),

                Contest = contest,
                Author = author,

                EntryNumber = entryNumber,
                TopicName = GetString(reader, 11) ?? "",
                PoemTitle = $"Стих №{entryNumber}",
                PoemText = GetString(reader, 9),

                SourceUrl = GetString(reader, 10),
                OutOfContest = GetBool(reader, 3),
                IsClosed = GetBool(reader, 4),
                ImportedRate = GetNullableInt(reader, 8) ?? 0
            };

            _db.ContestEntries.Add(entry);
            count++;
        }

        await _db.SaveChangesAsync();
        Console.WriteLine($"CONCURS_DTL + RHYMES: {count}");
    }

    private async Task ImportVotesAsync()
    {
        await using var cmd = new FbCommand("""
            select
                V_ID,
                V_CV_ID,
                V_CD_ID,
                V_P_ID,
                V_RATE,
                V_P_RATE
            from VOTES
            order by V_ID
        """, _fb);

        await using var reader = await cmd.ExecuteReaderAsync();

        int count = 0;

        while (await reader.ReadAsync())
        {
            var oldVoteId = reader.GetInt32(0);

            if (await _db.ContestRatings.AnyAsync(x => x.OldFirebirdVoteId == oldVoteId))
                continue;

            var oldEntryId = reader.GetInt32(2);
            var oldVoterId = reader.GetInt32(3);

            var entry = await _db.ContestEntries
                .FirstOrDefaultAsync(x => x.OldFirebirdEntryId == oldEntryId);

            var voter = await _db.Users
                .FirstOrDefaultAsync(x => x.OldFirebirdPoetId == oldVoterId);

            if (entry == null || voter == null)
            {
                Console.WriteLine($"SKIP V_ID={oldVoteId}: entry={oldEntryId}, voter={oldVoterId}");
                continue;
            }

            var score = GetNullableInt(reader, 4) ?? 3;

            if (score < 1 || score > 4)
                score = 3;

            var rating = new ContestRating
            {
                OldFirebirdVoteId = oldVoteId,
                OldFirebirdVoteSheetId = GetNullableInt(reader, 1),

                ContestEntry = entry,
                Voter = voter,

                Score = score,
                PenaltyScore = GetNullableInt(reader, 5) ?? 0,
                RatedOn = DateTime.Now,
                Comment = "Импортировано из Firebird"
            };

            _db.ContestRatings.Add(rating);
            count++;
        }

        await _db.SaveChangesAsync();
        Console.WriteLine($"VOTES: {count}");
    }

    private static ContestStatus MapStatus(int? oldStage)
    {
        return oldStage switch
        {
            0 => ContestStatus.Announced,
            1 => ContestStatus.Open,
            2 => ContestStatus.VotingOpen,
            3 => ContestStatus.VotingOpen,
            4 => ContestStatus.Results,
            5 => ContestStatus.Closed,
            6 => ContestStatus.Closed,
            _ => ContestStatus.Announced
        };
    }

    private static string? GetString(FbDataReader reader, int index)
    {
        return reader.IsDBNull(index) ? null : reader.GetString(index);
    }

    private static int? GetNullableInt(FbDataReader reader, int index)
    {
        return reader.IsDBNull(index) ? null : Convert.ToInt32(reader.GetValue(index));
    }

    private static DateTime? GetNullableDateTime(FbDataReader reader, int index)
    {
        return reader.IsDBNull(index) ? null : reader.GetDateTime(index);
    }

    private static bool GetBool(FbDataReader reader, int index)
    {
        if (reader.IsDBNull(index))
            return false;

        return Convert.ToInt32(reader.GetValue(index)) == 1;
    }
}
