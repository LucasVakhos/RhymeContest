
namespace RhymeContest.Module.Services.Live
{
    public class LiveVoteUpdate
    {
        public int EntryId { get; set; }
        public int Score { get; set; }
    }

    public class LiveUserPresence
    {
        public string UserName { get; set; }
        public string ContestId { get; set; }
    }
}
