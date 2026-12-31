// WG-PORT: StomachComponent is shared here, a second one on the client would fail component registration.
#if WG_PORT_CLIENTSTOMACH
namespace Content.Client._Shitmed.Body.Components;
[RegisterComponent]
public sealed partial class StomachComponent : Component { }

#endif
