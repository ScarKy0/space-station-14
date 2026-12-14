using System.Linq;
using Content.Shared.Alert;
using Content.Shared.Changeling.Components;
using Content.Shared.Clothing.Components;
using Content.Shared.Clothing.EntitySystems;
using Content.Shared.Inventory;
using Content.Shared.Popups;
using Content.Shared.Whitelist;
using Robust.Shared.Network;
using Robust.Shared.Prototypes;
using Robust.Shared.Timing;

namespace Content.Shared.Changeling.Systems;

public sealed partial class ChangelingPheromoneReceptorsSystem : EntitySystem
{
    [Dependency] private IGameTiming _timing = default!;
    [Dependency] private AlertsSystem _alerts = default!;
    [Dependency] private EntityLookupSystem _lookup = default!;
    [Dependency] private EntityWhitelistSystem _whitelist = default!;
    [Dependency] private SharedTransformSystem _transform = default!;
    [Dependency] private SharedPopupSystem _popup = default!;

    [SubscribeLocalEvent]
    private void OnMapInit(Entity<ChangelingPheromoneReceptorsComponent> ent, ref MapInitEvent args)
    {
        _alerts.ShowAlert(ent.Owner, ent.Comp.Alert, GetSeverity(ent));

        ent.Comp.NextRefresh = _timing.CurTime + ent.Comp.RefreshDelay;
        DirtyField(ent, ent.Comp, nameof(ChangelingPheromoneReceptorsComponent.NextRefresh));
    }

    [SubscribeLocalEvent]
    private void OnMapInit(Entity<ChangelingPheromoneReceptorsComponent> ent, ref ComponentShutdown args)
    {
        _alerts.ClearAlert(ent.Owner, ent.Comp.Alert);
    }

    [SubscribeLocalEvent]
    private void OnAlertClick(Entity<ChangelingPheromoneReceptorsComponent> ent, ref ShowDistanceAlertPopupEvent args)
    {
        if (ent.Comp.SeverityPopups.Count == 0)
            return;

        var sev = GetSeverity(ent);
        var locId = ent.Comp.SeverityPopups[sev];

        _popup.PopupEntity(Loc.GetString(locId), ent, ent, PopupType.MediumCaution);
    }

    private short GetSeverity(Entity<ChangelingPheromoneReceptorsComponent> ent)
    {
        var highestSev = ent.Comp.Ranges.Keys.Last();

        if (!TryComp<TransformComponent>(ent, out var transformComp))
            return highestSev;

        var worldPos = _transform.GetWorldPosition(transformComp);

        foreach (var severity in ent.Comp.Ranges)
        {
            foreach (var uid in _lookup.GetEntitiesInRange(transformComp.MapID, worldPos, severity.Value))
            {
                if (uid == ent.Owner)
                    continue;

                if (_whitelist.IsWhitelistFail(ent.Comp.Whitelist, uid))
                    continue;

                // Return the first, hopefully closest.
                return severity.Key;
            }
        }

        return highestSev;
    }

    public override void Update(float delta)
    {
        base.Update(delta);
        var time = _timing.CurTime;

        var query = EntityQueryEnumerator<ChangelingPheromoneReceptorsComponent>();
        while (query.MoveNext(out var uid, out var receptors))
        {
            if (receptors.NextRefresh > time)
                continue;

            receptors.NextRefresh += receptors.RefreshDelay;
            DirtyField(uid, receptors, nameof(ChangelingPheromoneReceptorsComponent.NextRefresh));

            _alerts.UpdateAlert(uid, receptors.Alert, severity: GetSeverity((uid, receptors)));
        }
    }
}

/// <summary>
/// Event raised to toggle the <see cref="ChangelingFleshClothingComponent"/>.
/// </summary>
public sealed partial class ShowDistanceAlertPopupEvent : BaseAlertEvent;
