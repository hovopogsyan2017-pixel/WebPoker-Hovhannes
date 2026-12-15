using WebPoker.DomainModels.Enums;

namespace WebPoker.Models;
public class Player 
{
    public int Id { get; set; }
    public string? Nickname { get; set; } = string.Empty;
    public string? Password { get; set; } = string.Empty;
    public decimal Balance { get; set; } = 1500.00m;
    public Card? FirstCard { get; set;}
    public Card? SecondCard { get; set; }
    //public List<Card> PlayerCards { get; set; } = [];
    public long Points { get; set; }
    public int Raiting { get; set; }
    public int Wins { get; set; }
    public AccountStatus AccountStatus { get; set; } = AccountStatus.Active;
}
