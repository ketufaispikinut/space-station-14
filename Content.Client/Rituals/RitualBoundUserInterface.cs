using Content.Client.UserInterface.Controls;
using Content.Shared.Rituals;
using JetBrains.Annotations;
using Robust.Shared.Prototypes;
using Robust.Client.UserInterface;

namespace Content.Client.Ritual;

[UsedImplicitly]
public sealed partial class RitualBoundUserInterface : BoundUserInterface
{
    private SimpleRadialMenu? _menu;

    [Dependency] private IPrototypeManager _prototypes = default!;

    public RitualBoundUserInterface(EntityUid owner, Enum uiKey) : base(owner, uiKey)
    {
        IoCManager.InjectDependencies(this);
    }

    protected override void Open()
    {
        base.Open();

        _menu = this.CreateWindow<SimpleRadialMenu>();
        Update();
        _menu.OpenOverMouseScreenPosition();
    }

    public override void Update()
    {
        if (_menu == null)
            return;

        if (!EntMan.TryGetComponent<RitualToolComponent>(Owner, out var creatorEntity))
            return;

        var models = ConvertToButtons(creatorEntity.Rituals);

        _menu.SetButtons(models);
    }

    private IEnumerable<RadialMenuOptionBase> ConvertToButtons(
        IEnumerable<ProtoId<RitualPrototype>> guardians
    )
    {
        var buttons = new List<RadialMenuOptionBase>();
        var dropButtons = new List<RadialMenuOptionBase>();
        var index = 0u;

        foreach (var guardian in guardians)
        {
            index += 1;
            if (!_prototypes.Resolve(guardian, out var proto))
                continue;

            // Options for selecting guardians
            var option = new RadialMenuActionOption<uint>(SendGuardianSelect, index - 1)
            {
                IconSpecifier = RadialMenuIconSpecifier.With(proto.Icon),
                ToolTip = Loc.GetString(proto.Description),
                HoverBackgroundColor = SelectedOptionHoverBackground
            };
            buttons.Add(option);
        }

        return buttons;
    }

    private void SendGuardianSelect(uint index)
    {
        SendPredictedMessage(new GuardianPickedMessage(index));
    }
}
