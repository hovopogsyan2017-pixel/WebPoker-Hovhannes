using WebPoker.RepositoryInterfaces;

namespace WebPoker.Gameplay;

public sealed class TableSession
{
    internal readonly SemaphoreSlim Gate = new(1, 1);
    internal PokerTable Current { get; private set; } = new();

    // Caller holds Gate. Publish the new state only after the database accepts both balances.
    internal async Task CommitAsync(PokerTable next, IPlayerUpdater repository)
    {
        foreach (var (id, delta) in next.Changes)
        {
            var player = await repository.FindForUpdateAsync(id)
                ?? throw new InvalidOperationException("Player no longer exists.");
            if (player.Balance + delta < 0) throw new InvalidOperationException("Insufficient balance.");
            player.Balance += delta;
        }
        if (next.Changes.Count > 0) await repository.SaveChangesAsync();
        Current = next;
    }
}
