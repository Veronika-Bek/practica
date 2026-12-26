using Microsoft.EntityFrameworkCore;

namespace QuestHouse.Data;

public class AppDbContext : DbContext
{
    public DbSet<Quest> Quests => Set<Quest>();
    public DbSet<Team> Teams => Set<Team>();
    public DbSet<Session> Sessions => Set<Session>();

    public static string DbPath
    {
        get
        {
            var folder = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            Directory.CreateDirectory(folder);
            return Path.Combine(folder, "questhouse.db");
        }
    }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite($"Data Source={DbPath}");
}