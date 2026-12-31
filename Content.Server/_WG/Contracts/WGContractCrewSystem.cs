using System.Linq;
using Content.Server._WG.Companies;
using Robust.Server.Player;
using Robust.Shared.Network;
using Robust.Shared.Player;

namespace Content.Server._WG.Contracts;

/// <summary>
/// WG-PORT(RoundSetup): Wolfgate takes a contract crew from its Crew Setup lobby, which is not ported. Here a crew is the
/// members of one player company who are in the round; a player in no company is a crew of one.
/// </summary>
public sealed partial class WGContractCrewSystem : EntitySystem
{
    [Dependency] private IPlayerManager _players = default!;
    [Dependency] private WGCompanySystem _companies = default!;

    /// <summary>Everyone in a player's crew, them included.</summary>
    public IReadOnlyCollection<NetUserId> CrewMembers(NetUserId user)
    {
        var members = CrewInRound(user).Select(member => member.User).ToList();
        if (!members.Contains(user))
            members.Add(user);

        return members;
    }

    /// <summary>The crew's members in the round, with their bodies; empty outside a crew.</summary>
    public List<(NetUserId User, EntityUid Body)> CrewInRound(NetUserId user)
    {
        var crew = new List<(NetUserId, EntityUid)>();
        if (CompanyOf(user) is not { } company)
            return crew;

        foreach (var session in _players.Sessions)
        {
            if (session.AttachedEntity is { Valid: true } body && !TerminatingOrDeleted(body)
                && !HasComp<Content.Shared.Ghost.GhostComponent>(body) && _companies.CompanyIdOf(session) == company)
                crew.Add((session.UserId, body));
        }

        return crew;
    }

    /// <summary>The crew's name, or null outside a crew.</summary>
    public string? CrewNameOf(NetUserId user)
    {
        return CompanyOf(user) is { } company ? _companies.CompanyIdentity(company)?.Name : null;
    }

    private int? CompanyOf(NetUserId user)
    {
        return _players.TryGetSessionById(user, out var session) ? _companies.CompanyIdOf(session) : null;
    }
}
