using Jellyfin.Database.Implementations.Entities;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Model.Entities;

namespace Jellyfin.Plugin.ContinueWatching.Application.Services.PlayCountService;

public interface IPlayCountService
{
    void RecordPlaybackStart(User user, BaseItem item);

    void Reconcile(User user, BaseItem item, UserItemData data, UserDataSaveReason reason);
}
