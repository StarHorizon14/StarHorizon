using Content.Client._WG.Stylesheets; // WOLFGATE(CharacterStudio)
using Robust.Client.ResourceManagement;
using Robust.Client.UserInterface;
using Robust.Shared.IoC;

namespace Content.Client.Stylesheets
{
    public sealed partial class StylesheetManager : IStylesheetManager
    {
        [Dependency] private IUserInterfaceManager _userInterfaceManager = default!;
        [Dependency] private IResourceCache _resourceCache = default!;

        public Stylesheet SheetNano { get; private set; } = default!;
        public Stylesheet SheetSpace { get; private set; } = default!;

        public void Initialize()
        {
            // WOLFGATE(CharacterStudio): its style classes on top of ours
            SheetNano = new StyleWolfgate(_resourceCache, WolfgateSkins.Default).Apply(new StyleNano(_resourceCache).Stylesheet);
            SheetSpace = new StyleSpace(_resourceCache).Stylesheet;

            _userInterfaceManager.Stylesheet = SheetNano;
        }
    }
}
