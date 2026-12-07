using Content.Client.UserInterface.Screens;
using Content.Client.UserInterface.Systems.Gameplay;
using Content.Client.UserInterface.Systems.Hotbar.Widgets;
using Robust.Client.UserInterface;
using Robust.Client.UserInterface.Controllers;
using Robust.Client.UserInterface.Controls;

namespace Content.Client._Horizon.ExpeditionHud;

/// <summary>
/// Встраивает интерфейс экспедиции в игровую сцену: кладёт его во вьюпорт текущей раскладки экрана, чтобы он
/// подстраивался под её размер, масштаб UI и положение чата и хотбара.
/// </summary>
public sealed class ExpeditionHudUIController : UIController
{
    private ExpeditionHudControl? _control;

    public override void Initialize()
    {
        base.Initialize();

        var gameplayStateLoad = UIManager.GetUIController<GameplayStateLoadController>();
        gameplayStateLoad.OnScreenLoad += OnScreenLoad;
        gameplayStateLoad.OnScreenUnload += OnScreenUnload;
    }

    private void OnScreenLoad()
    {
        if (UIManager.ActiveScreen?.FindControl<LayoutContainer>("ViewportContainer") is not { } viewport)
            return;

        _control = new ExpeditionHudControl(EntityManager.System<ExpeditionHudSystem>()) { Obstacles = Obstacles };
        viewport.AddChild(_control);
        LayoutContainer.SetAnchorPreset(_control, LayoutContainer.LayoutPreset.Wide);
    }

    private void OnScreenUnload()
    {
        _control?.Orphan();
        _control = null;
    }

    /// <summary>Чат и ряд хотбара, если они лежат поверх сцены, в пикселях относительно интерфейса.</summary>
    private List<UIBox2> Obstacles()
    {
        var list = new List<UIBox2>();
        if (_control == null || UIManager.ActiveScreen is not InGameScreen screen)
            return list;

        Add(screen.ChatBox);
        Add(screen.GetWidget<HotbarGui>()?.FindControl<BoxContainer>("Hotbar"));
        return list;

        void Add(Control? control)
        {
            if (control is not { VisibleInTree: true })
                return;

            var pos = control.GlobalPixelPosition - _control.GlobalPixelPosition;
            list.Add(UIBox2.FromDimensions(pos, control.PixelSize));
        }
    }
}
