using Tmds.DBus;

namespace Bitbound.ComputerUseDotnet.ComputerUse.Portal;

/// <summary>
/// org.freedesktop.portal.ScreenCast. RemoteDesktop exposes no SelectSources, so the screen
/// sources an input session needs are selected through this interface on the same session handle.
/// </summary>
[DBusInterface("org.freedesktop.portal.ScreenCast")]
public interface IScreenCast : IDBusObject
{
  Task<ObjectPath> SelectSourcesAsync(ObjectPath sessionHandle, IDictionary<string, object> options);
}
