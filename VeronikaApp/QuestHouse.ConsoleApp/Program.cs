using Microsoft.EntityFrameworkCore;
using QuestHouse.Data;

Console.WriteLine($"Путь к базе: {AppDbContext.DbPath}");

using var db = new AppDbContext();
db.Database.EnsureCreated();
DbSeed.Seed(db);

Console.WriteLine("\n=== Квесты ===");
foreach (var q in db.Quests.ToList())
    Console.WriteLine(q);

Console.WriteLine("\n=== Команды ===");
foreach (var t in db.Teams.ToList())
    Console.WriteLine(t);

Console.WriteLine("\n=== Сеансы ===");
var sessions = db.Sessions
    .Include(s => s.Quest)
    .Include(s => s.Team)
    .ToList();

foreach (var s in sessions)
    Console.WriteLine(s);