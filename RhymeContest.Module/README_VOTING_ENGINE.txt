RhymeContest Voting Engine
==========================

Добавлен предметный слой голосования.

Правила:
- Poet может голосовать, в том числе за свою работу.
  Голос за себя принимается, но IsCounted=false и не попадает в ScoreSum.
- Judge может голосовать только в назначенном конкурсе.
  Голос за себя принимается, но не учитывается.
- Reader может голосовать за каждую работу только один раз.
  Ограничение строится по паре ContestEntry + VoteFingerprint.
- Guest может голосовать по желанию.
  Для гостевого голоса нужно передать IP/отпечаток посетителя.
- Moderator может просматривать оценки.
- Administrator может всё.

Новые поля ContestRating:
- VoterIpAddress
- VoteFingerprint
- IsCounted
- NotCountedReason
- IsSelfVote

ScoreSum в ContestEntry теперь считает только оценки с IsCounted=true.
RawScoreSum оставлен как сумма всех принятых голосов.

Основной сервис:
IRhymeContestVoteEngine / RhymeContestVoteEngine

Пример:

var engine = new RhymeContestVoteEngine();
var decision = engine.CanSubmitVote(user, entry, ip);

if (!decision.CanVote)
    throw new UserFriendlyException(decision.RejectReason);

var rating = objectSpace.CreateObject<ContestRating>();
rating.ContestEntry = entry;
rating.Voter = user;
rating.VoterIpAddress = ip;
rating.VoteFingerprint = RhymeContestVoteEngine.BuildVoteFingerprint(user, ip);
rating.Score = score;
rating.IsCounted = decision.IsCounted;
rating.NotCountedReason = decision.NotCountedReason;

Важно:
после применения патча нужна миграция EF Core, потому что меняются ContestRating и ContestMembership.
