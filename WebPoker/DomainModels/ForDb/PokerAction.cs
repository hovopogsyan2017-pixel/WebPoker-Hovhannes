using WebPoker.DomainModels.Enums;
namespace WebPoker.DomainModels.ForDb
{
    public class PokerAction
    {
        public Guid HandId { get; set; }
        public int SequenceNumber { get; set; }
        public DateTime OccuredAtUtc { get; set; }

        public int? PlayerId { get; set; }
        public string? PlayerName { get; set; }
        public HandStage Stage { get; set; }
        public PokerActionType Action { get; set; } 

        public int Chips { get; set; }
        public int PotAfter { get; set; }
        public bool IsAllIn { get; set; }
        public string? CommunityCards { get; set; }
    }
}
