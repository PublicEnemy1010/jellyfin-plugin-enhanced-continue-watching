using System;

namespace Jellyfin.Plugin.ContinueWatching.Domain;

public abstract class Cursor
{
    public Guid UserId { get; }
    public Guid ItemId { get; }

    public long PositionTicks { get; private set; }

    public DateTimeOffset CreatedAt { get; }

    public DateTimeOffset UpdatedAt { get; private set; }

    public bool Finished { get; private set; }

    public bool Dirty { get; private set; }

    protected Cursor(
        Guid userId,
        Guid itemId,
        long positionTicks,
        DateTimeOffset createdAt,
        DateTimeOffset updatedAt,
        bool dirty)
    {
        UserId = userId;
        ItemId = itemId;
        PositionTicks = positionTicks;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
        Dirty = dirty;
    }

    protected void UpdatePosition(long positionTicks, DateTimeOffset at)
    {
        PositionTicks = positionTicks;
        UpdatedAt = at;
        Dirty = true;
    }

    protected void SetFinished(bool finished)
    {
        Finished = finished;
        Dirty = true;
    }

    protected void MarkChanged(long positionTicks)
    {
        PositionTicks = positionTicks;
        Dirty = true;
    }

    internal void MarkPersisted() => Dirty = false;
}
