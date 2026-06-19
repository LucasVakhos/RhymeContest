using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace RhymeContest.Module.BusinessObjects;

public sealed class RhymeContestEFCoreDbContextFactory
    : IDesignTimeDbContextFactory<RhymeContestEFCoreDbContext>
{
    public RhymeContestEFCoreDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<RhymeContestEFCoreDbContext>();

        optionsBuilder.UseSqlServer(
            "Server=(localdb)\\MSSQLLocalDB;Database=RhymeContest;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True");

        return new RhymeContestEFCoreDbContext(optionsBuilder.Options);
    }
}
