using Content.Shared.EntityConditions;
using Content.Shared.EntityEffects;
using Robust.Shared.Prototypes;
using Robust.Shared.Utility;

namespace Content.Shared.Rituals;

[Prototype]
public sealed partial class RitualPrototype : IPrototype
{
    [IdDataField] public string ID { get; private set; } = default!;

    [DataField]
    public LocId Description;

    [DataField]
    public LocId Name;

    [DataField]
    public EntityCondition[]? TargetConditions;

    [DataField]
    public EntityCondition[]? UserConditions;

    /// <summary>
    /// If true, then the conditions will be checked when the doafter succeeds AND when it starts instead of just when it starts.
    /// </summary>
    [DataField]
    public bool CheckConditionsAfterDoAfter;

    /// <summary>
    /// Length of the ritual's doafter
    /// </summary>
    [DataField]
    public float DoAfterLength;

    /// <summary>
    /// Applied to the targeted entity on success of the doafter
    /// </summary>
    [DataField]
    public EntityEffect[]? TargetEffects;

    /// <summary>
    /// Applied to the user on success of the doafter.
    /// </summary>
    [DataField]
    public EntityEffect[]? UserEffects;

    /// <summary>
    /// Sprite displayed on the radial
    /// </summary>
    [DataField]
    public SpriteSpecifier Icon;
}
