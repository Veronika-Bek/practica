namespace QuestHouse.Data;

public class Team
{
    public int Id { get; set; }
    public string CaptainName { get; set; } = "";
    public string? Phone { get; set; }
    public int MembersCount { get; set; }
    public bool IsVeteran { get; set; }

    public List<Session> Sessions { get; set; } = new();

    public override string ToString() =>
        $"[{Id}] Капитан: {CaptainName} | Участников: {MembersCount} | Тел.: {Phone ?? "не указан"} | {(IsVeteran ? "бывалые" : "новички")}";
}