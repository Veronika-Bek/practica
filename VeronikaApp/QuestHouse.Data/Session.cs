namespace QuestHouse.Data;

public class Session
{
    public int Id { get; set; }
    public int QuestId { get; set; }
    public int TeamId { get; set; }
    public DateTime StartDate { get; set; }
    public int TotalPrice { get; set; }
    public bool IsCompleted { get; set; }

    public Quest? Quest { get; set; }
    public Team? Team { get; set; }

    public override string ToString() =>
        $"[{Id}] Квест: {Quest?.Title ?? QuestId.ToString()} | Команда: {Team?.CaptainName ?? TeamId.ToString()} | {StartDate:dd.MM.yyyy HH:mm} | {TotalPrice} руб. | {(IsCompleted ? "завершён" : "в процессе")}";
}