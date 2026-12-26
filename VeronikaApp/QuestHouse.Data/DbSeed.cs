namespace QuestHouse.Data;

public static class DbSeed
{
    public static void Seed(AppDbContext db)
    {
        if (db.Quests.Any() || db.Teams.Any() || db.Sessions.Any())
            return;

        var quests = new List<Quest>
        {
            new() { Title = "Заброшенная лаборатория", FearLevel = 4, DurationMinutes = 60, IsActive = true },
            new() { Title = "Тайна старого особняка", FearLevel = 3, DurationMinutes = 75, IsActive = true },
            new() { Title = "Побег из бункера", FearLevel = 5, DurationMinutes = 90, IsActive = true },
            new() { Title = "Цирк теней", FearLevel = 2, DurationMinutes = 45, IsActive = false }
        };
        db.Quests.AddRange(quests);

        var teams = new List<Team>
        {
            new() { CaptainName = "Алексей", Phone = "+79990001122", MembersCount = 4, IsVeteran = false },
            new() { CaptainName = "Мария", Phone = "+79990003344", MembersCount = 5, IsVeteran = true },
            new() { CaptainName = "Игорь", Phone = null, MembersCount = 3, IsVeteran = true }
        };
        db.Teams.AddRange(teams);

        var sessions = new List<Session>
        {
            new() { Quest = quests[0], Team = teams[0], StartDate = new DateTime(2026, 10, 10, 18, 0, 0), TotalPrice = 6000, IsCompleted = true },
            new() { Quest = quests[1], Team = teams[1], StartDate = new DateTime(2026, 10, 12, 20, 0, 0), TotalPrice = 7500, IsCompleted = true },
            new() { Quest = quests[2], Team = teams[2], StartDate = new DateTime(2026, 10, 15, 19, 30, 0), TotalPrice = 9000, IsCompleted = false },
            new() { Quest = quests[0], Team = teams[1], StartDate = new DateTime(2026, 10, 18, 17, 0, 0), TotalPrice = 6000, IsCompleted = false }
        };
        db.Sessions.AddRange(sessions);

        db.SaveChanges();
    }
}