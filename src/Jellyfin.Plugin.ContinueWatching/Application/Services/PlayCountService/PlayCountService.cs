using System;
using System.Threading;
using Jellyfin.Database.Implementations.Entities;
using Jellyfin.Plugin.ContinueWatching.Infrastructure.Repositories;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Library;
using MediaBrowser.Model.Entities;
using Microsoft.Extensions.Logging;
using static Jellyfin.Plugin.ContinueWatching.Infrastructure.Repositories.PlayCountStore;

namespace Jellyfin.Plugin.ContinueWatching.Application.Services.PlayCountService;

/// <summary>
/// Jellyfin raises its own <c>PlayCount</c> when playback <em>starts</em> -- verified on 12.1.0
/// against a pristine item: the <see cref="UserDataSaveReason.PlaybackStart"/> save already
/// carries <c>PlayCount == 1</c>. That save reaches <see cref="Reconcile"/> before
/// <see cref="RecordPlaybackStart"/> runs, so the two must agree on who owns the increment or
/// one viewing lands in the ledger twice.
/// </summary>
public sealed class PlayCountService(
    PlayCountStore store,
    IUserDataManager userDataManager,
    ILogger<PlayCountService> logger) : IPlayCountService
{
    /// <summary>
    /// Jellyfin raises PlaybackStart more than once for a single viewing -- a transcode restart,
    /// a seek that opens a new session, a client reconnecting. Repeats inside this window are the
    /// same viewing, not a rewatch. Measured against the playback-reporting history: 56 of 754
    /// logged events sit within 15 minutes of an earlier start of the same item.
    /// </summary>
    private static readonly TimeSpan IncrementDedupeWindow = TimeSpan.FromMinutes(15);

    public void RecordPlaybackStart(User user, BaseItem item)
    {
        ArgumentNullException.ThrowIfNull(user);
        ArgumentNullException.ThrowIfNull(item);

        var key = new PlayCountKey(user.Id, item.Id);
        (int count, bool incremented) = store.Increment(key, DateTimeOffset.UtcNow, IncrementDedupeWindow);

        if (!incremented)
        {
            return;
        }

        logger.LogDebug("Play count for item {ItemId} raised to {Count} by playback start", item.Id, count);

        UserItemData? data = userDataManager.GetUserData(user, item);
        if (data is null)
        {
            return;
        }

        WriteCount(user, item, data, count);
    }

    public void Reconcile(User user, BaseItem item, UserItemData data, UserDataSaveReason reason)
    {
        ArgumentNullException.ThrowIfNull(user);
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(data);

        var key = new PlayCountKey(user.Id, item.Id);
        PlayCountDto? tracked = store.TryGet(key);

        var now = DateTimeOffset.UtcNow;

        bool duplicateOfCountedViewing =
            tracked is not null
            && tracked.LastCountedUtc is { } lastCounted
            && now - lastCounted < IncrementDedupeWindow
            && data.PlayCount > tracked.Count;

        // A viewing is counted once, at its start. Anything Jellyfin adds while that viewing is
        // still running -- most obviously its +1 when the item finishes -- is that same viewing
        // a second time.
        bool midPlaybackSave =
            tracked is not null
            && reason is UserDataSaveReason.PlaybackProgress or UserDataSaveReason.PlaybackFinished;

        // Marking an item watched is not a viewing, but Jellyfin adds one when the client sends a
        // date, on top of the count this ledger restored after an unwatch.
        bool markedByHand = tracked is not null && reason is UserDataSaveReason.TogglePlayed;

        int ledgerCount;
        if (duplicateOfCountedViewing || midPlaybackSave || markedByHand)
        {
            ledgerCount = tracked!.Count;
        }
        else if (reason == UserDataSaveReason.PlaybackStart)
        {
            ledgerCount = store.RaiseTo(key, data.PlayCount, now);
        }
        else
        {
            ledgerCount = store.RaiseTo(key, data.PlayCount, tracked?.LastCountedUtc);
        }

        if (data.PlayCount == ledgerCount)
        {
            return;
        }

        logger.LogDebug(
            "Play count for item {ItemId} corrected from {SavedCount} to {LedgerCount} on a {Reason} save",
            item.Id,
            data.PlayCount,
            ledgerCount,
            reason);

        WriteCount(user, item, data, ledgerCount);
    }

    private void WriteCount(User user, BaseItem item, UserItemData data, int count)
    {
        if (data.PlayCount == count)
        {
            return;
        }

        data.PlayCount = count;

        using (LedgerWrite.Begin())
        {
            userDataManager.SaveUserData(user, item, data, UserDataSaveReason.UpdateUserData, CancellationToken.None);
        }
    }
}
