using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Jellyfin.Database.Implementations.Entities;
using MediaBrowser.Controller.Entities.TV;

namespace Jellyfin.Plugin.ContinueWatching.Application.Services.SeriesService;

public interface ISeriesService
{
    Task<Guid?> GetNextEpisodeId(User user, Guid seriesId, Guid episodeId);

    Task<Guid?> GetFirstUnwatchedEpisodeId(User user, Guid seriesId);

    Task<bool> AreAllEarlierEpisodesWatched(User user, Guid seriesId, Guid episodeId);

    IReadOnlyList<Guid> GetSeriesGroup(Guid seriesId);

    Guid? FindOtherCopy(Episode episode);

    string? GetShowKey(Episode episode);
}