using MediaBrowser.Model.Plugins;

namespace Jellyfin.Plugin.ContinueWatching.Configuration;

public class PluginConfiguration : BasePluginConfiguration
{
    public bool HideNextUp { get; set; } = true;
}
