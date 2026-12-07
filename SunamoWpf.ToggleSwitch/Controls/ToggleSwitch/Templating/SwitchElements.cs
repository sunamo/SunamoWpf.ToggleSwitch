using System.Windows.Data;
using System.Windows.Shapes;
using static SunamoWpf.Controls.ToggleSwitch.Templating.TemplateBuilder;

namespace SunamoWpf.Controls.ToggleSwitch.Templating;

/// <summary>
/// Elements and visual states shared by the toggle switch and thumb templates.
/// </summary>
internal static class SwitchElements
{
    /// <summary>Common states of a thumb template.</summary>
    public static VisualStateGroup ThumbCommonStates()
    {
        return Group("CommonStates",
            State("Normal"),
            State("MouseOver", Fade("BackgroundAnimation", 0.05)),
            State("Pressed", Fade("BackgroundAnimation", 0.25)),
            State("Disabled", Fade("DisabledVisualElement", .55)));
    }

    /// <summary>Focus states of a thumb template.</summary>
    public static VisualStateGroup ThumbFocusStates()
    {
        return Group("FocusStates",
            State("Focused", Fade("FocusVisualElement", 0.05)),
            State("Unfocused"));
    }

    /// <summary>Check states of a thumb template which does not react to them.</summary>
    public static VisualStateGroup ThumbCheckStates()
    {
        return Group("CheckStates", State("Unchecked"), State("Checked"));
    }

    /// <summary>Common states of a switch template.</summary>
    public static VisualStateGroup SwitchCommonStates()
    {
        return Group("CommonStates",
            State("Normal"),
            State("Disabled", Visible("DisabledOverlay")),
            State("MouseOver"),
            State("Pressed"));
    }

    /// <summary>Check states of a switch template, with the short transitions to the checked and unchecked state.</summary>
    public static VisualStateGroup SwitchCheckStates(params VisualState[] states)
    {
        if (states.Length == 0)
        {
            states = new[] { State("Checked"), State("Unchecked"), State("DraggingChecked"), State("DraggingUnchecked") };
        }

        return Group("CheckStates", states).Transitions(TimeSpan.FromSeconds(0.10), "Unchecked", "Checked");
    }

    /// <summary>Invisible element which publishes the actual size of the element given by the binding.</summary>
    public static FrameworkElementFactory SizeProxy(string name, Binding element)
    {
        return Element<ActualSizePropertyProxy>(name)
            .Bind(ActualSizePropertyProxy.ElementProperty, element)
            .Set(UIElement.VisibilityProperty, Visibility.Collapsed);
    }

    /// <summary>Binding of the size proxy to the templated control.</summary>
    public static Binding TemplatedParentBinding()
    {
        return new Binding { Mode = BindingMode.OneWay, RelativeSource = RelativeSource.TemplatedParent };
    }

    /// <summary>Binding to the height published by a size proxy.</summary>
    public static Binding HeightOf(string proxyName)
    {
        return new Binding("ActualHeightValue") { ElementName = proxyName, Mode = BindingMode.OneWay };
    }

    /// <summary>Binding to the width published by a size proxy.</summary>
    public static Binding WidthOf(string proxyName)
    {
        return new Binding("ActualWidthValue") { ElementName = proxyName, Mode = BindingMode.OneWay };
    }

    /// <summary>Soft shadow around a thumb.</summary>
    public static FrameworkElementFactory ThumbGlow(double size, double opacity, double cornerRadius, double shadowCornerRadius)
    {
        return Element<OuterGlowBorder>()
            .Set(OuterGlowBorder.OuterGlowSizeProperty, size)
            .Set(OuterGlowBorder.OuterGlowOpacityProperty, opacity)
            .Set(Control.BorderThicknessProperty, new Thickness(0))
            .Set(OuterGlowBorder.OuterGlowColorProperty, Colors.Black)
            .Set(Control.BackgroundProperty, Brushes.Transparent)
            .Set(OuterGlowBorder.CornerRadiusProperty, new CornerRadius(cornerRadius))
            .Set(OuterGlowBorder.ShadowCornerRadiusProperty, new CornerRadius(shadowCornerRadius));
    }

    /// <summary>Black layer animated on mouse over and press.</summary>
    public static FrameworkElementFactory BackgroundAnimation(double cornerRadius)
    {
        return Element<ClippingBorder>("BackgroundAnimation")
            .Set(Control.BackgroundProperty, Brushes.Black)
            .Set(UIElement.OpacityProperty, 0.0)
            .FromParent(Control.BorderThicknessProperty, Control.BorderThicknessProperty)
            .Set(Control.BorderBrushProperty, Brushes.Black)
            .Set(ClippingBorder.CornerRadiusProperty, new CornerRadius(cornerRadius));
    }

    /// <summary>Rounded rectangle used for the disabled and focus overlays.</summary>
    public static FrameworkElementFactory Overlay(string name, double radius)
    {
        return Element<Rectangle>(name)
            .Set(UIElement.OpacityProperty, 0.0)
            .Set(Rectangle.RadiusXProperty, radius)
            .Set(Rectangle.RadiusYProperty, radius);
    }

    /// <summary>White overlay of a disabled thumb.</summary>
    public static FrameworkElementFactory DisabledVisual(double radius)
    {
        return Overlay("DisabledVisualElement", radius)
            .Set(Shape.FillProperty, Brushes.White)
            .Set(UIElement.IsHitTestVisibleProperty, false);
    }

    /// <summary>Focus overlay of a thumb.</summary>
    public static FrameworkElementFactory FocusVisual(double radius)
    {
        return Overlay("FocusVisualElement", radius)
            .Set(UIElement.IsHitTestVisibleProperty, false)
            .Set(FrameworkElement.MarginProperty, new Thickness(1))
            .Set(Shape.StrokeThicknessProperty, 1.0);
    }

    /// <summary>Overlay shown over a disabled switch.</summary>
    public static FrameworkElementFactory DisabledOverlay()
    {
        return Element<Border>("DisabledOverlay")
            .Set(Border.BackgroundProperty, Solid("#AAEEEEEE"))
            .Set(UIElement.VisibilityProperty, Visibility.Collapsed);
    }
}
