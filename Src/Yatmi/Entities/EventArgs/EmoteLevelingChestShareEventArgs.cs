using System;
using System.Collections.Generic;

namespace Yatmi.Entities.EventArgs;

public class EmoteLevelingChestShareEventArgs : BaseEventArgs
{
    /// <summary>
    /// In which channel this event occurred
    /// </summary>
    public string Channel { get; }

    /// <summary>
    /// Username of the shared notice
    /// </summary>
    public string Username { get; }

    /// <summary>
    /// UserID of the shared notice
    /// </summary>
    public string UserID { get; }

    /// <summary>
    /// The system message text from Twitch
    /// </summary>
    public string SystemMessage { get; }

    /// <summary>
    /// The unlocked emotes
    /// </summary>
    public IReadOnlyList<string> UnlockedEmotes { get; }


    public EmoteLevelingChestShareEventArgs(
        ParsedIrcMessage parsedIrcMessage,
        DateTime timestamp,
        string channel,
        string username,
        string userId,
        string systemMessage,
        IReadOnlyList<string> unlockedEmotes
    )
    : base(
        parsedIrcMessage,
        timestamp
    )
    {
        Channel = channel;
        Username = username;
        UserID = userId;
        SystemMessage = systemMessage;
        UnlockedEmotes = unlockedEmotes;
    }
}