using Content.Server.Chat.Managers;
using Content.Shared.Antag;
using Content.Shared.Chat;
using Content.Shared.Roles;
using Robust.Server.Audio;
using Robust.Shared.Audio;
using Robust.Shared.Player;

namespace Content.Server.Roles;

public sealed partial class ServerRoleBriefingSystem : RoleBriefingSystem
{
    [Dependency] private IChatManager _chat = default!;
    [Dependency] private AudioSystem _audio = default!;

    public override void SendBriefing(ICommonSession? session, string briefing, SoundSpecifier? sound)
    {
        if (session == null)
            return;

        _audio.PlayGlobal(sound, session);

        if (string.IsNullOrEmpty(briefing))
            return;

        var wrappedMessage = Loc.GetString("chat-manager-server-wrap-message", ("message", briefing));
        _chat.ChatMessageToOne(ChatChannel.Server, briefing, wrappedMessage, default, false, session.Channel);
    }
}
