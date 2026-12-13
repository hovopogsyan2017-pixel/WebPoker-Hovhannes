using WebPoker.DomainModels.Enums;

namespace WebPoker.Models;

public class PocketMaker
{
    public List<Card>? Pocket { get; set; } 
    public void MakePocket()
    {
        Pocket = new();
        foreach (CardSuits suit in Enum.GetValues(typeof(CardSuits)))
            foreach (CardRanks rank in Enum.GetValues(typeof(CardRanks)))
                Pocket.Add(new Card(rank, suit, (int)rank + 2));
    }
}
