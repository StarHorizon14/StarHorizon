using Content.Shared.CCVar;
using Robust.Shared.Configuration;
using Robust.Client.Audio;
using Robust.Client.UserInterface.Controls;
using Robust.Shared.Audio;
using Robust.Shared.Audio.Systems;
using Robust.Shared.Player;
using Robust.Shared.Random;
using Robust.Shared.Timing;

namespace Content.Client._WG.CombatConsole;

/// <summary>Plays local mechanical control cues through the player's normal audio mixer.</summary>
public sealed partial class WGConsoleAudio : EntitySystem
{
    [Dependency] private AudioSystem _audio = default!;
    [Dependency] private IGameTiming _timing = default!;
    [Dependency] private IConfigurationManager _configuration = default!;
    [Dependency] private IRobustRandom _random = default!; // StarHorizon
    private TimeSpan _nextDetent; // StarHorizon
    private TimeSpan _nextWarning;
    private readonly WGDetentThrottle _bearing = new();

    /// <summary>Sounds only explicit user presses, never replicated switch-state updates.</summary>
    public static void Press(BaseButton.ButtonEventArgs args)
    {
        var button = args.Button;
        var cue = button.ToggleMode && button.Group == null ?
            button.Pressed ? "switch_on" : "switch_off" : "key";
        IoCManager.Resolve<IEntityManager>().System<WGConsoleAudio>().Play(cue);
    }

    // StarHorizon START: sliders click as they move, like the volume knob of the ANCO console site
    private static readonly TimeSpan DetentGap = TimeSpan.FromMilliseconds(45);

    /// <summary>Clicks along while the player grabs or drags the slider; safe to call again on the same slider.</summary>
    public static void Watch(Slider slider)
    {
        slider.OnGrabbed -= Detent;
        slider.OnGrabbed += Detent;
        slider.OnValueChanged -= Moved;
        slider.OnValueChanged += Moved;
    }

    private static void Moved(Robust.Client.UserInterface.Controls.Range range)
    {
        // Values set by the server or a number box stay silent.
        if (range is Slider { Grabbed: true } slider)
            Detent(slider);
    }

    private static void Detent(Slider slider) => IoCManager.Resolve<IEntityManager>().System<WGConsoleAudio>().Tick();

    private void Tick()
    {
        if (_timing.RealTime < _nextDetent)
            return;
        _nextDetent = _timing.RealTime + DetentGap;
        Play($"/Audio/_Horizon/Interface/Console/knob_tick{_random.Next(1, 5)}.ogg", -8f);
    }
    // StarHorizon END

    /// <summary>Plays short rotary detents without overlapping during continuous bearing drags.</summary>
    public void TurnBearing()
    {
        if (_bearing.TryPlay(_timing.RealTime))
            Play("bearing");
    }

    /// <summary>Announces a new missile lock with a shared cooldown across console windows.</summary>
    public void Warn()
    {
        if (_timing.CurTime < _nextWarning)
            return;
        _nextWarning = _timing.CurTime + TimeSpan.FromSeconds(4);
        Play("warning");
    }

    private void Play(string cue) => Play($"/Audio/_WG/CombatConsole/Retro/{cue}.ogg", -12f);

    private void Play(string path, float volume) // StarHorizon: any cue file
    {
        var gain = _configuration.GetCVar(CCVars.InterfaceVolume);
        if (gain <= 0)
            return;
        _audio.PlayGlobal(new ResolvedPathSpecifier(path), Filter.Local(), false,
            AudioParams.Default.WithVolume(volume + SharedAudioSystem.GainToVolume(gain)));
    }
}

/// <summary>Announces new visible threats once, without repeating on telemetry refreshes.</summary>
public sealed class WGThreatAnnunciator
{
    private bool _incoming;

    /// <summary>Tracks threat edges even while the console is hidden.</summary>
    public bool Update(int threats, bool visible)
    {
        var incoming = threats > 0;
        var announce = incoming && !_incoming && visible;
        _incoming = incoming;
        return announce;
    }
}
