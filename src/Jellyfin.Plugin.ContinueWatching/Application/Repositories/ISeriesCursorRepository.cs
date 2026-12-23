using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Jellyfin.Plugin.ContinueWatching.Domain;

namespace Jellyfin.Plugin.ContinueWatching.Application.Repositories;

public interface ISeriesCursorRepository
{
    Task<SeriesCursor?> TryGet(Guid userId, Guid seriesId);

    Task<IReadOnlyList<SeriesCursor>> GetByEpisodeId(Guid episodeId);

    Task<IReadOnlyList<SeriesCursor>> GetBySeriesId(Guid seriesId);

    Task Add(SeriesCursor cursor);

    Task MoveToSeries(SeriesCursor cursor, Guid seriesId);

    Task SaveChanges();
}