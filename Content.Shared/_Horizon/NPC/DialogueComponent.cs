using Robust.Shared.Prototypes;
using Robust.Shared.Utility; // Добавить для SpriteSpecifier

namespace Content.Shared._Horizon.NPC
{
    [RegisterComponent]
    public sealed partial class DialogueComponent : Component
    {
        [DataField("dialogueTree")]
        public ProtoId<DialogueTreePrototype> DialogueTree = "DefaultDialogue";

        [DataField("canFollowAfterDialogue")]
        public bool CanFollowAfterDialogue = true;

        [ViewVariables]
        public EntityUid? ConversationPartner;

        [ViewVariables]
        public bool IsInConversation = false;
    }
}
