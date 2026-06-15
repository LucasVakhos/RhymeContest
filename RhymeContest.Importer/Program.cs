using FirebirdSql.Data.FirebirdClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using RhymeContest.Importer;
using RhymeContest.Module.BusinessObjects;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var config = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false)
    .Build();

var fbOptions = config.GetSection("Firebird").Get<FirebirdImportOptions>()
    ?? throw new InvalidOperationException("Не найдена секция Firebird в appsettings.json.");

var sqlConnectionString = config["SqlServer:ConnectionString"]
    ?? throw new InvalidOperationException("Не найдена строка SqlServer:ConnectionString.");

var databasePath = args.Length > 0 ? args[0] : AskDatabasePath(fbOptions.DefaultDatabasePath);

if (!File.Exists(databasePath))
{
    Console.WriteLine($"Файл Firebird не найден:");
    Console.WriteLine(databasePath);
    return;
}

var firebirdConnectionString = BuildFirebirdConnectionString(fbOptions, databasePath);

Console.WriteLine("Firebird:");
Console.WriteLine(databasePath);
Console.WriteLine();

var dbOptions = new DbContextOptionsBuilder<RhymeContestEFCoreDbContext>()
    .UseSqlServer(sqlConnectionString)
    .Options;

await using var db = new RhymeContestEFCoreDbContext(dbOptions);
await db.Database.MigrateAsync();

await using var fb = new FbConnection(firebirdConnectionString);
await fb.OpenAsync();

var importer = new FirebirdImporter(fb, db);
await importer.ImportAsync();

Console.WriteLine();
Console.WriteLine("Импорт завершён.");

static string AskDatabasePath(string defaultPath)
{
    Console.WriteLine("Введите путь к Firebird базе .FDB.");
    Console.WriteLine($"Enter = использовать по умолчанию: {defaultPath}");
    Console.Write("> ");

    var input = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(input))
        return defaultPath;

    return input.Trim('"', ' ');
}

static string BuildFirebirdConnectionString(FirebirdImportOptions options, string databasePath)
{
    var builder = new FbConnectionStringBuilder
    {
        UserID = options.User,
        Password = options.Password,
        Database = databasePath,
        DataSource = options.DataSource,
        Port = options.Port,
        Dialect = 3,
        Charset = options.Charset,
        ServerType = FbServerType.Default
    };

    return builder.ToString();
}
