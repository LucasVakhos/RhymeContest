using Microsoft.Extensions.DependencyInjection;
using RhymeContest.Module.Services.Live;
using RhymeContest.Module.Services.Moderation;
using RhymeContest.Module.Services.Voting;

namespace RhymeContest.Blazor.Server.Services.Voting;

public static class VoteServiceRegistration
{
    public static IServiceCollection AddRhymeContestVotingV41(this IServiceCollection services)
    {
        services.AddSingleton<FraudDetector>();
        services.AddSingleton<LiveRedditLeaderboardCache>();

        services.AddScoped<DeltaLeaderboardCache>();
        services.AddScoped<DeltaLeaderboardServiceXaf>();

        services.AddScoped<TrustScoreServiceXaf>();
        services.AddScoped<ReputationServiceXaf>();
        services.AddScoped<AntiCollusionServiceXaf>();
        services.AddScoped<VoteRollbackServiceXaf>();

        services.AddScoped<ShadowModerationReportServiceXaf>();

        services.AddScoped<VoteServiceV3_5_Xaf>();
        services.AddScoped<VoteServiceV3_4_Xaf>();

        services.AddScoped<LiveVoteStreamService>();
        services.AddScoped<LiveVoteIntegration>();

        return services;
    }

    public static IServiceCollection AddRhymeContestVotingV40(this IServiceCollection services)
        => services.AddRhymeContestVotingV41();

    public static IServiceCollection AddRhymeContestVotingV37(this IServiceCollection services)
        => services.AddRhymeContestVotingV41();

    public static IServiceCollection AddRhymeContestVotingV36(this IServiceCollection services)
        => services.AddRhymeContestVotingV41();

    public static IServiceCollection AddRhymeContestVotingV35(this IServiceCollection services)
        => services.AddRhymeContestVotingV41();

    public static IServiceCollection AddRhymeContestVotingV34(this IServiceCollection services)
        => services.AddRhymeContestVotingV41();
}
