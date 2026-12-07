using System.Windows.Media.Effects;
using static SunamoWpf.Controls.ToggleSwitch.Templating.TemplateBuilder;

namespace SunamoWpf.Controls.ToggleSwitch.Assets;

/// <summary>
/// Shared brushes and effects of the toggle switch styles.
/// </summary>
public sealed class BrushesDictionary : ResourceDictionary
{
    public BrushesDictionary()
    {
        this["TextBrush"] = new SolidColorBrush(ColorOf("#FF505050"));
        this["BodyTextColorBrush"] = new SolidColorBrush(ColorOf("#FF313131"));
        this["DisabledWhiteColorBrush"] = new SolidColorBrush(Colors.White);
        this["PageOverlayBrush"] = new SolidColorBrush(ColorOf("#7F000000"));

        this["SliderTrackBrush"] = new SolidColorBrush(ColorOf("#FF9D9D9D"));
        this["HoverHyperlinkBackgroundBrush"] = new SolidColorBrush(ColorOf("#FFF8FBFF"));

        this["DropShadowBrush"] = new DropShadowEffect { Direction = 330, Opacity = 0.3, ShadowDepth = 0, BlurRadius = 6 };
    }
}
