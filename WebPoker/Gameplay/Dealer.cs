using System.Security.Cryptography;
using WebPoker.Models;

namespace WebPoker.Gameplay;

internal sealed class Dealer
{
    private readonly List<Card> deck;
    public Dealer(IEnumerable<Player> players)
    {
        var pocket = new PocketMaker();
        pocket.MakePocket();
        deck = pocket.Pocket!;
        for (int i = deck.Count - 1; i > 0; i--)
        {
            int j = RandomNumberGenerator.GetInt32(i + 1);
            (deck[i], deck[j]) = (deck[j], deck[i]);
        }
        foreach (var player in players)
            player.PlayerCards = [Draw(), Draw()];
    }

    private Card Draw()
    {
        var card = deck[^1];
        deck.RemoveAt(deck.Count - 1);
        return card;
    }

    public Card[] DealBoard() => [Draw(), Draw(), Draw(), Draw(), Draw()];
}
