using System;
using System.Collections.Concurrent;
using MediaBrowser.Controller.Entities.TV;

namespace Jellyfin.Plugin.ContinueWatching.Application.Services.CursorService;

public sealed class EpisodeReplacementTracker
{
    private static readonly TimeSpan Lifetime = TimeSpan.FromDays(7);

    private readonly ConcurrentDictionary<(string Show, int Season, int Episode), (Guid ItemId, DateTime RemovedUtc)> removed = new();

    private DateTime nextPruneUtc = DateTime.MinValue;

    public void RecordRemoved(Episode episode, string? showKey)
    {
        if (Key(episode, showKey) is not { } key)
        {
            return;
        }

        Prune();
        removed[key] = (episode.Id, DateTime.UtcNow);
    }

    public Guid? TakeReplaced(Episode episode, string? showKey)
    {
        if (Key(episode, showKey) is not { } key || !removed.TryRemove(key, out var entry))
        {
            return null;
        }

        return DateTime.UtcNow - entry.RemovedUtc <= Lifetime ? entry.ItemId : null;
    }

    public bool IsAwaitingReplacement(Guid itemId)
    {
        DateTime now = DateTime.UtcNow;
        foreach (var (_, entry) in removed)
        {
            if (entry.ItemId == itemId && now - entry.RemovedUtc <= Lifetime)
            {
                return true;
            }
        }

        return false;
    }

    private static (string, int, int)? Key(Episode episode, string? showKey) =>
        episode.ParentIndexNumber is int season
        && episode.IndexNumber is int number
        && !string.IsNullOrEmpty(showKey)
            ? (showKey, season, number)
            : null;

    private void Prune()
    {
        DateTime now = DateTime.UtcNow;
        if (now < nextPruneUtc)
        {
            return;
        }

        nextPruneUtc = now.AddHours(1);
        foreach (var (key, entry) in removed)
        {
            if (now - entry.RemovedUtc > Lifetime)
            {
                removed.TryRemove(key, out _);
            }
        }
    }
}
