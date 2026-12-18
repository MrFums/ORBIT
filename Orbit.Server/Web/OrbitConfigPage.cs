using Microsoft.AspNetCore.Components;
using Orbit.Server.Config;

namespace Orbit.Server.Web;

/// <summary>
/// Base class for every config page. Provides the ConfigService + Cfg accessor and re-renders the
/// page when the config object is swapped out from under it (the AppBar's "Discard all"): the page's
/// bindings otherwise keep showing values from the discarded instance, since Blazor does not re-render
/// a child whose parameters did not change.
/// </summary>
public abstract class OrbitConfigPage : ComponentBase, IDisposable
{
    /// <summary>SPT 5.0: none of the faction mods ORBIT supports on 4.1 (UNTAR, RUAF, Black Division, ISB, Combine
    /// Soldiers, Rogues vs Raiders, Rook and Tombstone) is out for SPT 5.0, so their settings are hidden. They stay in
    /// the config and presets, and the client code still detects the mods: set this true when one is ported.</summary>
    protected const bool ShowFactionMods = false;

    [Inject] protected ConfigService Configs { get; set; } = default!;

    protected OrbitServerConfig Cfg => Configs.Config;

    protected override void OnInitialized() => Configs.ConfigReplaced += OnConfigReplaced;

    private void OnConfigReplaced() => InvokeAsync(StateHasChanged);

    public void Dispose() => Configs.ConfigReplaced -= OnConfigReplaced;
}
