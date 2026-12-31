using Content.Server.Body.Systems;

namespace Content.Server.Body.Components
{
    [RegisterComponent, Access(typeof(BrainSystem))]
    public sealed partial class BrainComponent : Component
    {
        /// <summary>
        ///     Shitmed Change: whether this brain currently holds the mind of its body.
        /// </summary>
        [DataField]
        public bool Active = true;
    }
}
