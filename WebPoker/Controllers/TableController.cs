using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebPoker.RepositoryInterfaces;
using WebPoker.Gameplay;
using Microsoft.EntityFrameworkCore;
using WebPoker.DomainModels.Enums;

namespace WebPoker.Controllers;

[ApiController, Authorize, Route("api/table")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class TableController(TableSession table, IPlayerUpdater players) : ControllerBase
{
    public record Move(string Action, int Version, int Amount = 0);
    [HttpGet] public Task<IActionResult> State() => Visit(null);
    [HttpPost] public Task<IActionResult> Play(Move move) => Visit(move);

    private async Task<IActionResult> Visit(Move? move)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int id)) return Unauthorized();
        if (move != null && string.IsNullOrWhiteSpace(move.Action)) return BadRequest();
        await table.Gate.WaitAsync(HttpContext.RequestAborted);
        try
        {
            var player = await players.FindForUpdateAsync(id);
            if (player == null || player.AccountStatus == AccountStatus.Blocked) return Forbid();
            var next = table.Current.Copy();
            next.Expire();
            if (next.Changes.Count > 0)
            {
                await table.CommitAsync(next, players);
                next = next.Copy();
            }
            var result = next.Visit(id, player.Nickname ?? "Player", move?.Action,
                move?.Amount ?? 0, move?.Version ?? 0, player.Balance);
            await table.CommitAsync(next, players);
            return Ok(result);
        }
        catch (DbUpdateConcurrencyException) { return Conflict(new { error = "Balance changed. Retry your move." }); }
        catch (InvalidOperationException e) { return Conflict(new { error = e.Message }); }
        finally { table.Gate.Release(); }
    }
}
