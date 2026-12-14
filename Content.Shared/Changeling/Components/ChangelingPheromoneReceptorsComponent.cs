using Content.Shared.Alert;
using Content.Shared.Changeling.Systems;
using Content.Shared.Clothing.Components;
using Content.Shared.Whitelist;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization.TypeSerializers.Implementations.Custom;

namespace Content.Shared.Changeling.Components;

/// <summary>
/// Allows this clothing item to transform along with the changeling so that it looks like whatever the mob we transform into is wearing in that slot.
/// Requires <see cref="ClothingComponent"/> and <see cref="ChameleonClothingComponent"/>.
/// </summary>
[RegisterComponent, NetworkedComponent]
[AutoGenerateComponentState(fieldDeltas: true), AutoGenerateComponentPause]
[Access(typeof(ChangelingPheromoneReceptorsSystem))]
public sealed partial class ChangelingPheromoneReceptorsComponent : Component
{
    /// <summary>
    /// The alert to show.
    /// </summary>
    [DataField]
    public ProtoId<AlertPrototype> Alert;

    /// <summary>
    /// Distances translated to severity of the shown alert.
    /// When within given distance, the alert will be set to a given severity next <see cref="NextRefresh"/>.
    /// </summary>
    [DataField]
    public Dictionary<short, float> Ranges = new()
    {
        { 0, 10 },
        { 1, 25 },
        { 2, 100 }
    };

    /// <summary>
    /// What popups to show the user when clicking the alert.
    /// Based on current alert severity.
    /// </summary>
    [DataField]
    public Dictionary<short, LocId> SeverityPopups = new();

    /// <summary>
    /// Whitelist the entity needs to match to be considered for the alert.
    /// </summary>
    [DataField(required: true)]
    public EntityWhitelist? Whitelist;

    /// <summary>
    /// How often to refresh the alert's severity.
    /// </summary>
    [DataField]
    public TimeSpan RefreshDelay = TimeSpan.FromSeconds(5);

    /// <summary>
    /// Next time we update the alert's severity.
    /// </summary>
    [DataField(customTypeSerializer: typeof(TimeOffsetSerializer))]
    [AutoNetworkedField, AutoPausedField]
    public TimeSpan NextRefresh = TimeSpan.Zero;

    public override bool SendOnlyToOwner => true;
}
