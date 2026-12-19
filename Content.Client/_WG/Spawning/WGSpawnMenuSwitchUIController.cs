using System.Linq;
using JetBrains.Annotations;
using Robust.Client.UserInterface;
using Robust.Client.UserInterface.Controllers;
using Robust.Client.UserInterface.Controllers.Implementations;
using Robust.Client.UserInterface.Controls;
using Robust.Client.UserInterface.CustomControls;

namespace Content.Client._WG.Spawning;

/// <summary>
/// StarHorizon: switches between the engine's spawn panel and the categorised one. The engine panel opens first,
/// with an expand button under it; the categorised menu has a collapse button that goes back. The last choice is
/// kept until the client restarts.
/// </summary>
[UsedImplicitly]
public sealed class WGSpawnMenuSwitchUIController : UIController
{
    private const string ExpandButtonName = "WGSpawnExpandButton";

    private bool _expanded;

    private EntitySpawningUIController Engine => UIManager.GetUIController<EntitySpawningUIController>();
    private WolfgateSpawnUIController Categorised => UIManager.GetUIController<WolfgateSpawnUIController>();

    /// <summary>Closes whichever spawn menu is open, or opens the one used last.</summary>
    public void ToggleWindow()
    {
        if (Categorised.IsOpen || FindEngineWindow() is { IsOpen: true })
        {
            CloseWindow();
            return;
        }

        if (_expanded)
            Categorised.OpenCollapsible(Collapse);
        else
            OpenEngine();
    }

    public void CloseWindow()
    {
        Engine.CloseWindow();
        Categorised.CloseWindow();
    }

    private void Expand()
    {
        _expanded = true;
        Engine.CloseWindow();
        Categorised.OpenCollapsible(Collapse);
    }

    private void Collapse()
    {
        _expanded = false;
        Categorised.CloseWindow();
        OpenEngine();
    }

    private void OpenEngine()
    {
        if (FindEngineWindow() is not { IsOpen: true })
            Engine.ToggleWindow();

        if (FindEngineWindow() is { } window)
            AddExpandButton(window);
    }

    // The engine keeps its window private, so it is looked up among the open windows.
    private EntitySpawnWindow? FindEngineWindow()
    {
        return UIManager.WindowRoot.Children.OfType<EntitySpawnWindow>().FirstOrDefault(w => !w.Disposed);
    }

    private void AddExpandButton(EntitySpawnWindow window)
    {
        // The rotation label sits in the window's main column.
        if (window.RotationLabel.Parent is not { } column || column.Children.Any(c => c.Name == ExpandButtonName))
            return;

        var button = new Button
        {
            Name = ExpandButtonName,
            Text = Loc.GetString("wg-spawn-expand"),
        };
        button.OnPressed += _ => Expand();
        column.AddChild(button);
    }
}
