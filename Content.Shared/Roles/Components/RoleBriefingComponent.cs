using Robust.Shared.Audio;
using Robust.Shared.GameStates;

namespace Content.Shared.Roles.Components;

/// <summary>
/// Adds a briefing to the character info menu, does nothing else.
/// </summary>
[RegisterComponent, NetworkedComponent]
public sealed partial class RoleBriefingComponent : BaseMindRoleComponent
{
    [DataField(required: true)]
    public BriefingData Briefing;
}

/// <summary>
/// Contains data used to generate a briefing.
/// </summary>
[DataDefinition]
public partial struct BriefingData(LocId text, SoundSpecifier? sound)
{
    /// <summary>
    /// The text shown
    /// </summary>
    [DataField(required: true)]
    public LocId Text = text;

    /// <summary>
    /// The sound played.
    /// </summary>
    [DataField]
    public SoundSpecifier? Sound = sound;
}
