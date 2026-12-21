using Content.Shared.Mind;
using Content.Shared.Roles.Components;
using JetBrains.Annotations;
using Robust.Shared.Audio;
using Robust.Shared.Containers;
using Robust.Shared.Player;
using Robust.Shared.Utility;

namespace Content.Shared.Roles;

public abstract partial class RoleBriefingSystem : EntitySystem
{
    [Dependency] private ISharedPlayerManager _playerMan = default!;

    /// <summary>
    /// Sends a briefing to the owner of the given role.
    /// </summary>
    /// <param name="role">Mind role we are giving the briefing for.</param>
    /// <param name="mind">Mind that this role is attached to.</param>
    [PublicAPI]
    public void SendBriefing(Entity<RoleBriefingComponent> role, Entity<MindComponent?> mind)
    {
        DebugTools.AssertEqual(Transform(role).ParentUid, mind.Owner);
        SendBriefing(mind, Loc.GetString(role.Comp.Briefing.Text), role.Comp.Briefing.Sound);
    }

    /// <inheritdoc cref="SendBriefing(Entity{MindComponent?},string,SoundSpecifier?)"/>
    [PublicAPI]
    public void SendBriefing(Entity<MindComponent?> mind, BriefingData briefing)
    {
        SendBriefing(mind, Loc.GetString(briefing.Text), briefing.Sound);
    }

    /// <summary>
    /// Sends a briefing to this mind.
    /// </summary>
    /// <param name="mind">Mind we are sending the briefing to.</param>
    /// <param name="briefing">Briefing text to display to this mind.</param>
    /// <param name="sound">Optional sound specifier for this briefing, no default value cause you probably should play a sound.</param>
    [PublicAPI]
    public void SendBriefing(Entity<MindComponent?> mind, string briefing, SoundSpecifier? sound)
    {
        if (!Resolve(mind, ref mind.Comp) || !_playerMan.TryGetSessionById(mind.Comp.UserId, out var session))
            return;

        SendBriefing(session, briefing, sound);
    }

    /// <inheritdoc cref="SendBriefing(ICommonSession?,string,SoundSpecifier?)"/>
    [PublicAPI]
    public void SendBriefing(ICommonSession? session, BriefingData briefing)
    {
        SendBriefing(session, briefing.Text, briefing.Sound);
    }

    /// <summary>
    /// Sends a briefing to the given session.
    /// </summary>
    /// <param name="session">Player we are sending this briefing to.</param>
    /// <param name="briefing">Briefing text to display to this mind.</param>
    /// <param name="sound">Optional sound specifier for this briefing, no default value cause you probably should play a sound.</param>
    [PublicAPI]
    public virtual void SendBriefing(ICommonSession? session, string briefing, SoundSpecifier? sound) { }

    [SubscribeLocalEvent]
    private void OnRoleAdded(Entity<RoleBriefingComponent> role, ref EntGotInsertedIntoContainerMessage args)
    {
        SendBriefing(role, args.Container.Owner);
    }

    [SubscribeLocalEvent]
    private void OnGetBriefing(Entity<RoleBriefingComponent> role, ref GetBriefingEvent args)
    {
        args.Append(Loc.GetString(role.Comp.Briefing.Text));
    }
}
