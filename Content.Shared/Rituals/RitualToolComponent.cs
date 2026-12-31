using Robust.Shared.Prototypes;

namespace Content.Shared.Rituals;

/// <summary>
/// Allows the item this is on to spawn a ritual circle with a doafter as a verb, and also shows a radial of possible rituals as a verb on items in the area of the ritual circle
/// </summary>
[RegisterComponent]
public sealed partial class RitualToolComponent : Component
{
    /// <summary>
    /// Ritual circle that is produced. If null, then this item cannot produce a ritual circle.
    /// </summary>
    [DataField]
    public EntProtoId? RitualCircle;

    /// <summary>
    /// Displayed as the verb on the item, when clicking it it begins the ritual circle drawing doafter.
    /// </summary>
    [DataField]
    public LocId RitualCircleVerb;

    /// <summary>
    /// Length of the ritual circle's drawing doafter
    /// </summary>
    [DataField]
    public float RitualCircleDoAfterLength;

    /// <summary>
    /// Rituals this item can do
    /// </summary>
    [DataField, AlwaysPushInheritance]
    public List<ProtoId<RitualPrototype>> Rituals;

    /// <summary>
    /// Verb for doing the ritual itself
    /// </summary>
    [DataField]
    public LocId RitualVerb;
}
