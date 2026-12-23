using Yatmi.Enum;

namespace Yatmi.Tests.SimulatedTests;

public class OnChatMessage : TestBase
{
    [Test]
    public async Task OnChatMessage_Normal_First_Me()
    {
        var flag = new Flag();

        _client.OnChatMessage += (s, e) =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(e.Username, Is.EqualTo(DUMMY_USERNAME), "Username");
                Assert.That(e.Channel, Is.EqualTo(DUMMY_CHANNEL), "Channel");
                Assert.That(e.UserID, Is.EqualTo(DUMMY_USER_ID), "UserID");
                Assert.That(e.Message, Is.EqualTo("Hello World!"), "Message");

                Assert.That(e.IsVip, Is.False, "IsVip");
                Assert.That(e.IsSubscriber, Is.False, "IsSubscriber");
                Assert.That(e.IsFounder, Is.False, "IsFounder");
                Assert.That(e.IsModerator, Is.False, "IsModerator");
                Assert.That(e.IsBroadcaster, Is.False, "IsBroadcaster");
                Assert.That(e.IsFirstMessage, Is.True, "IsFirstMessage");
                Assert.That(e.IsMe, Is.True, "IsMe");
                Assert.That(e.MessageType, Is.EqualTo(MessageTypes.Normal), "MessageType");

                Assert.That(e.PaidChat, Is.Null, "PaidChat");
                Assert.That(e.ReplyThread, Is.Null, "ReplyThread");
            }

            flag.Set();
        };

        await _client.SimulateMessagesAsync(
            "@badge-info=;badges=;color=#121212;" +
            $"display-name={DUMMY_USERNAME};emotes=;first-msg=1;flags=;id={NewGuid};mod=0;" +
            $"room-id=00000000;subscriber=1;tmi-sent-ts=1656969696969;turbo=0;user-id={DUMMY_USER_ID};" +
            $"user-type= :{DUMMY_USERNAME}!{DUMMY_USERNAME}@{DUMMY_USERNAME}.tmi.twitch.tv {KnownCommands.PRIVMSG} #{DUMMY_CHANNEL} :\u0001ACTION Hello World!\u0001"
        );

        Assert.That(flag.Wait(), Is.True, "Event was not raised!");
    }

    [Test]
    [TestCase(KnownMessageIds.HIGHLIGHTED_MESSAGE, MessageTypes.Highlight)]
    [TestCase(KnownMessageIds.ANNOUNCEMENT, MessageTypes.Announcement)]
    [TestCase(KnownMessageIds.USER_INTRO, MessageTypes.UserIntroduction)]
    [TestCase(KnownMessageIds.GIGANTIFIED_EMOTE_MESSAGE, MessageTypes.GigantifiedEmote)]
    [TestCase(KnownMessageIds.ANIMATED_MESSAGE, MessageTypes.Animated)]
    [TestCase("", MessageTypes.CustomReward)]
    public async Task OnChatMessage_MessageTypes(string messageID, MessageTypes expectedType)
    {
        var flag = new Flag();

        _client.OnChatMessage += (s, e) =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(e.Username, Is.EqualTo(DUMMY_USERNAME), "Username");
                Assert.That(e.Channel, Is.EqualTo(DUMMY_CHANNEL), "Channel");
                Assert.That(e.UserID, Is.EqualTo(DUMMY_USER_ID), "UserID");
                Assert.That(e.Message, Is.EqualTo("Hello World!"), "Message");

                Assert.That(e.IsVip, Is.False, "IsVip");
                Assert.That(e.IsSubscriber, Is.False, "IsSubscriber");
                Assert.That(e.IsFounder, Is.False, "IsFounder");
                Assert.That(e.IsModerator, Is.False, "IsModerator");
                Assert.That(e.IsBroadcaster, Is.False, "IsBroadcaster");
                Assert.That(e.IsFirstMessage, Is.False, "IsFirstMessage");
                Assert.That(e.IsMe, Is.False, "IsMe");
                Assert.That(e.MessageType, Is.EqualTo(expectedType), "MessageType");
            }

            flag.Set();
        };

        await _client.SimulateMessagesAsync(
            "@badge-info=;badges=;color=#121212;" +
            $"display-name={DUMMY_USERNAME};emotes=;first-msg=0;flags=;id={NewGuid};msg-id={messageID};mod=0;" + (messageID?.Length == 0 ? "custom-reward-id=1234;" : "") +
            $"room-id=00000000;subscriber=1;tmi-sent-ts=1656969696969;turbo=0;user-id={DUMMY_USER_ID};" +
            $"user-type= :{DUMMY_USERNAME}!{DUMMY_USERNAME}@{DUMMY_USERNAME}.tmi.twitch.tv {KnownCommands.PRIVMSG} #{DUMMY_CHANNEL} :Hello World!"
        );

        Assert.That(flag.Wait(), Is.True, "Event was not raised!");
    }

    [Test]
    public async Task OnChatMessage_VIP_Sub()
    {
        var flag = new Flag();

        _client.OnChatMessage += (s, e) =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(e.Username, Is.EqualTo(DUMMY_USERNAME), "Username");
                Assert.That(e.Channel, Is.EqualTo(DUMMY_CHANNEL), "Channel");
                Assert.That(e.UserID, Is.EqualTo(DUMMY_USER_ID), "UserID");
                Assert.That(e.Message, Is.EqualTo("Hello World!"), "Message");

                Assert.That(e.IsVip, Is.True, "IsVip");
                Assert.That(e.IsSubscriber, Is.True, "IsSubscriber");
                Assert.That(e.IsFounder, Is.False, "IsFounder");
                Assert.That(e.IsModerator, Is.False, "IsModerator");
                Assert.That(e.IsBroadcaster, Is.False, "IsBroadcaster");
                Assert.That(e.IsFirstMessage, Is.False, "IsFirstMessage");
                Assert.That(e.IsMe, Is.False, "IsMe");
            }

            flag.Set();
        };

        await _client.SimulateMessagesAsync(
            "@badge-info=subscriber/1;badges=vip/1,subscriber/1;color=#121212;" +
            $"display-name={DUMMY_USERNAME};emotes=;first-msg=0;flags=;id={NewGuid};mod=0;" +
            $"room-id=00000000;subscriber=1;tmi-sent-ts=1656969696969;turbo=0;user-id={DUMMY_USER_ID};" +
            $"user-type= :{DUMMY_USERNAME}!{DUMMY_USERNAME}@{DUMMY_USERNAME}.tmi.twitch.tv {KnownCommands.PRIVMSG} #{DUMMY_CHANNEL} :Hello World!"
        );

        Assert.That(flag.Wait(), Is.True, "Event was not raised!");
    }

    [Test]
    public async Task OnChatMessage_PaidMessage()
    {
        var flag = new Flag();

        _client.OnChatMessage += (s, e) =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(e.Username, Is.EqualTo(DUMMY_USERNAME), "Username");
                Assert.That(e.Channel, Is.EqualTo(DUMMY_CHANNEL), "Channel");
                Assert.That(e.UserID, Is.EqualTo(DUMMY_USER_ID), "UserID");
                Assert.That(e.Message, Is.EqualTo("Hello World!"), "Message");

                Assert.That(e.IsVip, Is.False, "IsVip");
                Assert.That(e.IsSubscriber, Is.True, "IsSubscriber");
                Assert.That(e.IsFounder, Is.False, "IsFounder");
                Assert.That(e.IsModerator, Is.False, "IsModerator");
                Assert.That(e.IsBroadcaster, Is.False, "IsBroadcaster");
                Assert.That(e.IsFirstMessage, Is.False, "IsFirstMessage");
                Assert.That(e.IsMe, Is.False, "IsMe");

                Assert.That(e.PaidChat, Is.Not.Null, "PaidChat");
                Assert.That(e.PaidChat.Amount, Is.EqualTo(10), "PaidChat.Amount");
                Assert.That(e.PaidChat.CanonicalAmount, Is.EqualTo(10), "PaidChat.CanonicalAmount");
                Assert.That(e.PaidChat.Exponent, Is.EqualTo(2), "PaidChat.Exponent");
                Assert.That(e.PaidChat.IsPaidSystemMessage, Is.False, "PaidChat.IsPaidSystemMessage");
                Assert.That(e.PaidChat.Level, Is.EqualTo("ONE"), "PaidChat.Level");
            }

            flag.Set();
        };

        await _client.SimulateMessagesAsync(
            "@badge-info=subscriber/1;badges=subscriber/1;color=#121212;" +
            $"display-name={DUMMY_USERNAME};emotes=;first-msg=0;flags=;id={NewGuid};mod=0;" +
            "pinned-chat-paid-amount=1000;pinned-chat-paid-canonical-amount=1000;pinned-chat-paid-currency=USD;pinned-chat-paid-exponent=2;pinned-chat-paid-is-system-message=0;pinned-chat-paid-level=ONE;" +
            $"room-id=00000000;subscriber=1;tmi-sent-ts=1656969696969;turbo=0;user-id={DUMMY_USER_ID};" +
            $"user-type= :{DUMMY_USERNAME}!{DUMMY_USERNAME}@{DUMMY_USERNAME}.tmi.twitch.tv {KnownCommands.PRIVMSG} #{DUMMY_CHANNEL} :Hello World!"
        );

        Assert.That(flag.Wait(), Is.True, "Event was not raised!");
    }

    [Test]
    public async Task OnChatMessage_VIP_Founder()
    {
        var flag = new Flag();

        _client.OnChatMessage += (s, e) =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(e.Username, Is.EqualTo(DUMMY_USERNAME), "Username");
                Assert.That(e.Channel, Is.EqualTo(DUMMY_CHANNEL), "Channel");
                Assert.That(e.UserID, Is.EqualTo(DUMMY_USER_ID), "UserID");
                Assert.That(e.Message, Is.EqualTo("Hello World!"), "Message");

                Assert.That(e.IsVip, Is.True, "IsVip");
                Assert.That(e.IsSubscriber, Is.False, "IsSubscriber");
                Assert.That(e.IsFounder, Is.True, "IsFounder");
                Assert.That(e.IsModerator, Is.False, "IsModerator");
                Assert.That(e.IsBroadcaster, Is.False, "IsBroadcaster");
                Assert.That(e.IsFirstMessage, Is.False, "IsFirstMessage");
                Assert.That(e.IsMe, Is.False, "IsMe");
            }

            flag.Set();
        };

        await _client.SimulateMessagesAsync(
            "@badge-info=founder/1;badges=vip/1,founder/0;color=#121212;" +
            $"display-name={DUMMY_USERNAME};emotes=;first-msg=0;flags=;id={NewGuid};mod=0;" +
            $"room-id=00000000;subscriber=1;tmi-sent-ts=1656969696969;turbo=0;user-id={DUMMY_USER_ID};" +
            $"user-type= :{DUMMY_USERNAME}!{DUMMY_USERNAME}@{DUMMY_USERNAME}.tmi.twitch.tv {KnownCommands.PRIVMSG} #{DUMMY_CHANNEL} :Hello World!"
        );

        Assert.That(flag.Wait(), Is.True, "Event was not raised!");
    }

    [Test]
    public async Task OnChatMessage_Mod_Sub()
    {
        var flag = new Flag();

        _client.OnChatMessage += (s, e) =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(e.Username, Is.EqualTo(DUMMY_USERNAME), "Username");
                Assert.That(e.Channel, Is.EqualTo(DUMMY_CHANNEL), "Channel");
                Assert.That(e.UserID, Is.EqualTo(DUMMY_USER_ID), "UserID");
                Assert.That(e.Message, Is.EqualTo("Hello World!"), "Message");

                Assert.That(e.IsVip, Is.False, "IsVip");
                Assert.That(e.IsSubscriber, Is.True, "IsSubscriber");
                Assert.That(e.IsFounder, Is.False, "IsFounder");
                Assert.That(e.IsModerator, Is.True, "IsModerator");
                Assert.That(e.IsBroadcaster, Is.False, "IsBroadcaster");
                Assert.That(e.IsFirstMessage, Is.False, "IsFirstMessage");
                Assert.That(e.IsMe, Is.False, "IsMe");
            }

            flag.Set();
        };

        await _client.SimulateMessagesAsync(
            "@badge-info=subscriber/1;badges=moderator/1,subscriber/1;color=#121212;" +
            $"display-name={DUMMY_USERNAME};emotes=;first-msg=0;flags=;id={NewGuid};mod=1;" +
            $"room-id=00000000;subscriber=1;tmi-sent-ts=1656969696969;turbo=0;user-id={DUMMY_USER_ID};" +
            $"user-type=mod :{DUMMY_USERNAME}!{DUMMY_USERNAME}@{DUMMY_USERNAME}.tmi.twitch.tv {KnownCommands.PRIVMSG} #{DUMMY_CHANNEL} :Hello World!"
        );

        Assert.That(flag.Wait(), Is.True, "Event was not raised!");
    }

    [Test]
    public async Task OnChatMessage_Mod_Founder()
    {
        var flag = new Flag();

        _client.OnChatMessage += (s, e) =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(e.Username, Is.EqualTo(DUMMY_USERNAME), "Username");
                Assert.That(e.Channel, Is.EqualTo(DUMMY_CHANNEL), "Channel");
                Assert.That(e.UserID, Is.EqualTo(DUMMY_USER_ID), "UserID");
                Assert.That(e.Message, Is.EqualTo("Hello World!"), "Message");

                Assert.That(e.IsVip, Is.False, "IsVip");
                Assert.That(e.IsSubscriber, Is.False, "IsSubscriber");
                Assert.That(e.IsFounder, Is.True, "IsFounder");
                Assert.That(e.IsModerator, Is.True, "IsModerator");
                Assert.That(e.IsBroadcaster, Is.False, "IsBroadcaster");
                Assert.That(e.IsFirstMessage, Is.False, "IsFirstMessage");
                Assert.That(e.IsMe, Is.False, "IsMe");
            }

            flag.Set();
        };

        await _client.SimulateMessagesAsync(
            "@badge-info=founder/1;badges=moderator/1,founder/0;color=#121212;" +
            $"display-name={DUMMY_USERNAME};emotes=;first-msg=0;flags=;id={NewGuid};mod=1;" +
            $"room-id=00000000;subscriber=1;tmi-sent-ts=1656969696969;turbo=0;user-id={DUMMY_USER_ID};" +
            $"user-type=mod :{DUMMY_USERNAME}!{DUMMY_USERNAME}@{DUMMY_USERNAME}.tmi.twitch.tv {KnownCommands.PRIVMSG} #{DUMMY_CHANNEL} :Hello World!"
        );

        Assert.That(flag.Wait(), Is.True, "Event was not raised!");
    }

    [Test]
    public async Task OnChatMessage_Broadcaster()
    {
        var flag = new Flag();

        _client.OnChatMessage += (s, e) =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(e.Username, Is.EqualTo(DUMMY_USERNAME), "Username");
                Assert.That(e.Channel, Is.EqualTo(DUMMY_CHANNEL), "Channel");
                Assert.That(e.UserID, Is.EqualTo(DUMMY_USER_ID), "UserID");
                Assert.That(e.Message, Is.EqualTo("Hello World!"), "Message");

                Assert.That(e.IsVip, Is.False, "IsVip");
                Assert.That(e.IsSubscriber, Is.True, "IsSubscriber");
                Assert.That(e.IsFounder, Is.False, "IsFounder");
                Assert.That(e.IsModerator, Is.False, "IsModerator");
                Assert.That(e.IsBroadcaster, Is.True, "IsBroadcaster");
                Assert.That(e.IsFirstMessage, Is.False, "IsFirstMessage");
                Assert.That(e.IsMe, Is.False, "IsMe");
            }

            flag.Set();
        };

        await _client.SimulateMessagesAsync(
            "@badge-info=founder/1;badges=broadcaster/1,subscriber/1;color=#121212;" +
            $"display-name={DUMMY_USERNAME};emotes=;first-msg=0;flags=;id={NewGuid};mod=0;" +
            $"room-id=00000000;subscriber=1;tmi-sent-ts=1656969696969;turbo=0;user-id={DUMMY_USER_ID};" +
            $"user-type= :{DUMMY_USERNAME}!{DUMMY_USERNAME}@{DUMMY_USERNAME}.tmi.twitch.tv {KnownCommands.PRIVMSG} #{DUMMY_CHANNEL} :Hello World!"
        );

        Assert.That(flag.Wait(), Is.True, "Event was not raised!");
    }

    [Test]
    public async Task OnChatMessage_Staff()
    {
        var flag = new Flag();

        _client.OnChatMessage += (s, e) =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(e.Username, Is.EqualTo(DUMMY_USERNAME), "Username");
                Assert.That(e.Channel, Is.EqualTo(DUMMY_CHANNEL), "Channel");
                Assert.That(e.UserID, Is.EqualTo(DUMMY_USER_ID), "UserID");
                Assert.That(e.Message, Is.EqualTo("Hello World!"), "Message");

                Assert.That(e.IsStaff, Is.True, "IsStaff");
                Assert.That(e.IsVip, Is.False, "IsVip");
                Assert.That(e.IsSubscriber, Is.False, "IsSubscriber");
                Assert.That(e.IsFounder, Is.False, "IsFounder");
                Assert.That(e.IsModerator, Is.False, "IsModerator");
                Assert.That(e.IsBroadcaster, Is.False, "IsBroadcaster");
                Assert.That(e.IsFirstMessage, Is.False, "IsFirstMessage");
                Assert.That(e.IsMe, Is.False, "IsMe");
            }

            flag.Set();
        };

        await _client.SimulateMessagesAsync(
            "@badge-info=subscriber/1;badges=staff/1;color=#121212;" +
            $"display-name={DUMMY_USERNAME};emotes=;first-msg=0;flags=;id={NewGuid};mod=0;" +
            $"room-id=00000000;subscriber=0;tmi-sent-ts=1656969696969;turbo=0;user-id={DUMMY_USER_ID};" +
            $"user-type= :{DUMMY_USERNAME}!{DUMMY_USERNAME}@{DUMMY_USERNAME}.tmi.twitch.tv {KnownCommands.PRIVMSG} #{DUMMY_CHANNEL} :Hello World!"
        );

        Assert.That(flag.Wait(), Is.True, "Event was not raised!");
    }

    [Test]
    public async Task OnChatMessage_EmoteParse_Yes()
    {
        var flag = new Flag(4);

        var counter = 0;
        var expected = new[]{
            "Hello <img alt=\"HeyGuys\" src=\"https://static-cdn.jtvnw.net/emoticons/v2/30259/default/dark/1.0\" />",
            "Hello <img alt=\"HeyGuys\" src=\"https://static-cdn.jtvnw.net/emoticons/v2/30259/default/dark/1.0\" /> !",
            "<img alt=\"HeyGuys\" src=\"https://static-cdn.jtvnw.net/emoticons/v2/30259/default/dark/1.0\" /> Hello!",
            "<img alt=\"HeyGuys\" src=\"https://static-cdn.jtvnw.net/emoticons/v2/30259/default/dark/1.0\" />"
        };

        _client.OnChatMessage += (s, e) =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(e.Channel, Is.EqualTo(DUMMY_CHANNEL), "Channel");
                Assert.That(e.Username, Is.EqualTo(DUMMY_USERNAME), "Username");
                Assert.That(e.UserID, Is.EqualTo(DUMMY_USER_ID), "UserID");

                Assert.That(e.Emotes.RenderMessageAsHtml(e.Message), Is.EqualTo(expected[counter++]), "HTML");
            }

            flag.Set();
        };

        _client.ParseEmotesInMessages = true;

        await _client.SimulateMessagesAsync(
            $"@badge-info=;badges=;client-nonce=00000000000000000000000000000000;color=;display-name={DUMMY_USERNAME};emotes=30259:6-12;first-msg=0;flags=;id={NewGuid};mod=0;returning-chatter=0;room-id=00000000;subscriber=0;tmi-sent-ts=1666969696969;turbo=0;user-id={DUMMY_USER_ID};user-type= :{DUMMY_USERNAME}!{DUMMY_USERNAME}@{DUMMY_USERNAME}.tmi.twitch.tv {KnownCommands.PRIVMSG} #{DUMMY_CHANNEL} :Hello HeyGuys",
            $"@badge-info=;badges=;client-nonce=00000000000000000000000000000000;color=;display-name={DUMMY_USERNAME};emotes=30259:6-12;first-msg=0;flags=;id={NewGuid};mod=0;returning-chatter=0;room-id=00000000;subscriber=0;tmi-sent-ts=1666969696969;turbo=0;user-id={DUMMY_USER_ID};user-type= :{DUMMY_USERNAME}!{DUMMY_USERNAME}@{DUMMY_USERNAME}.tmi.twitch.tv {KnownCommands.PRIVMSG} #{DUMMY_CHANNEL} :Hello HeyGuys !",
            $"@badge-info=;badges=;client-nonce=00000000000000000000000000000000;color=;display-name={DUMMY_USERNAME};emotes=30259:0-6;first-msg=0;flags=;id={NewGuid};mod=0;returning-chatter=0;room-id=00000000;subscriber=0;tmi-sent-ts=1666969696969;turbo=0;user-id={DUMMY_USER_ID};user-type= :{DUMMY_USERNAME}!{DUMMY_USERNAME}@{DUMMY_USERNAME}.tmi.twitch.tv {KnownCommands.PRIVMSG} #{DUMMY_CHANNEL} :HeyGuys Hello!",
            $"@badge-info=;badges=;client-nonce=00000000000000000000000000000000;color=;display-name={DUMMY_USERNAME};emote-only=1;emotes=30259:0-6;first-msg=0;flags=;id={NewGuid};mod=0;returning-chatter=0;room-id=00000000;subscriber=0;tmi-sent-ts=1666969696969;turbo=0;user-id={DUMMY_USER_ID};user-type= :{DUMMY_USERNAME}!{DUMMY_USERNAME}@{DUMMY_USERNAME}.tmi.twitch.tv {KnownCommands.PRIVMSG} #{DUMMY_CHANNEL} :HeyGuys"
        );

        Assert.That(flag.Wait(), Is.True, "Event was not raised!");
    }

    [Test]
    public async Task OnChatMessage_EmoteParse_No()
    {
        var flag = new Flag(4);

        var counter = 0;
        var expected = new[]{
            "Hello HeyGuys",
            "Hello HeyGuys !",
            "HeyGuys Hello!",
            "HeyGuys"
        };

        _client.OnChatMessage += (s, e) =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(e.Channel, Is.EqualTo(DUMMY_CHANNEL), "Channel");
                Assert.That(e.Username, Is.EqualTo(DUMMY_USERNAME), "Username");
                Assert.That(e.UserID, Is.EqualTo(DUMMY_USER_ID), "UserID");

                Assert.That(e.Emotes.RenderMessageAsHtml(e.Message), Is.EqualTo(expected[counter++]), "HTML");
            }

            flag.Set();
        };

        await _client.SimulateMessagesAsync(
            $"@badge-info=;badges=;client-nonce=00000000000000000000000000000000;color=;display-name={DUMMY_USERNAME};emotes=30259:6-12;first-msg=0;flags=;id={NewGuid};mod=0;returning-chatter=0;room-id=00000000;subscriber=0;tmi-sent-ts=1666969696969;turbo=0;user-id={DUMMY_USER_ID};user-type= :{DUMMY_USERNAME}!{DUMMY_USERNAME}@{DUMMY_USERNAME}.tmi.twitch.tv {KnownCommands.PRIVMSG} #{DUMMY_CHANNEL} :Hello HeyGuys",
            $"@badge-info=;badges=;client-nonce=00000000000000000000000000000000;color=;display-name={DUMMY_USERNAME};emotes=30259:6-12;first-msg=0;flags=;id={NewGuid};mod=0;returning-chatter=0;room-id=00000000;subscriber=0;tmi-sent-ts=1666969696969;turbo=0;user-id={DUMMY_USER_ID};user-type= :{DUMMY_USERNAME}!{DUMMY_USERNAME}@{DUMMY_USERNAME}.tmi.twitch.tv {KnownCommands.PRIVMSG} #{DUMMY_CHANNEL} :Hello HeyGuys !",
            $"@badge-info=;badges=;client-nonce=00000000000000000000000000000000;color=;display-name={DUMMY_USERNAME};emotes=30259:0-6;first-msg=0;flags=;id={NewGuid};mod=0;returning-chatter=0;room-id=00000000;subscriber=0;tmi-sent-ts=1666969696969;turbo=0;user-id={DUMMY_USER_ID};user-type= :{DUMMY_USERNAME}!{DUMMY_USERNAME}@{DUMMY_USERNAME}.tmi.twitch.tv {KnownCommands.PRIVMSG} #{DUMMY_CHANNEL} :HeyGuys Hello!",
            $"@badge-info=;badges=;client-nonce=00000000000000000000000000000000;color=;display-name={DUMMY_USERNAME};emote-only=1;emotes=30259:0-6;first-msg=0;flags=;id={NewGuid};mod=0;returning-chatter=0;room-id=00000000;subscriber=0;tmi-sent-ts=1666969696969;turbo=0;user-id={DUMMY_USER_ID};user-type= :{DUMMY_USERNAME}!{DUMMY_USERNAME}@{DUMMY_USERNAME}.tmi.twitch.tv {KnownCommands.PRIVMSG} #{DUMMY_CHANNEL} :HeyGuys"
        );

        Assert.That(flag.Wait(), Is.True, "Event was not raised!");
    }

    [Test]
    [TestCase(100)]
    [TestCase(1000)]
    [TestCase(10000)]
    [TestCase(100000)]
    public async Task OnChatMessage_Cheer(int cheer)
    {
        var flag = new Flag(2);

        _client.OnChatMessage += (s, e) =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(e.Channel, Is.EqualTo(DUMMY_CHANNEL), "Channel");
                Assert.That(e.Username, Is.EqualTo(DUMMY_USERNAME), "Username");
                Assert.That(e.UserID, Is.EqualTo(DUMMY_USER_ID), "UserID");
                Assert.That(e.Message, Is.EqualTo($"Cheer{cheer} Hello World!"), "Message");

                Assert.That(e.IsVip, Is.False, "IsVip");
                Assert.That(e.IsSubscriber, Is.False, "IsSubscriber");
                Assert.That(e.IsFounder, Is.False, "IsFounder");
                Assert.That(e.IsModerator, Is.False, "IsModerator");
                Assert.That(e.IsBroadcaster, Is.False, "IsBroadcaster");
                Assert.That(e.IsFirstMessage, Is.False, "IsFirstMessage");
                Assert.That(e.IsMe, Is.False, "IsMe");
                Assert.That(e.Bits, Is.EqualTo(cheer), "Bits");
            }

            flag.Set();
        };

        _client.OnBitsChatMessage += (s, e) =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(e.Channel, Is.EqualTo(DUMMY_CHANNEL), "Channel");
                Assert.That(e.Username, Is.EqualTo(DUMMY_USERNAME), "Username");
                Assert.That(e.UserID, Is.EqualTo(DUMMY_USER_ID), "UserID");
                Assert.That(e.Message, Is.EqualTo($"Cheer{cheer} Hello World!"), "Message");

                Assert.That(e.IsVip, Is.False, "IsVip");
                Assert.That(e.IsSubscriber, Is.False, "IsSubscriber");
                Assert.That(e.IsFounder, Is.False, "IsFounder");
                Assert.That(e.IsModerator, Is.False, "IsModerator");
                Assert.That(e.IsBroadcaster, Is.False, "IsBroadcaster");
                Assert.That(e.IsFirstMessage, Is.False, "IsFirstMessage");
                Assert.That(e.IsMe, Is.False, "IsMe");
                Assert.That(e.Bits, Is.EqualTo(cheer), "Bits");
            }

            flag.Set();
        };

        await _client.SimulateMessagesAsync(
            $"@badge-info=;badges=bits-leader/1;bits={cheer};color=#121212;" +
            $"display-name={DUMMY_USERNAME};emotes=;first-msg=0;flags=;id={NewGuid};mod=0;" +
            $"room-id=00000000;subscriber=1;tmi-sent-ts=1656969696969;turbo=0;user-id={DUMMY_USER_ID};" +
            $"user-type= :{DUMMY_USERNAME}!{DUMMY_USERNAME}@{DUMMY_USERNAME}.tmi.twitch.tv {KnownCommands.PRIVMSG} #{DUMMY_CHANNEL} :Cheer{cheer} Hello World!"
        );

        Assert.That(flag.Wait(), Is.True, "All event was not raised!");
    }

    [Test]
    public async Task OnElevatedMessage()
    {
        var flag = new Flag();

        _client.OnElevatedMessage += (s, e) =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(e.Username, Is.EqualTo(DUMMY_USERNAME), "Username");
                Assert.That(e.UserID, Is.EqualTo(DUMMY_USER_ID), "UserID");
                Assert.That(e.Amount, Is.EqualTo(123.45), "Amount");
                Assert.That(e.Currency, Is.EqualTo("EUR"), "Currency");
            }

            flag.Set();
        };

        await _client.SimulateMessagesAsync(
            $"@badge-info=;badges=;color=#121212;display-name={DUMMY_USERNAME};emotes=;flags=;" +
            $"id={NewGuid};login={DUMMY_USERNAME};mod=0;msg-id=midnightsquid;msg-param-displayName={DUMMY_USERNAME};" +
            "msg-param-amount=12345;msg-param-currency=EUR;" +
            $"tmi-sent-ts=1656969696969;user-id={DUMMY_USER_ID};user-type= :tmi.twitch.tv {KnownCommands.USERNOTICE} #{DUMMY_CHANNEL}"
        );

        Assert.That(flag.Wait(), Is.True, "Event was not raised!");
    }

    [Test]
    public async Task OnChatMessage_Reply()
    {
        var flag = new Flag();

        var msgID = NewGuid;
        const string msgBody = "Hello!";
        var replyID = NewGuid;
        var threadID = NewGuid;

        _client.OnChatMessage += (s, e) =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(e.Username, Is.EqualTo(DUMMY_USERNAME), "Username");
                Assert.That(e.Channel, Is.EqualTo(DUMMY_CHANNEL), "Channel");
                Assert.That(e.UserID, Is.EqualTo(DUMMY_USER_ID), "UserID");
                Assert.That(e.Message, Is.EqualTo($"@{DUMMY_USERNAME}_1 Reply"), "Message");

                Assert.That(e.IsVip, Is.False, "IsVip");
                Assert.That(e.IsSubscriber, Is.True, "IsSubscriber");
                Assert.That(e.IsFounder, Is.False, "IsFounder");
                Assert.That(e.IsModerator, Is.False, "IsModerator");
                Assert.That(e.IsBroadcaster, Is.True, "IsBroadcaster");
                Assert.That(e.IsFirstMessage, Is.False, "IsFirstMessage");
                Assert.That(e.IsMe, Is.False, "IsMe");

                Assert.That(e.ReplyThread, Is.Not.Null, "ReplyThread");
                Assert.That(e.ReplyThread.ReplyID, Is.EqualTo(replyID), "ReplyThread.ReplyID");
                Assert.That(e.ReplyThread.ReplyUsername, Is.EqualTo($"{DUMMY_USERNAME}_2"), "ReplyThread.ReplyUsername");
                Assert.That(e.ReplyThread.ReplyUserID, Is.EqualTo($"{DUMMY_USER_ID}_2"), "ReplyThread.ReplyUserID");
                Assert.That(e.ReplyThread.ReplyBody, Is.EqualTo(msgBody), "ReplyThread.ReplyBody");

                Assert.That(e.ReplyThread.ThreadID, Is.EqualTo(threadID), "ReplyThread.ThreadID");
                Assert.That(e.ReplyThread.ThreadUsername, Is.EqualTo($"{DUMMY_USERNAME}_1"), "ReplyThread.ThreadUsername");
                Assert.That(e.ReplyThread.ThreadUserID, Is.EqualTo($"{DUMMY_USER_ID}_1"), "ReplyThread.ThreadUserID");
            }

            flag.Set();
        };

        await _client.SimulateMessagesAsync(
            "@badge-info=subscriber/40;badges=broadcaster/1,subscriber/3012,twitchconEU2022/1;client-nonce=00000000000000000000000000000000;" +
            $"color=#00FF7F;display-name={DUMMY_USERNAME};emotes=;first-msg=0;flags=;id={msgID};mod=0;" +
            $"reply-parent-display-name={DUMMY_USERNAME}_2;reply-parent-msg-body={msgBody};reply-parent-msg-id={replyID};" +
            $"reply-parent-user-id={DUMMY_USER_ID}_2;reply-parent-user-login={DUMMY_USERNAME}_2;reply-thread-parent-display-name={DUMMY_USERNAME}_1;" +
            $"reply-thread-parent-msg-id={threadID};reply-thread-parent-user-id={DUMMY_USER_ID}_1;reply-thread-parent-user-login={DUMMY_USERNAME}_1;" +
            $"returning-chatter=0;room-id=00000000;subscriber=1;tmi-sent-ts=1656969696969;turbo=0;user-id={DUMMY_USER_ID};" +
            $"user-type= :{DUMMY_USERNAME}!{DUMMY_USERNAME}@{DUMMY_USERNAME}.tmi.twitch.tv {KnownCommands.PRIVMSG} #{DUMMY_CHANNEL} :@{DUMMY_USERNAME}_1 Reply"
        );

        Assert.That(flag.Wait(), Is.True, "Event was not raised!");
    }

    [Test]
    public async Task OnChatMessage_WithGifs()
    {
        var flag = new Flag();

        _client.OnChatMessage += (s, e) =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(e.Username, Is.EqualTo(DUMMY_USERNAME), "Username");
                Assert.That(e.Channel, Is.EqualTo(DUMMY_CHANNEL), "Channel");
                Assert.That(e.UserID, Is.EqualTo(DUMMY_USER_ID), "UserID");
                Assert.That(e.Message, Is.EqualTo("Hello World!"), "Message");

                Assert.That(e.IsVip, Is.True, "IsVip");
                Assert.That(e.IsSubscriber, Is.True, "IsSubscriber");
                Assert.That(e.IsFounder, Is.False, "IsFounder");
                Assert.That(e.IsModerator, Is.False, "IsModerator");
                Assert.That(e.IsBroadcaster, Is.False, "IsBroadcaster");
                Assert.That(e.IsFirstMessage, Is.False, "IsFirstMessage");
                Assert.That(e.IsMe, Is.False, "IsMe");
                Assert.That(e.RawGifs, Is.Not.Empty, "RawGifs");
                Assert.That(e.GiphyUrl, Is.EqualTo("https://giphy.com/media/a764YHoVKH85vERT3n/giphy.gif"), "RawGifs");
            }

            flag.Set();
        };

        await _client.SimulateMessagesAsync(
            "@badge-info=subscriber/1;badges=vip/1,subscriber/1;color=#121212;" +
            $"display-name={DUMMY_USERNAME};emotes=;first-msg=0;flags=;id={NewGuid};mod=0;" +
            $"room-id=00000000;subscriber=1;gifs=0-22|a764YHoVKH85vERT3n|https://media2.giphy.com/media/a764YHoVKH85vERT3n/giphy.gif?ep=v1_gifs_trending;tmi-sent-ts=1656969696969;turbo=0;user-id={DUMMY_USER_ID};" +
            $"user-type= :{DUMMY_USERNAME}!{DUMMY_USERNAME}@{DUMMY_USERNAME}.tmi.twitch.tv {KnownCommands.PRIVMSG} #{DUMMY_CHANNEL} :Hello World!"
        );

        Assert.That(flag.Wait(), Is.True, "Event was not raised!");
    }
}