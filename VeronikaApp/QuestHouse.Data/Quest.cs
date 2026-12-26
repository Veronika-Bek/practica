namespace QuestHouse.Data;

public class Quest
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public int FearLevel { get; set; }
    public int DurationMinutes { get; set; }
    public bool IsActive { get; set; }

    public List<Session> Sessions { get; set; } = new();

    public override string ToString() =>
        $"[{Id}] {Title} | Страх: {FearLevel} | {DurationMinutes} мин | {(IsActive ? "активен" : "неактивен")}";
}