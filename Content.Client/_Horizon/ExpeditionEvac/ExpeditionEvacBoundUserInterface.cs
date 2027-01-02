using Content.Shared._Horizon.ExpeditionEvac;
using Robust.Client.UserInterface;

namespace Content.Client._Horizon.ExpeditionEvac;

public sealed class ExpeditionEvacBoundUserInterface(EntityUid owner, Enum uiKey) : BoundUserInterface(owner, uiKey)
{
    [ViewVariables]
    private ExpeditionEvacWindow? _window;

    protected override void Open()
    {
        base.Open();

        _window = this.CreateWindow<ExpeditionEvacWindow>();
        _window.OnRespond += implant => SendMessage(new ExpeditionEvacRespondMessage(implant));
        _window.OnDepart += () => SendMessage(new ExpeditionEvacDepartMessage());
    }

    protected override void UpdateState(BoundUserInterfaceState state)
    {
        base.UpdateState(state);

        if (state is ExpeditionEvacConsoleState evacState)
            _window?.UpdateState(evacState);
    }
}
