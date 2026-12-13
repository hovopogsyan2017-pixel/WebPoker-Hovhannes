namespace WebPoker.DomainModels.ForDb;

public class PokerHand
{
    public Guid Id { get; set; }
    public DateTime StartedAtUtc { get; set; }
    public DateTime FinishedAtUtc { get; set; }
    public int? FinalPot { get; set; }
    public string? Result { get; set; }
}

