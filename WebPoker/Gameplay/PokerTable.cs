using WebPoker.Models;
namespace WebPoker.Gameplay;

public sealed class PokerTable
{
    private sealed class Seat(int id, string name, int chips)
    {
        public Player Player { get; set; } = new() { Id = id, Nickname = name, Balance = chips };
        public int Stack = chips, Bet, Paid;
        public Seat Copy()
        {
            var copy = (Seat)MemberwiseClone();
            copy.Player = new Player { Id = Player.Id, Nickname = Player.Nickname,
                Balance = Player.Balance, PlayerCards = Player.PlayerCards };
            return copy;
        }
        public bool Pending, Ready;
        public DateTime Seen = DateTime.UtcNow;
    }
    private List<Seat> seats = []Քւ
    private Card[] board = [];
    private int street;
    private static readonly string[] Stages = ["PreFlop","Flop","Turn","River","Finished"];
    public Dictionary<int,int> Changes { get; private set; } = [];
    public bool HasPlayer(int id) => Index(id) >= 0;
    public PokerTable Copy()
    {
        var copy = (PokerTable)MemberwiseClone();
        copy.seats = seats.Select(s => s.Copy()).ToList();
        copy.Changes = [];
        return copy;
    }
    private int button = -1, actor = -1, pot, minRaise = 20, version, hand;
    private bool reveal;
    private string message = "Take a seat to play.";
    private int Target => seats.Max(s => s.Bet);
    private int Cap => seats.Min(s => s.Bet + s.Stack);
    private bool Playing => actor >= 0;
    private int Index(int id) => seats.FindIndex(s => s.Player.Id == id);
    private void Pay(Seat seat, int amount)
    {
        if (amount < 0 || amount > seat.Stack) throw new InvalidOperationException("Insufficient chips.");
        seat.Stack -= amount;
        seat.Paid += amount;
        seat.Bet += amount;
        pot += amount;
    }
    private void Leave(int i)
    {
        if (Playing) Award(1-i, "Opponent left");
        seats.RemoveAt(i);
        seats.RemoveAll(s => s.Player.Id == 0);
        foreach (var s in seats) s.Ready = false;
        actor = button = -1;
        street = 0;
        board = [];
        reveal = false;
        message = "Waiting for the next hand.";
        version++;
    }
    public void Expire()
    {
        var cutoff = DateTime.UtcNow.AddMinutes(-3);
        foreach (var expired in seats.Where(s => s.Player.Id != 0 && s.Seen < cutoff)
                     .OrderBy(s => s.Seen).ToArray())
            Leave(seats.IndexOf(expired));
    }
    public object Visit(int id, string name, string? move, int amount, int expected, decimal balance)
    {
        int index = Index(id);
        if (index >= 0) seats[index].Seen = DateTime.UtcNow;
        if (move is not null)
        {
            if (expected != version) throw new InvalidOperationException("The table changed. Please try again.");
            if (move == "join" && index < 0 && seats.Count < 2)
            {
                if (balance < 20) throw new InvalidOperationException("You need at least 20 chips.");
                seats.Add(new Seat(id, name, (int)Math.Min(100000000, decimal.Truncate(balance))));
                message = "Waiting for players to ready up.";
            }
            else if (index < 0) throw new InvalidOperationException("Seat unavailable.");
            else if (move == "leave") Leave(index);
            else if (move == "practice" && seats.Count == 1)
            {
                seats.Add(new Seat(0,"House bot",1000){ Ready = true });
                seats[index].Ready = true;
                Start();
            }
            else if (move == "ready" && !Playing)
            {
                seats[index].Ready = true;
                if (seats.Count == 2 && seats.All(s => s.Ready)) Start();
            }
            else if (Playing && index == actor) Act(move, amount);
            else throw new InvalidOperationException("That action is unavailable.");
            while (Playing && seats[actor].Player.Id == 0)
            {
                int due = Target - seats[actor].Bet;
                Act(due > 0 ? "call" : "check", 0);
            }
            version++;
        }
        index = Index(id);
        bool turn = Playing && index == actor;
        return new {
            version, hand, stage = board.Length == 0 && street != 4 ? "Waiting" : Stages[street], opening = Playing && Target == 0,
            message, pot, mine = index, actor, button, turn, minRaiseTo = Playing ? Math.Min(Cap, Target + minRaise) : 0,
            maxRaiseTo = Playing ? Cap : 0, canRaise = turn && Cap > Target, call = turn ? Target-seats[index].Bet : 0,
            board = board.Take(street == 0 ? 0 : Math.Min(5, street+2)).Select(Code).ToArray(),
            seats = seats.Select((s,i) => new {name=s.Player.Nickname, s.Stack, s.Bet, s.Ready,
                cards = board.Length > 0 && (i == index || reveal)
                    ? s.Player.PlayerCards.Select(Code).ToArray() : Array.Empty<string>() }).ToArray()
        };
    }
    private static string Code(Card c) => "23456789TJQKA"[(int)c.CardRank].ToString()+"в™Ґв™Јв™ в™¦"[(int)c.CardSuit];
    private void Start()
    {
        foreach (var s in seats)
        {
            if (s.Player.Id == 0 && s.Stack < 20) s.Stack = 1000;
            if (s.Stack < 20) throw new InvalidOperationException("Each player needs at least 20 chips.");
            s.Ready = s.Player.Id == 0;
            s.Pending = true;
            s.Bet = s.Paid = 0;
        }
        board = new Dealer(seats.Select(s => s.Player)).DealBoard();
        street = 0;
        hand++;
        button = (button+1)%2;
        actor = button;
        reveal = false;
        minRaise = 20;
        Pay(seats[button],10);
        Pay(seats[1-button],20);
        message = "Blinds posted.";
    }
    private void Act(string move, int amount)
    {
        var s = seats[actor];
        var other = seats[1-actor];
        int due = Target-s.Bet;
        switch(move)
        {
            case "fold": Award(1-actor,"Fold"); return;
            case "call" when due > 0: Pay(s,due); break;
            case "check" when due == 0: break;
            case "bet" when Target == 0 && amount > 0 && amount <= Cap && (amount >= minRaise || amount == Cap):
            case "raise" when Target > 0 && amount > Target && amount <= Cap && (amount >= Target+minRaise || amount == Cap):
                minRaise = Math.Max(minRaise,amount-Target);
                Pay(s,amount-s.Bet);
                other.Pending = true;
                break;
            default: throw new InvalidOperationException("Illegal bet or action.");
        }
        message = $"{s.Player.Nickname} В· {move}";
        s.Pending = false;
        if (other.Pending && other.Stack > 0 && (s.Stack > 0 || other.Bet < s.Bet))
        {
            actor = 1-actor;
            return;
        }
        do
        {
            street++;
            if (street == 4)
            {
                reveal = true;
                var scores = seats.Select(x => HandValue.Best([..x.Player.PlayerCards, ..board])).ToArray();
                Award(scores[0]==scores[1] ? -1 : scores[0]>scores[1] ? 0 : 1, HandValue.Names[scores.Max() >> 20]);
                return;
            }
        } while (seats.Any(x=>x.Stack==0));
        foreach(var seat in seats){ seat.Bet=0; seat.Pending=true; }
        minRaise=20;
        actor=1-button;
    }
    private void Award(int winner,string reason)
    {
        message = winner < 0 ? $"Split pot В· {pot} chips В· {reason}"
            : $"{seats[winner].Player.Nickname} wins {pot} В· {reason}";
        for (int i = 0; i < seats.Count; i++)
        {
            var seat = seats[i];
            int prize = winner < 0 ? pot/2 + (i == 1 ? pot%2 : 0) : winner == i ? pot : 0;
            seat.Stack += prize;
            if (seat.Player.Id != 0) Changes[seat.Player.Id] = prize - seat.Paid;
        }
        // Fold ends the hand without exposing future community cards.
        board = board.Take(street == 0 ? 0 : Math.Min(5,street+2)).ToArray();
        street = 4;
        actor=-1; pot=0;
        foreach(var s in seats) s.Bet=0;
    }
}
