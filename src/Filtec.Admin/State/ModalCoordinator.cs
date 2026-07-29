namespace Filtec.Admin.State;

/// <summary>
/// Tracks open modals so global events (e.g. switching modules in the nav menu) can
/// close them. AntDesign modals render in a body-level portal, so an open modal would
/// otherwise survive navigation and cover the next module — leaving a stuck overlay
/// (and its sticky validation notification) on screen. Each <c>BaseModal</c> registers
/// a close callback while mounted; <c>MainLayout</c> calls <see cref="CloseAll"/> on nav.
/// </summary>
public class ModalCoordinator
{
    private readonly List<Action> _closers = [];

    /// <summary>Register a close callback; dispose the result to unregister.</summary>
    public IDisposable Register(Action close)
    {
        _closers.Add(close);
        return new Unregister(() => _closers.Remove(close));
    }

    /// <summary>Close every registered modal. Callbacks may unregister while running,
    /// so iterate a snapshot.</summary>
    public void CloseAll()
    {
        foreach (var close in _closers.ToArray())
            close();
    }

    private sealed class Unregister(Action dispose) : IDisposable
    {
        public void Dispose() => dispose();
    }
}
