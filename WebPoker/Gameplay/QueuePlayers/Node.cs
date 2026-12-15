using WebPoker.Models;
namespace WebPoker.Gameplay.QueuePlayers
{
    public class Node
    {
        Player? Value { get; set; }
        Node? Next { get; set; }
        public Node(Player value) => Value = value;
    }
}
