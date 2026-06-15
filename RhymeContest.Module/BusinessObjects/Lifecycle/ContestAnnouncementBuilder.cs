using System;
using System.Linq;
using System.Text;
using RhymeContest.Module.BusinessObjects;

namespace RhymeContest.Module.BusinessObjects.Lifecycle;

public sealed class ContestAnnouncementBuilder
{
    public string Build(Contest contest, string contestUrl, string hostPrivateMessageUrl)
    {
        var hostName = contest.Host?.DisplayName ?? contest.Host?.UserName ?? "ведущий конкурса";
        var sb = new StringBuilder();

        sb.AppendLine("❗УВАЖАЕМЫЕ АВТОРЫ");
        sb.AppendLine($"Недельный конкурс №{contest.ContestNumber} \"{contest.Title}\" начинается.");
        sb.AppendLine($"Ведущим конкурса назначается {hostName}.");

        if (contest.SubmissionEndsAt.HasValue)
        {
            sb.AppendLine("Убедительная просьба: свои замечательные работы присылайте ведущему в л/с " +
                          $"до {contest.SubmissionEndsAt.Value:dd.MM.yyyy} г. включительно " +
                          $"(до {contest.SubmissionEndsAt.Value:HH:mm}).");
        }

        sb.AppendLine("АВТОРЫ, помните, что Ваше голосование является обязательным и очень важным.))");
        sb.AppendLine("Штраф для авторов, игнорирующих голосование - минус 4 балла.");
        sb.AppendLine("Конкурс находится здесь 👇");
        sb.AppendLine(contestUrl);
        sb.AppendLine("Работы высылать в личку 👇");
        sb.AppendLine(hostPrivateMessageUrl);
        sb.AppendLine("*********************************");
        sb.AppendLine("Темы конкурса:");

        foreach (var topic in contest.Topics.OrderBy(x => x.Number))
        {
            if (topic.IsBonus)
                continue;

            var author = topic.ProposedBy?.DisplayName ?? topic.ProposedBy?.UserName;
            if (!string.IsNullOrWhiteSpace(author))
                sb.AppendLine($"От {author}:");

            sb.AppendLine($"{topic.Number}) {topic.Text} ({ToDisplayName(topic.Kind)})");
        }

        var bonus = contest.Topics.OrderBy(x => x.Number).FirstOrDefault(x => x.IsBonus);
        if (bonus != null)
        {
            sb.AppendLine("=================================================================");
            sb.AppendLine("🔴 БОНУС");
            sb.AppendLine($"{bonus.Number}) {bonus.Text} ({ToDisplayName(bonus.Kind)})");
            sb.AppendLine("Авторы, уже написавшие стих в конкурс, имеют право поставить свой ранее написанный стих на бонусную тему.");
        }

        sb.AppendLine("Полетели!");
        return sb.ToString();
    }

    private static string ToDisplayName(ContestTopicKind kind) => kind switch
    {
        ContestTopicKind.Line => "Строка",
        ContestTopicKind.LineTopic => "Строка-тема",
        ContestTopicKind.Theme => "Тема",
        ContestTopicKind.FreeTheme => "Вольная тема",
        _ => kind.ToString()
    };
}
