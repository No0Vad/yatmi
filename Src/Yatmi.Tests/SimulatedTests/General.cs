using Yatmi.Enum;

namespace Yatmi.Tests.SimulatedTests;

public class General : TestBase
{
    [Test]
    public void StateTests()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(_client.IsAnonymous, Is.True, "IsAnonymous");
            Assert.That(_client.IsConnected, Is.False, "IsConnected");
        }
    }

    [Test]
    public async Task OnLog()
    {
        var flag = new Flag();

        _client.OnLog += (s, e) =>
        {
            Assert.That(e.Message, Is.EqualTo("Sending 3 simulated messages..."));
            flag.Set();
        };

        await _client.SimulateMessagesAsync(
            ":tmi.twitch.tv CAP * ACK :twitch.tv/membership",
            ":tmi.twitch.tv CAP * ACK :twitch.tv/commands",
            ":tmi.twitch.tv CAP * ACK :twitch.tv/tags"
        );

        Assert.That(flag.Wait(), Is.True, "Event was not raised!");
    }

    [Test]
    public async Task OnRawIrcMessage()
    {
        var flag = new Flag();

        var msg = $"{KnownCommands.PING} :tmi.twitch.tv";

        _client.OnRawIrcMessage += (s, e) =>
        {
            Assert.That(e.RawIrcMessage, Is.EqualTo(msg));
            flag.Set();
        };

        await _client.SimulateMessagesAsync(msg);

        Assert.That(flag.Wait(), Is.True, "Event was not raised!");
    }

    [Test]
    public async Task OnUnknownMessage()
    {
        var flag = new Flag();

        _client.OnUnknownMessage += (s, e) =>
        {
            Assert.That(e.RawIrcMessage, Does.Contain("CMD404"));
            flag.Set();
        };

        await _client.SimulateMessagesAsync(
            $":{_client.Username}!{_client.Username}@{_client.Username}.tmi.twitch.tv CMD404 :Beep boop"
        );

        Assert.That(flag.Wait(), Is.True, "Event was not raised!");
    }

    [Test]
    public async Task OnParsedIrcMessage()
    {
        var flag = new Flag();

        _client.OnParsedIrcMessage += (s, e) =>
        {
            Assert.That(e.ParsedIrcMessage.Code, Is.EqualTo(KnownCommands.PING));
            flag.Set();
        };

        await _client.SimulateMessagesAsync(
            $"{KnownCommands.PING} :tmi.twitch.tv"
        );

        Assert.That(flag.Wait(), Is.True, "Event was not raised!");
    }

    [Test]
    [TestCase(KnownMessageIds.HOST_ON)]
    [TestCase(KnownMessageIds.SUBS_OFF)]
    public async Task OnNotice(string noticeType)
    {
        var flag = new Flag();

        _client.OnNotice += (s, e) =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(e.Channel, Is.EqualTo(DUMMY_CHANNEL), "Channel");
                Assert.That(e.NoticeType, Is.EqualTo(noticeType), "NoticeType");
            }

            flag.Set();
        };

        await _client.SimulateMessagesAsync(
            $"@msg-id={noticeType} :tmi.twitch.tv {KnownCommands.NOTICE} #{DUMMY_CHANNEL} :Now hosting twitch."
        );

        Assert.That(flag.Wait(), Is.True, "Event was not raised!");
    }

    [Test]
    public async Task IncludeParsed_Yes()
    {
        var flag = new Flag();

        _client.OnNotice += (s, e) =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(e.Channel, Is.EqualTo(DUMMY_CHANNEL), "Channel");
                Assert.That(e.NoticeType, Is.EqualTo(KnownMessageIds.HOST_ON), "NoticeType");
                Assert.That(e.ParsedIrcMessage, Is.Not.Null);
                Assert.That(e.ParsedIrcMessage.Code, Is.EqualTo(KnownCommands.NOTICE));
                Assert.That(e.ParsedIrcMessage.Channel, Is.EqualTo(DUMMY_CHANNEL));
            }

            flag.Set();
        };

        _client.IncludeParsedIrcMessagesInEvents = true;

        await _client.SimulateMessagesAsync(
            $"@msg-id={KnownMessageIds.HOST_ON} :tmi.twitch.tv {KnownCommands.NOTICE} #{DUMMY_CHANNEL} :Now hosting twitch."
        );

        Assert.That(flag.Wait(), Is.True, "Event was not raised!");
    }

    [Test]
    public async Task IncludeParsed_No()
    {
        var flag = new Flag();

        _client.OnNotice += (s, e) =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(e.Channel, Is.EqualTo(DUMMY_CHANNEL), "Channel");
                Assert.That(e.NoticeType, Is.EqualTo(KnownMessageIds.HOST_ON), "NoticeType");
                Assert.That(e.ParsedIrcMessage, Is.Null);
            }

            flag.Set();
        };

        await _client.SimulateMessagesAsync(
            $"@msg-id={KnownMessageIds.HOST_ON} :tmi.twitch.tv {KnownCommands.NOTICE} #{DUMMY_CHANNEL} :Now hosting twitch."
        );

        Assert.That(flag.Wait(), Is.True, "Event was not raised!");
    }

    [Test]
    public async Task IncludeParsedWithRaw_Yes()
    {
        var flag = new Flag();
        var rawIrcMessage = $"@msg-id={KnownMessageIds.HOST_ON} :tmi.twitch.tv {KnownCommands.NOTICE} #{DUMMY_CHANNEL} :Now hosting twitch.";

        _client.OnNotice += (s, e) =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(e.Channel, Is.EqualTo(DUMMY_CHANNEL), "Channel");
                Assert.That(e.NoticeType, Is.EqualTo(KnownMessageIds.HOST_ON), "NoticeType");
                Assert.That(e.ParsedIrcMessage, Is.Not.Null);
                Assert.That(e.ParsedIrcMessage.Code, Is.EqualTo(KnownCommands.NOTICE));
                Assert.That(e.ParsedIrcMessage.Channel, Is.EqualTo(DUMMY_CHANNEL));
                Assert.That(e.ParsedIrcMessage.RawIrcMessage, Is.EqualTo(rawIrcMessage));
            }

            flag.Set();
        };

        _client.IncludeParsedIrcMessagesInEvents = true;
        _client.KeepRawIrcMessageAfterParsed = true;

        await _client.SimulateMessagesAsync(rawIrcMessage);

        Assert.That(flag.Wait(), Is.True, "Event was not raised!");
    }

    [Test]
    public async Task IncludeParsedWithRaw_No()
    {
        var flag = new Flag();

        _client.OnNotice += (s, e) =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(e.Channel, Is.EqualTo(DUMMY_CHANNEL), "Channel");
                Assert.That(e.NoticeType, Is.EqualTo(KnownMessageIds.HOST_ON), "NoticeType");
                Assert.That(e.ParsedIrcMessage, Is.Not.Null);
                Assert.That(e.ParsedIrcMessage.RawIrcMessage, Is.Null);
            }

            flag.Set();
        };

        _client.IncludeParsedIrcMessagesInEvents = true;

        await _client.SimulateMessagesAsync(
            $"@msg-id={KnownMessageIds.HOST_ON} :tmi.twitch.tv {KnownCommands.NOTICE} #{DUMMY_CHANNEL} :Now hosting twitch."
        );

        Assert.That(flag.Wait(), Is.True, "Event was not raised!");
    }

    [Test]
    public async Task OnPing()
    {
        var flag = new Flag();

        _client.OnPing += (s, e) => flag.Set();

        await _client.SimulateMessagesAsync(
            $"{KnownCommands.PING} :tmi.twitch.tv"
        );

        Assert.That(flag.Wait(), Is.True, "Event was not raised!");
    }

    [Test]
    public async Task OnUserJoinedChannel()
    {
        var flag = new Flag();

        _client.OnUserJoinedChannel += (s, e) =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(e.JoinedChannel, Is.EqualTo(DUMMY_CHANNEL), "JoinedChannel");
                Assert.That(e.Username, Is.EqualTo(DUMMY_USERNAME), "Username");
            }

            flag.Set();
        };

        await _client.SimulateMessagesAsync(
            $":{DUMMY_USERNAME}!{DUMMY_USERNAME}@{DUMMY_USERNAME}.tmi.twitch.tv {KnownCommands.JOIN} #{DUMMY_CHANNEL}"
        );

        Assert.That(flag.Wait(), Is.True, "Event was not raised!");
    }

    [Test]
    public async Task OnUserPartedChannel()
    {
        var flag = new Flag();

        _client.OnUserPartedChannel += (s, e) =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(e.PartedChannel, Is.EqualTo(DUMMY_CHANNEL), "PartedChannel");
                Assert.That(e.Username, Is.EqualTo(DUMMY_USERNAME), "Username");
            }

            flag.Set();
        };

        await _client.SimulateMessagesAsync(
            $":{DUMMY_USERNAME}!{DUMMY_USERNAME}@{DUMMY_USERNAME}.tmi.twitch.tv {KnownCommands.PART} #{DUMMY_CHANNEL}"
        );

        Assert.That(flag.Wait(), Is.True, "Event was not raised!");
    }


    [Test]
    public async Task OnWhisperMessage()
    {
        var flag = new Flag();

        _client.OnWhisperMessage += (s, e) =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(e.Username, Is.EqualTo(DUMMY_USERNAME), "Username");
                Assert.That(e.UserID, Is.EqualTo(DUMMY_USER_ID), "UserID");
                Assert.That(e.Message, Is.EqualTo("Hello World!"), "Message");
            }

            flag.Set();
        };

        await _client.SimulateMessagesAsync(
            $"@badges=twitchconEU2022/1;color=#121212;display-name={DUMMY_USERNAME};emotes=;message-id=00;thread-id=00000000_000000000;" +
            $"turbo=0;user-id={DUMMY_USER_ID};user-type= :{DUMMY_USERNAME}!{DUMMY_USERNAME}@{DUMMY_USERNAME}.tmi.twitch.tv " +
            $"{KnownCommands.WHISPER} {_client.Username} :Hello World!"
        );

        Assert.That(flag.Wait(), Is.True, "All event was not raised!");
    }

    [Test]
    public async Task OnRaided()
    {
        var flag = new Flag();
        const int viewers = 10;

        _client.OnRaided += (s, e) =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(e.Raider, Is.EqualTo(DUMMY_USERNAME), "Username");
                Assert.That(e.RaiderID, Is.EqualTo(DUMMY_USER_ID), "RaiderID");
                Assert.That(e.Channel, Is.EqualTo(DUMMY_CHANNEL), "Channel");
                Assert.That(e.Viewers, Is.EqualTo(viewers), "Viewers");
            }

            flag.Set();
        };

        await _client.SimulateMessagesAsync(
            $"@badge-info=;badges=;color=#121212;display-name={DUMMY_USERNAME};emotes=;flags=;" +
            $"id={NewGuid};login={DUMMY_USERNAME};mod=0;msg-id=raid;msg-param-displayName={DUMMY_USERNAME};" +
            $"msg-param-login={DUMMY_USERNAME};msg-param-profileImageURL=https://static-cdn.jtvnw.net/jtv_user_pictures/{NewGuid}-profile_image-70x70.png;" +
            @$"msg-param-viewerCount={viewers};room-id=00000000;subscriber=0;system-msg=10\sraiders\sfrom\s{DUMMY_USERNAME}\shave\sjoined!;" +
            $"tmi-sent-ts=1656969696969;user-id={DUMMY_USER_ID};user-type= :tmi.twitch.tv {KnownCommands.USERNOTICE} #{DUMMY_CHANNEL}"
        );

        Assert.That(flag.Wait(), Is.True, "All event was not raised!");
    }

    [Test]
    public async Task OnRaidCancelled()
    {
        var flag = new Flag();

        _client.OnRaidCancelled += (s, e) =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(e.Channel, Is.EqualTo(DUMMY_CHANNEL), "Channel");
                Assert.That(e.Username, Is.EqualTo(DUMMY_USERNAME), "Username");
                Assert.That(e.UserID, Is.EqualTo(DUMMY_USER_ID), "RaiderID");
            }

            flag.Set();
        };

        await _client.SimulateMessagesAsync(
            $"@badge-info=subscriber/1;badges=subscriber/1;color=#121212;display-name={DUMMY_USERNAME};" +
            $"emotes=;flags=;id={NewGuid};login={DUMMY_USERNAME};mod=0;msg-id=unraid;room-id=00000000;subscriber=1;" +
            $@"system-msg=The\sraid\shas\sbeen\scanceled.;tmi-sent-ts=1660407082773;user-id={DUMMY_USER_ID};" +
            $"user-type= :tmi.twitch.tv {KnownCommands.USERNOTICE} #{DUMMY_CHANNEL}"
        );

        Assert.That(flag.Wait(), Is.True, "All event was not raised!");
    }

    [Test]
    public async Task OnHosted()
    {
        var flag = new Flag(2);

        _client.OnHosted += (s, e) =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(e.Channel, Is.EqualTo(DUMMY_CHANNEL), "Channel");
                Assert.That(e.Hosted, Is.EqualTo(DUMMY_USERNAME), "Hosted");
                Assert.That(e.Viewers, Is.EqualTo(420), "Viewers");
            }

            flag.Set();
        };

        _client.OnNotice += (s, e) =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(e.Channel, Is.EqualTo(DUMMY_CHANNEL), "Channel");
                Assert.That(e.NoticeType, Is.EqualTo(KnownMessageIds.HOST_ON), "NoticeType");
            }

            flag.Set();
        };

        await _client.SimulateMessagesAsync(
            $":tmi.twitch.tv {KnownCommands.HOSTTARGET} #{DUMMY_CHANNEL} :{DUMMY_USERNAME} 420",
            $"@msg-id={KnownMessageIds.HOST_ON} :tmi.twitch.tv {KnownCommands.NOTICE} #{DUMMY_CHANNEL} :Now hosting {DUMMY_USERNAME}."
        );

        Assert.That(flag.Wait(), Is.True, "All event was not raised!");
    }

    [Test]
    public async Task OnNamesList()
    {
        var flag = new Flag();

        var dummyNames = Enumerable.Range(1, 10).Select(a => $"{DUMMY_USERNAME}_{a}").ToArray();

        _client.OnNamesList += (s, e) =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(e.Channel, Is.EqualTo(DUMMY_CHANNEL), "Channel");
                Assert.That(e.Usernames, Is.EqualTo(dummyNames), "Usernames");
            }

            flag.Set();
        };

        await _client.SimulateMessagesAsync(
            $":{_client.Username}!{_client.Username}@{_client.Username}.tmi.twitch.tv JOIN #{DUMMY_CHANNEL}",
            $"@emote-only=0;followers-only=-1;r9k=0;room-id=00000000;slow=0;subs-only=0 :tmi.twitch.tv {KnownCommands.ROOMSTATE} #{DUMMY_CHANNEL}",
            $":{_client.Username}.tmi.twitch.tv {KnownCommands.NAMES_LIST} {_client.Username} = #{DUMMY_CHANNEL} :{string.Join(" ", dummyNames)}",
            $":{_client.Username}.tmi.twitch.tv {KnownCommands.NAMES_LIST} {_client.Username} = #{DUMMY_CHANNEL} :{_client.Username}",
            $":{_client.Username}.tmi.twitch.tv {KnownCommands.END_OF_NAMES_LIST} {_client.Username} #{DUMMY_CHANNEL} :End of /NAMES list"
        );

        Assert.That(flag.Wait(), Is.True, "All event was not raised!");
    }

    [Test]
    public async Task OnBitsBadge()
    {
        var flag = new Flag();

        const int bits = 50000;

        _client.OnBitsBadge += (s, e) =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(e.Channel, Is.EqualTo(DUMMY_CHANNEL), "Channel");
                Assert.That(e.Username, Is.EqualTo(DUMMY_USERNAME), "Username");
                Assert.That(e.UserID, Is.EqualTo(DUMMY_USER_ID), "UserID");
                Assert.That(e.BitsBadge, Is.EqualTo(bits), "BitsBadge");
                Assert.That(e.AutoSystemMessage, Is.EqualTo($"{DUMMY_USERNAME} just unlocked the {50000} badge!"), "AutoSystemMessage");
            }

            flag.Set();
        };

        await _client.SimulateMessagesAsync(
            $"@badge-info=subscriber/1;badges=subscriber/1,bits/{bits};color=#121212;display-name={DUMMY_USERNAME};emotes=;flags=;" +
            $"id={NewGuid};login={DUMMY_USERNAME};mod=0;msg-id=bitsbadgetier;msg-param-threshold={bits};room-id=00000000;subscriber=1;" +
            $@"system-msg=bits\sbadge\stier\snotification;tmi-sent-ts=1656969696969;user-id={DUMMY_USER_ID};" +
            $"user-type= :tmi.twitch.tv {KnownCommands.USERNOTICE} #{DUMMY_CHANNEL}"
        );

        Assert.That(flag.Wait(), Is.True, "All event was not raised!");
    }

    [Test]
    public async Task OnChannelJoined()
    {
        var flag = new Flag();

        _client.OnChannelJoined += (s, e) =>
        {
            Assert.That(e.JoinedChannel, Is.EqualTo(DUMMY_CHANNEL), "JoinedChannel");
            flag.Set();
        };

        await _client.SimulateMessagesAsync(
            $":{_client.Username}!{_client.Username}@{_client.Username}.tmi.twitch.tv {KnownCommands.JOIN} #{DUMMY_CHANNEL}"
        );

        Assert.That(flag.Wait(), Is.True, "Event was not raised!");
    }

    [Test]
    public async Task OnChannelParted()
    {
        var flag = new Flag();

        _client.OnChannelParted += (s, e) =>
        {
            Assert.That(e.PartedChannel, Is.EqualTo(DUMMY_CHANNEL), "PartedChannel");
            flag.Set();
        };

        await _client.SimulateMessagesAsync(
            $":{_client.Username}!{_client.Username}@{_client.Username}.tmi.twitch.tv {KnownCommands.PART} #{DUMMY_CHANNEL}"
        );

        Assert.That(flag.Wait(), Is.True, "Event was not raised!");
    }

    [Test]
    public async Task CanGetRoomStateAllOff()
    {
        var flag = new Flag();

        _client.OnRoomState += (s, e) =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(e.Channel, Is.EqualTo(DUMMY_CHANNEL), "Channel");
                Assert.That(e.EmoteOnly, Is.False, "EmoteOnly");
                Assert.That(e.FollowersOnly, Is.False, "FollowersOnly");
                Assert.That(e.FollowersTime, Is.EqualTo(TimeSpan.FromSeconds(0)), "FollowersTime");
                Assert.That(e.SlowMode, Is.EqualTo(TimeSpan.FromSeconds(0)), "SlowMode");
                Assert.That(e.SubsOnly, Is.False, "SubsOnly");
            }

            flag.Set();
        };

        await _client.SimulateMessagesAsync(
            $"@emote-only=0;followers-only=-1;r9k=0;room-id=00000000;slow=0;subs-only=0 :tmi.twitch.tv {KnownCommands.ROOMSTATE} #{DUMMY_CHANNEL}"
        );

        Assert.That(flag.Wait(), Is.True, "Event was not raised!");
    }

    [Test]
    public async Task CanGetRoomStateAllOn()
    {
        var flag = new Flag();

        _client.OnRoomState += (s, e) =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(e.Channel, Is.EqualTo(DUMMY_CHANNEL), "Channel");
                Assert.That(e.EmoteOnly, Is.True, "EmoteOnly");
                Assert.That(e.FollowersOnly, Is.True, "FollowersOnly");
                Assert.That(e.FollowersTime, Is.EqualTo(TimeSpan.FromMinutes(5)), "FollowersTime");
                Assert.That(e.SlowMode, Is.EqualTo(TimeSpan.FromSeconds(5)), "SlowMode");
                Assert.That(e.SubsOnly, Is.True, "SubsOnly");
            }

            flag.Set();
        };

        await _client.SimulateMessagesAsync(
            $"@emote-only=1;followers-only=5;r9k=0;room-id=00000000;slow=5;subs-only=1 :tmi.twitch.tv {KnownCommands.ROOMSTATE} #{DUMMY_CHANNEL}"
        );

        Assert.That(flag.Wait(), Is.True, "Event was not raised!");
    }

    [Test]
    public async Task CanGetRoomStateIndividualOff()
    {
        var flag = new Flag(4);

        _client.OnEmoteOnlyState += (s, e) =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(e.Channel, Is.EqualTo(DUMMY_CHANNEL), "Channel");
                Assert.That(e.IsActive, Is.False, "EmoteOnly");
            }

            flag.Set();
        };

        _client.OnFollowersOnlyState += (s, e) =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(e.Channel, Is.EqualTo(DUMMY_CHANNEL), "Channel");
                Assert.That(e.FollowersOnly, Is.False, "FollowersOnly");
                Assert.That(e.FollowersTime, Is.EqualTo(TimeSpan.FromSeconds(0)), "FollowersTime");
            }

            flag.Set();
        };

        _client.OnSlowModeState += (s, e) =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(e.Channel, Is.EqualTo(DUMMY_CHANNEL), "Channel");
                Assert.That(e.SlowMode, Is.EqualTo(TimeSpan.FromSeconds(0)), "SlowMode");
            }

            flag.Set();
        };

        _client.OnSubscribersOnlyState += (s, e) =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(e.Channel, Is.EqualTo(DUMMY_CHANNEL), "Channel");
                Assert.That(e.IsActive, Is.False, "SubsOnly");
            }

            flag.Set();
        };

        await _client.SimulateMessagesAsync(
            $"@emote-only=0;room-id=00000000 :tmi.twitch.tv {KnownCommands.ROOMSTATE} #{DUMMY_CHANNEL}",
            $"@followers-only=-1;room-id=00000000 :tmi.twitch.tv {KnownCommands.ROOMSTATE} #{DUMMY_CHANNEL}",
            $"@slow=0;room-id=00000000 :tmi.twitch.tv {KnownCommands.ROOMSTATE} #{DUMMY_CHANNEL}",
            $"@subs-only=0;room-id=00000000 :tmi.twitch.tv {KnownCommands.ROOMSTATE} #{DUMMY_CHANNEL}"
        );

        Assert.That(flag.Wait(), Is.True, "All event was not raised!");
    }

    [Test]
    public async Task CanGetRoomStateIndividualOn()
    {
        var flag = new Flag(4);

        _client.OnEmoteOnlyState += (s, e) =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(e.Channel, Is.EqualTo(DUMMY_CHANNEL), "Channel");
                Assert.That(e.IsActive, Is.True, "EmoteOnly");
            }

            flag.Set();
        };

        _client.OnFollowersOnlyState += (s, e) =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(e.Channel, Is.EqualTo(DUMMY_CHANNEL), "Channel");
                Assert.That(e.FollowersOnly, Is.True, "FollowersOnly");
                Assert.That(e.FollowersTime, Is.EqualTo(TimeSpan.FromMinutes(5)), "FollowersTime");
            }

            flag.Set();
        };

        _client.OnSlowModeState += (s, e) =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(e.Channel, Is.EqualTo(DUMMY_CHANNEL), "Channel");
                Assert.That(e.SlowMode, Is.EqualTo(TimeSpan.FromSeconds(5)), "SlowMode");
            }

            flag.Set();
        };

        _client.OnSubscribersOnlyState += (s, e) =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(e.Channel, Is.EqualTo(DUMMY_CHANNEL), "Channel");
                Assert.That(e.IsActive, Is.True, "SubsOnly");
            }

            flag.Set();
        };

        await _client.SimulateMessagesAsync(
            $"@emote-only=1;room-id=00000000 :tmi.twitch.tv {KnownCommands.ROOMSTATE} #{DUMMY_CHANNEL}",
            $"@followers-only=5;room-id=00000000 :tmi.twitch.tv {KnownCommands.ROOMSTATE} #{DUMMY_CHANNEL}",
            $"@slow=5;room-id=00000000 :tmi.twitch.tv {KnownCommands.ROOMSTATE} #{DUMMY_CHANNEL}",
            $"@subs-only=1;room-id=00000000 :tmi.twitch.tv {KnownCommands.ROOMSTATE} #{DUMMY_CHANNEL}"
        );

        Assert.That(flag.Wait(), Is.True, "All events was not raised!");
    }

    [Test]
    public async Task OnOneTap()
    {
        var flag = new Flag(4);

        _client.OnOneTapStreakStartedNotice += (s, e) =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(e.Username, Is.EqualTo(DUMMY_USERNAME), "Username");
                Assert.That(e.UserID, Is.EqualTo(DUMMY_USER_ID), "UserID");
                Assert.That(e.GiftId, Is.EqualTo("heart"), "GiftId");
                Assert.That(e.MsRemaining, Is.EqualTo(10000), "MsRemaining");
            }

            flag.Set();
        };

        _client.OnOneTapBreakpointAchievedNotice += (s, e) =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(e.Username, Is.EqualTo(DUMMY_USERNAME), "Username");
                Assert.That(e.UserID, Is.EqualTo(DUMMY_USER_ID), "UserID");
                Assert.That(e.GiftId, Is.EqualTo("heart"), "GiftId");
                Assert.That(e.BreakpointNumber, Is.EqualTo(1000), "BreakpointNumber");
                Assert.That(e.BreakpointThresholdBits, Is.EqualTo(2000), "BreakpointThresholdBits");
            }

            flag.Set();
        };

        _client.OnOneTapStreakExpiredNotice += (s, e) =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(e.Username, Is.EqualTo(DUMMY_USERNAME), "Username");
                Assert.That(e.UserID, Is.EqualTo(DUMMY_USER_ID), "UserID");
                Assert.That(e.GiftId, Is.EqualTo("heart"), "GiftId");
                Assert.That(e.Contributor1, Is.EqualTo(DUMMY_USERNAME + 1), "Contributor1");
                Assert.That(e.Contributor1Taps, Is.EqualTo(123), "Contributor1Taps");
                Assert.That(e.Contributor2, Is.EqualTo(DUMMY_USERNAME + 2), "Contributor2");
                Assert.That(e.Contributor2Taps, Is.EqualTo(456), "Contributor2Taps");
                Assert.That(e.LargestContributorCount, Is.EqualTo(6001), "LargestContributorCount");
                Assert.That(e.StreakSizeBits, Is.EqualTo(1000), "StreakSizeBits");
                Assert.That(e.StreakSizeTaps, Is.EqualTo(2000), "StreakSizeTaps");
            }

            flag.Set();
        };

        _client.OnOneTapGiftRedeemedNotice += (s, e) =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(e.Username, Is.EqualTo(DUMMY_USERNAME), "Username");
                Assert.That(e.UserID, Is.EqualTo(DUMMY_USER_ID), "UserID");
                Assert.That(e.GiftId, Is.EqualTo("heart"), "GiftId");
                Assert.That(e.BitsSpent, Is.EqualTo(123), "BitsSpent");
                Assert.That(e.UserDisplayName, Is.EqualTo(DUMMY_USERNAME + 1), "UserDisplayName");
            }

            flag.Set();
        };


        await _client.SimulateMessagesAsync(Fabricate(
            KnownCommands.USERNOTICE,
            KnownMessageIds.ONE_TAP_STREAK_STARTED,
            new() {
                { KnownTags.MSG_PARAM_GIFT_ID, "heart" },
                { KnownTags.MSG_PARAM_MS_REMAINING, 10000 },
            }
        ));

        await _client.SimulateMessagesAsync(Fabricate(
            KnownCommands.USERNOTICE,
            KnownMessageIds.ONE_TAP_BREAKPOINT_ACHIEVED,
            new() {
                { KnownTags.MSG_PARAM_GIFT_ID, "heart" },
                { KnownTags.MSG_PARAM_BREAKPOINT_NUMBER, 1000 },
                { KnownTags.MSG_PARAM_BREAKPOINT_THRESHOLD_BITS, 2000 },
            }
        ));

        await _client.SimulateMessagesAsync(Fabricate(
            KnownCommands.USERNOTICE,
            KnownMessageIds.ONE_TAP_STREAK_EXPIRED,
            new() {
                { KnownTags.MSG_PARAM_GIFT_ID, "heart" },
                { KnownTags.MSG_PARAM_CONTRIBUTOR_1, DUMMY_USERNAME + 1 },
                { KnownTags.MSG_PARAM_CONTRIBUTOR_1_TAPS, 123 },
                { KnownTags.MSG_PARAM_CONTRIBUTOR_2, DUMMY_USERNAME + 2 },
                { KnownTags.MSG_PARAM_CONTRIBUTOR_2_TAPS, 456 },
                { KnownTags.MSG_PARAM_LARGEST_CONTRIBUTOR_COUNT, 6001 },
                { KnownTags.MSG_PARAM_STREAK_SIZE_BITS, 1000 },
                { KnownTags.MSG_PARAM_STREAK_SIZE_TAPS, 2000 },
            }
        ));

        await _client.SimulateMessagesAsync(Fabricate(
            KnownCommands.USERNOTICE,
            KnownMessageIds.ONE_TAP_GIFT_REDEEMED,
            new() {
                { KnownTags.MSG_PARAM_GIFT_ID, "heart" },
                { KnownTags.MSG_PARAM_BITS_SPENT, 123 },
                { KnownTags.MSG_PARAM_USER_DISPLAY_NAME, DUMMY_USERNAME + 1 },
            }
        ));

        Assert.That(flag.Wait(), Is.True, "Events was not raised!");
    }

    [Test]
    public async Task OnModiversary()
    {
        var flag = new Flag();

        _client.OnModiversary += (s, e) =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(e.Channel, Is.EqualTo(DUMMY_CHANNEL), "Channel");
                Assert.That(e.Username, Is.EqualTo(DUMMY_USERNAME), "Username");
                Assert.That(e.UserID, Is.EqualTo(DUMMY_USER_ID), "UserID");
                Assert.That(e.Months, Is.EqualTo(123), "Months");
            }

            flag.Set();
        };

        await _client.SimulateMessagesAsync(
            $"@badge-info=subscriber/1;badges=moderator/1,campaign-{NewGuid}-sub/1;color=#121212;" +
            $"display-name={DUMMY_USERNAME};emotes=;flags=;id={NewGuid};login={DUMMY_USERNAME};mod=1;msg-id=modiversary;msg-param-months=123;room-id=00000000;subscriber=1;" +
            $@"system-msg=has\sbeen\sa\smoderator\sfor\s123\smonths!;tmi-sent-ts=1656969696969;user-id={DUMMY_USER_ID};" +
            $"user-type=mod;vip=0 :tmi.twitch.tv {KnownCommands.USERNOTICE} #{DUMMY_CHANNEL} :Beep boop!"
        );

        Assert.That(flag.Wait(), Is.True, "All event was not raised!");
    }

    [Test]
    public async Task OnEmoteLevlingChestShare()
    {
        var flag = new Flag();

        var unlockedEmotes = new[] { "EpicA", "EpicB" };

        _client.OnEmoteLevlingChestShare += (s, e) =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(e.Channel, Is.EqualTo(DUMMY_CHANNEL), "Channel");
                Assert.That(e.Username, Is.EqualTo(DUMMY_USERNAME), "Username");
                Assert.That(e.UserID, Is.EqualTo(DUMMY_USER_ID), "UserID");
                Assert.That(e.UnlockedEmotes, Is.EqualTo(unlockedEmotes), "Months");
            }

            flag.Set();
        };

        await _client.SimulateMessagesAsync(
            $"@badge-info=subscriber/1;badges=subscriber/1,sub-gifter/12;color=#121212;" +
            $"display-name={DUMMY_USERNAME};emotes=;flags=;id={NewGuid};login={DUMMY_USERNAME};mod=0;msg-id=emotelevelingchestshare;" +
            $"msg-param-emote-id-0=emotesv2_202cb962ac59075b964b07152d234b70;msg-param-emote-id-1=emotesv2_900150983cd24fb0d6963f7d28e17f72;" +
            $"msg-param-emote-rarity-0=4;msg-param-emote-rarity-1=4;msg-param-emote-token-0={unlockedEmotes[0]};msg-param-emote-token-1={unlockedEmotes[1]};" +
            $@"room-id=00000000;subscriber=1;system-msg=Opened\sa\schest\sand\sgot\s2\semote(s)!;tmi-sent-ts=1656969696969;" +
            $"user-id={DUMMY_USER_ID};user-type=;vip=0 :tmi.twitch.tv {KnownCommands.USERNOTICE} #{DUMMY_CHANNEL}"
        );

        Assert.That(flag.Wait(), Is.True, "All event was not raised!");
    }
}