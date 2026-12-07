namespace SunamoWpf.Controls.ToggleSwitch.Assets;

/// <summary>
/// Fonts of the toggle switch styles.
/// </summary>
public sealed class FontsDictionary : ResourceDictionary
{
    public FontsDictionary()
    {
        this["HeaderFontFamily"] = new FontFamily(new Uri("pack://application:,,,/SunamoWpf.ToggleSwitch;component/Controls/ToggleSwitch/Assets/"), "/Demo;component/Fonts/#Helvetica Neue LT Com");
        this["ContentFontFamily"] = new FontFamily("Segoe UI, Lucida Sans Unicode, Verdana");
        this["NavigationFontSize"] = 32.0;
    }
}
