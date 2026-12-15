using WebPoker.Models;
namespace WebPoker.Gameplay.QueuePlayers
{
    public class LinkedListForPlayer
    {
        public Node? Tail { get; private set; }
        public Node? Head { get; private set; }
        public Node? Current { get; private set; }
        public int Count { get; private set; }


        public void Add(Player player)
        {
            if (player is null)
                return;
            var node = new Node(player);

            if(Tail is null)


        }



    }
}