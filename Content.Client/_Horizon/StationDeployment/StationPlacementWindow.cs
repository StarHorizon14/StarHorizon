using Content.Client.UserInterface.Controls;
using Robust.Client.UserInterface;
using Robust.Client.UserInterface.Controls;
using Robust.Shared.Timing;

namespace Content.Client._Horizon.StationDeployment;

/// <summary>
/// The small control window shown while in the placement camera. Closing it leaves the camera.
/// </summary>
public sealed class StationPlacementWindow : FancyWindow
{
    public readonly Label Info = new();
    public readonly Button Confirm;
    public readonly Button Cancel;

    public Action? OnFrame;

    public StationPlacementWindow()
    {
        Title = Loc.GetString("station-placement-window-title");
        MinSize = SetSize = new(380, 170);

        Confirm = new Button { Text = Loc.GetString("station-placement-confirm"), HorizontalExpand = true, Disabled = true };
        Cancel = new Button { Text = Loc.GetString("station-placement-cancel"), HorizontalExpand = true };
        var exit = new Button { Text = Loc.GetString("station-placement-exit"), HorizontalExpand = true };
        exit.OnPressed += _ => Close();

        ContentsContainer.AddChild(new BoxContainer
        {
            Orientation = BoxContainer.LayoutOrientation.Vertical,
            Margin = new Thickness(8),
            Children =
            {
                Info,
                new Control { VerticalExpand = true, MinHeight = 8 },
                new BoxContainer { Children = { Confirm, Cancel, exit } },
            },
        });
    }

    protected override void FrameUpdate(FrameEventArgs args)
    {
        base.FrameUpdate(args);
        OnFrame?.Invoke();
    }
}
