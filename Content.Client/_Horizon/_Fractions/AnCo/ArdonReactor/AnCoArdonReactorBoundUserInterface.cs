using Content.Shared._Horizon._Fractions.AnCo.ArdonReactor;
using JetBrains.Annotations;

namespace Content.Client._Horizon._Fractions.AnCo.ArdonReactor;

[UsedImplicitly]
public sealed class AnCoArdonReactorBoundUserInterface : BoundUserInterface
{
    private AnCoArdonReactorWindow? _window;

    public AnCoArdonReactorBoundUserInterface(EntityUid owner, Enum uiKey) : base(owner, uiKey)
    {
    }

    protected override void Open()
    {
        base.Open();

        _window = new AnCoArdonReactorWindow();
        _window.OnClose += Close;
        _window.OnSlider += (rod, slider, value) => SendMessage(new AnCoReactorSetSliderMessage(rod, slider, value));
        _window.OnStart += () => SendMessage(new AnCoReactorStartMessage());
        _window.OnToggleAuto += () => SendMessage(new AnCoReactorToggleAutoMessage());
        _window.OnEmergency += () => SendMessage(new AnCoReactorEmergencyShutdownMessage());
        _window.OpenCentered();
    }

    protected override void UpdateState(BoundUserInterfaceState state)
    {
        base.UpdateState(state);

        if (state is AnCoArdonReactorBoundUserInterfaceState current)
            _window?.UpdateState(current);
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (!disposing)
            return;

        _window?.Dispose();
        _window = null;
    }
}
