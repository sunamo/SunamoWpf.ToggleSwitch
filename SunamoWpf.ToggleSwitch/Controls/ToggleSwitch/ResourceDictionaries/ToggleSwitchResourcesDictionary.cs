using SunamoWpf.Controls.ToggleSwitch.Assets;

namespace SunamoWpf.Controls.ToggleSwitch.ResourceDictionaries;

/// <summary>
/// Resources an application needs for the toggle switch.
/// </summary>
public sealed class ToggleSwitchResourcesDictionary : ResourceDictionary
{
    public ToggleSwitchResourcesDictionary()
    {
        MergedDictionaries.Add(new StylesDictionary());
        this["VisibilityConverter"] = new BooleanToVisibilityConverter();
    }
}
