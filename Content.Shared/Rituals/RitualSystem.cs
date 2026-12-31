using Content.Shared.DoAfter;
using Content.Shared.Verbs;
using Robust.Shared.Map.Components;
using Robust.Shared.Serialization;

namespace Content.Shared.Rituals;

public abstract partial class RitualSystem : EntitySystem
{
    [Dependency] private SharedDoAfterSystem _doAfter = default!;

    [SubscribeLocalEvent]
    private void OnGetVerbs(Entity<RitualToolComponent> ent, ref GetVerbsEvent<Verb> args)
    {
        if (ent.Comp.RitualCircle == null)
            return;

        var user = args.User;

        args.Verbs.Add(new()
        {
            Text = Loc.GetString(ent.Comp.RitualCircleVerb),
            Act = () => DrawRitual(ent, user),
            ClientExclusive = true,
            CloseMenu = true
        });
    }

    private void DrawRitual(Entity<RitualToolComponent> ent, EntityUid user)
    {
        if (TerminatingOrDeleted(ent) || TerminatingOrDeleted(user))
            return;

        _doAfter.TryStartDoAfter(new DoAfterArgs(EntityManager,
            user,
            TimeSpan.FromSeconds(ent.Comp.RitualCircleDoAfterLength),
            new RitualDoAfterEvent(),
            ent.Owner,
            ent.Owner,
            null)
        {
            NeedHand = true,
            BreakOnMove = true,
            BreakOnDamage = true,
            Broadcast = true,
            RequireCanInteract = true
        });
    }

    [SubscribeLocalEvent]
    private void OnDoAfterSuccess(RitualDoAfterEvent args)
    {
        if (!TryComp<RitualToolComponent>(args.Used, out var toolComp))
            return;

        var xform = Transform(args.User);

        // we can't draw in space!
        if (!HasComp<MapGridComponent>(xform.GridUid))
            return;

        SpawnAtPosition(toolComp.RitualCircle, xform.Coordinates);
    }

    [SubscribeLocalEvent]
    private void OnUseRitualTool(Entity<RitualToolComponent> entity, ref GetVerbsEvent<ActivationVerb> args)
    {
        var user = args.User;

        args.Verbs.Add(new()
        {
            Text = Loc.GetString(entity.Comp.RitualVerb),
            Act = () => OpenRitualMenu(entity, user),
            ClientExclusive = true,
            CloseMenu = true
        });
    }
}

[Serializable, NetSerializable]
public sealed partial class RitualDoAfterEvent : SimpleDoAfterEvent;
