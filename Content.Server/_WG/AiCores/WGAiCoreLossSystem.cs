using Content.Server._WG.Cyborgs;
using Content.Shared._CorvaxNext.Silicons.Borgs.Components;
using Content.Shared.Actions;
using Content.Server.Radio.Components;

namespace Content.Server._WG.AiCores;

/// <summary>Leaves an AI that is out in a cyborg when its core goes as a plain cyborg.</summary>
public sealed partial class WGAiCoreLossSystem : EntitySystem
{
    [Dependency] private SharedActionsSystem _actions = default!;
    [Dependency] private WGBorgRadioKeysServerSystem _radioKeys = default!;

    /// <summary>Lets go of the cyborg an AI is out in, before the AI's core or brain goes. Its player stays in the cyborg.</summary>
    public void LetGo(EntityUid brain)
    {
        var query = EntityQueryEnumerator<AiRemoteControllerComponent>();
        while (query.MoveNext(out var borg, out var remote))
        {
            if (remote.AiHolder != brain || TerminatingOrDeleted(borg))
                continue;

            remote.AiHolder = null;
            remote.LinkedMind = null;
            RemComp<WGAiRemoteLinkComponent>(borg);
            _radioKeys.RestoreAfterAi(borg);

            // A device with no key holder of its own gets back the channels it had.
            if (remote.PreviouslyTransmitterChannels is { } transmit
                && TryComp<IntrinsicRadioTransmitterComponent>(borg, out var transmitter))
                transmitter.Channels = [.. transmit];

            if (remote.PreviouslyActiveRadioChannels is { } receive
                && TryComp<ActiveRadioComponent>(borg, out var receiver))
                receiver.Channels = [.. receive];

            remote.PreviouslyTransmitterChannels = null;
            remote.PreviouslyActiveRadioChannels = null;

            // Taking control of the device again adds a new one.
            _actions.RemoveAction(borg, remote.BackToAiActionEntity);
            QueueDel(remote.BackToAiActionEntity);
            remote.BackToAiActionEntity = null;
        }
    }
}
