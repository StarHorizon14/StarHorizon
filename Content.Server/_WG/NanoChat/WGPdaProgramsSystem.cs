using Content.Server.CartridgeLoader;
using Content.Shared.CartridgeLoader;
using Content.Shared.PDA;
using Robust.Shared.Prototypes;

namespace Content.Server._WG.NanoChat;

/// <summary>Raised broadcast as a PDA sets up, for other modules to add apps every PDA gets.</summary>
[ByRefEvent]
public readonly record struct WGPdaProgramsEvent(List<EntProtoId> Programs);

/// <summary>
/// StarHorizon: in Wolfgate this lives in the trade market's app (TradeGoods), which is not ported. Adds the apps other
/// modules ask for to every PDA's preinstalled programs just before they install at map init, since most PDA prototypes
/// replace the base list. Last in the list, so a full disk drops them rather than a job program.
/// </summary>
public sealed class WGPdaProgramsSystem : EntitySystem
{
    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<PdaComponent, MapInitEvent>(OnPdaMapInit, before: [typeof(CartridgeLoaderSystem)]);
    }

    private void OnPdaMapInit(Entity<PdaComponent> ent, ref MapInitEvent args)
    {
        if (!TryComp<CartridgeLoaderComponent>(ent, out var loader))
            return;

        var ev = new WGPdaProgramsEvent(new List<EntProtoId>());
        RaiseLocalEvent(ref ev);
        foreach (var program in ev.Programs)
        {
            if (!loader.PreinstalledPrograms.Contains(program))
                loader.PreinstalledPrograms.Add(program);
        }
    }
}
