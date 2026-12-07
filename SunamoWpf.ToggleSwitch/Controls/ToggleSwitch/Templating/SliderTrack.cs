using System.Windows.Data;

namespace SunamoWpf.Controls.ToggleSwitch.Templating;

/// <summary>
/// Slider track which creates its repeat buttons and thumb itself, because a code built template cannot assign them.
/// The template triggers change the thumb through the properties of the track.
/// </summary>
internal sealed class SliderTrack : Track
{
    public static readonly DependencyProperty ThumbStyleProperty = DependencyProperty.Register(
        nameof(ThumbStyle), typeof(Style), typeof(SliderTrack));

    public static readonly DependencyProperty ThumbForegroundProperty = DependencyProperty.Register(
        nameof(ThumbForeground), typeof(Brush), typeof(SliderTrack), new PropertyMetadata(null, OnThumbForegroundChanged));

    public Style? ThumbStyle
    {
        get => (Style?)GetValue(ThumbStyleProperty);
        set => SetValue(ThumbStyleProperty, value);
    }

    public Brush? ThumbForeground
    {
        get => (Brush?)GetValue(ThumbForegroundProperty);
        set => SetValue(ThumbForegroundProperty, value);
    }

    private static void OnThumbForegroundChanged(DependencyObject target, DependencyPropertyChangedEventArgs eventArgs)
    {
        ((SliderTrack)target).ApplyThumbForeground();
    }

    private void ApplyThumbForeground()
    {
        if (Thumb == null)
        {
            return;
        }

        if (ThumbForeground == null)
        {
            Thumb.ClearValue(Control.ForegroundProperty);
        }
        else
        {
            Thumb.Foreground = ThumbForeground;
        }
    }

    /// <summary>Creates the repeat buttons and the thumb of the track.</summary>
    public void CreateParts(Style repeatButtonStyle, Action<Thumb>? setUpThumb = null)
    {
        DecreaseRepeatButton = new RepeatButton { Command = Slider.DecreaseLarge, Style = repeatButtonStyle };
        IncreaseRepeatButton = new RepeatButton { Command = Slider.IncreaseLarge, Style = repeatButtonStyle };

        var thumb = new Thumb { Name = "Thumb" };
        thumb.SetBinding(StyleProperty, new Binding(nameof(ThumbStyle)) { Source = this });
        setUpThumb?.Invoke(thumb);
        Thumb = thumb;
        ApplyThumbForeground();
    }
}
