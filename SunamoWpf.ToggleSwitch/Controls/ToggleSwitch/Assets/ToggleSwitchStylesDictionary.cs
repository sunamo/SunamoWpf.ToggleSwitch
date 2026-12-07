using System.Windows.Data;
using System.Windows.Shapes;
using SunamoWpf.Controls.ToggleSwitch.WPF.Themes;
using static SunamoWpf.Controls.ToggleSwitch.Templating.SwitchElements;
using static SunamoWpf.Controls.ToggleSwitch.Templating.TemplateBuilder;
using Path = System.Windows.Shapes.Path;

namespace SunamoWpf.Controls.ToggleSwitch.Assets;

/// <summary>
/// Named looks of the horizontal toggle switch, their thumbs and the style of the vertical toggle switch.
/// </summary>
public sealed partial class ToggleSwitchStylesDictionary : ResourceDictionary
{
    private readonly IValueConverter _cornerRadiusConverter = new CornerRadiusValueConverter();
    private readonly IValueConverter _scalarConverter = new ScalarValueConverter();

    public ToggleSwitchStylesDictionary()
    {
        MergedDictionaries.Add(new GenericDictionary());

        this["CornerRadiusValueConverter"] = _cornerRadiusConverter;
        this["ScalarConverter"] = _scalarConverter;
        var iPhoneThumbBrush = Vertical(("#FFD8D7D8", 0), ("#FFFDFCFD", 1));
        this["iPhoneThumbBrush"] = iPhoneThumbBrush;

        var engravedContentTemplate = CreateEngravedContentTemplate();
        var brushedThumbTemplate = CreateBrushedThumbTemplate();
        var simpleThumbTemplate = CreateSimpleThumbTemplate();
        var iOs5ThumbTemplate = CreateIos5ThumbTemplate();
        var doubleArrowThumbTemplate = CreateDoubleArrowThumbTemplate();
        var safariThumbTemplate = CreateSafariThumbTemplate();
        var verticalThumbTemplate = CreateVerticalThumbTemplate();
        this["EngravedContentTemplate"] = engravedContentTemplate;
        this["GroovedThumbTemplate"] = CreateGroovedThumbTemplate();
        this["iOS5ThumbTemplate"] = iOs5ThumbTemplate;
        this["BrushedThumbTemplate"] = brushedThumbTemplate;
        this["SimpleThumbTemplate"] = simpleThumbTemplate;
        this["ThumbWithDoubleArrowTemplate"] = doubleArrowThumbTemplate;
        this["RestartThumbTemplate"] = CreateRestartThumbTemplate();
        this["SafariThumbControlTemplate"] = safariThumbTemplate;
        this["VerticalThumbTemplate"] = verticalThumbTemplate;

        this["LightBulbToggleSwitchStyle"] = CreateLightBulbStyle((ControlTemplate)this["PresenterContentTemplate"], brushedThumbTemplate);
        this["SafariSwitchStyle"] = CreateSafariStyle(engravedContentTemplate, (ControlTemplate)this["HorizontalThumbTemplate"], safariThumbTemplate);
        this["MetroToggleSwitchStyle"] = CreateMetroStyle(engravedContentTemplate, doubleArrowThumbTemplate);
        this["iPhoneToggleSwitchStyle"] = CreateIPhoneStyle(engravedContentTemplate, simpleThumbTemplate, iPhoneThumbBrush,
            (ControlTemplate)this["HorizontalToggleSwitchTemplate"]);
        this["iOS5ToggleSwitchStyle"] = CreateIos5Style(engravedContentTemplate, iOs5ThumbTemplate, iPhoneThumbBrush);
        this[typeof(VerticalToggleSwitch)] = CreateVerticalStyle(engravedContentTemplate, verticalThumbTemplate);
    }

    private static ControlTemplate CreateEngravedContentTemplate()
    {
        var text = Element<DropShadowTextBlock>()
            .Set(DropShadowTextBlock.DropShadowColorProperty, ColorOf("#FFF7F7F7"))
            .Set(DropShadowTextBlock.DropShadowOpacityProperty, 0.3)
            .Set(DropShadowTextBlock.DropShadowDistanceProperty, 1.0)
            .Set(DropShadowTextBlock.DropShadowAngleProperty, 90.0)
            .FromParent(FrameworkElement.CursorProperty, FrameworkElement.CursorProperty)
            .FromParent(DropShadowTextBlock.TextProperty, ContentControl.ContentProperty)
            .FromParent(FrameworkElement.HorizontalAlignmentProperty, Control.HorizontalContentAlignmentProperty)
            .FromParent(FrameworkElement.MarginProperty, Control.PaddingProperty)
            .FromParent(FrameworkElement.VerticalAlignmentProperty, Control.VerticalContentAlignmentProperty)
            .SameAsParent(Control.ForegroundProperty, Control.FontFamilyProperty, Control.FontSizeProperty,
                Control.FontWeightProperty, Control.FontStyleProperty, Control.HorizontalContentAlignmentProperty,
                Control.VerticalContentAlignmentProperty)
            .Set(UIElement.FocusableProperty, false)
            .Set(Control.IsTabStopProperty, false);

        return Template<ContentControl>(text);
    }

    private Binding HalfHeightCornerRadius(string proxyName)
    {
        return new Binding("ActualHeightValue")
        {
            ConverterParameter = "0.5",
            Converter = _cornerRadiusConverter,
            ElementName = proxyName
        };
    }

    private Style CreateLightBulbStyle(ControlTemplate contentTemplate, ControlTemplate thumbTemplate)
    {
        FrameworkElementFactory Label(string name, DependencyProperty content, DependencyProperty foreground, double opacity)
        {
            return Element<ContentControl>(name)
                .FromParent(ContentControl.ContentProperty, content)
                .Set(Control.HorizontalContentAlignmentProperty, HorizontalAlignment.Center)
                .Set(Control.VerticalContentAlignmentProperty, VerticalAlignment.Center)
                .FromParent(Control.TemplateProperty, ToggleSwitchBase.ContentTemplateProperty)
                .FromParent(Control.ForegroundProperty, foreground)
                .Set(UIElement.OpacityProperty, opacity)
                .Set(FrameworkElement.CursorProperty, Cursors.Hand)
                .Set(Control.IsTabStopProperty, false);
        }

        var root = Element<ClippingBorder>()
            .FromParent(Control.BorderThicknessProperty, Control.BorderThicknessProperty)
            .Bind(ClippingBorder.CornerRadiusProperty, HalfHeightCornerRadius("LightBulbSwitchSizeProxy"))
            .Set(FrameworkElement.MarginProperty, new Thickness(0))
            .Set(Control.IsTabStopProperty, false)
            .Set(Control.BorderBrushProperty, Vertical(("#AA373737", 0), ("#AAF9F9F9", 1)))
            .Add(Element<Grid>("SwitchRoot")
                .Set(FrameworkElement.CursorProperty, Cursors.Hand)
                .Add(
                    Element<InnerGlowBorder>("innerGlowBorder")
                        .Set(InnerGlowBorder.InnerGlowColorProperty, Colors.Black)
                        .Set(InnerGlowBorder.InnerGlowOpacityProperty, 0.5)
                        .Set(Control.BorderThicknessProperty, new Thickness(0))
                        .Set(Control.BorderBrushProperty, null)
                        .Set(Control.ForegroundProperty, null)
                        .Set(InnerGlowBorder.InnerGlowSizeProperty, new Thickness(0, 5, 0, 0))
                        .Set(Control.IsTabStopProperty, false)
                        .Set(Control.BackgroundProperty, Gradient(new Point(0, 0), new Point(1, 1), ("#AA333333", 0), ("#77DDDDDD", 1))),
                    Element<Canvas>("SwitchTrack")
                        .Set(FrameworkElement.CursorProperty, Cursors.Hand)
                        .FromParent(FrameworkElement.HeightProperty, ToggleSwitchBase.ThumbSizeProperty)
                        .FromParent(FrameworkElement.MinWidthProperty, ToggleSwitchBase.ThumbSizeProperty)
                        .FromParent(FrameworkElement.MinHeightProperty, ToggleSwitchBase.ThumbSizeProperty)
                        .Add(Element<Thumb>("SwitchThumb")
                            .FromParent(FrameworkElement.WidthProperty, ToggleSwitchBase.ThumbSizeProperty)
                            .FromParent(FrameworkElement.HeightProperty, ToggleSwitchBase.ThumbSizeProperty)
                            .FromParent(Control.BackgroundProperty, ToggleSwitchBase.ThumbBrushProperty)
                            .FromParent(Control.TemplateProperty, ToggleSwitchBase.ThumbTemplateProperty)
                            .Set(Control.BorderThicknessProperty, new Thickness(0)))));

        VisualState Labels(string name, string dimmed, string highlighted)
        {
            return State(name, Fade(dimmed, 0.5), Fade(highlighted, 0.99));
        }

        var grid = Element<Grid>()
            .States(() => new[]
            {
                SwitchCommonStates(),
                SwitchCheckStates(
                    Labels("Checked", "SwitchUncheckedLabel", "SwitchCheckedLabel"),
                    Labels("Unchecked", "SwitchCheckedLabel", "SwitchUncheckedLabel"),
                    Labels("DraggingChecked", "SwitchUncheckedLabel", "SwitchCheckedLabel"),
                    Labels("DraggingUnchecked", "SwitchCheckedLabel", "SwitchUncheckedLabel")),
                Group("FocusStates", State("Unfocused"), State("Focused"))
            })
            .Add(
                Element<ColumnDefinition>().Set(ColumnDefinition.WidthProperty, GridLength.Auto),
                Element<ColumnDefinition>().Set(ColumnDefinition.WidthProperty, new GridLength(1, GridUnitType.Star)),
                Element<ColumnDefinition>().Set(ColumnDefinition.WidthProperty, GridLength.Auto),
                Label("SwitchUncheckedLabel", ToggleSwitchBase.UncheckedContentProperty, ToggleSwitchBase.UncheckedForegroundProperty, 0.99)
                    .Set(UIElement.FocusableProperty, false),
                Element<Grid>()
                    .Set(Grid.ColumnProperty, 1)
                    .Add(
                        SizeProxy("LightBulbSwitchSizeProxy", new Binding { RelativeSource = RelativeSource.TemplatedParent }),
                        root,
                        DisabledOverlay().Bind(Border.CornerRadiusProperty, HalfHeightCornerRadius("LightBulbSwitchSizeProxy"))),
                Label("SwitchCheckedLabel", ToggleSwitchBase.CheckedContentProperty, ToggleSwitchBase.CheckedForegroundProperty, 0.985)
                    .Set(Grid.ColumnProperty, 2));

        return new Style(typeof(HorizontalToggleSwitch))
            .With(Control.BorderThicknessProperty, new Thickness(1))
            .With(FrameworkElement.WidthProperty, 130.0)
            .With(FrameworkElement.HeightProperty, double.NaN)
            .With(ToggleSwitchBase.ThumbSizeProperty, 22.0)
            .With(ToggleSwitchBase.ContentTemplateProperty, contentTemplate)
            .With(ToggleSwitchBase.ThumbTemplateProperty, thumbTemplate)
            .With(Control.TemplateProperty, Template<HorizontalToggleSwitch>(grid));
    }

    private static Style CreateSafariStyle(ControlTemplate contentTemplate, ControlTemplate thumbTemplate, ControlTemplate safariThumbTemplate)
    {
        FrameworkElementFactory Label(string name, DependencyProperty content, DependencyProperty foreground, Thickness padding)
        {
            return Element<ContentControl>(name)
                .FromParent(ContentControl.ContentProperty, content)
                .Set(Control.HorizontalContentAlignmentProperty, HorizontalAlignment.Center)
                .Set(Control.VerticalContentAlignmentProperty, VerticalAlignment.Center)
                .FromParent(Control.TemplateProperty, ToggleSwitchBase.ContentTemplateProperty)
                .FromParent(Control.ForegroundProperty, foreground)
                .Set(Control.IsTabStopProperty, false)
                .Set(Control.PaddingProperty, padding)
                .SameAsParent(Control.FontWeightProperty, Control.FontSizeProperty, Control.FontFamilyProperty, Control.FontStyleProperty)
                .Set(FrameworkElement.CursorProperty, Cursors.Hand)
                .Set(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center)
                .Set(UIElement.FocusableProperty, false);
        }

        var grid = Element<Grid>()
            .States(() => new[] { SwitchCommonStates(), SwitchCheckStates() })
            .Add(
                Element<ColumnDefinition>().Set(ColumnDefinition.WidthProperty, GridLength.Auto),
                Element<ColumnDefinition>().Set(ColumnDefinition.WidthProperty, new GridLength(1, GridUnitType.Star)),
                Element<ColumnDefinition>().Set(ColumnDefinition.WidthProperty, GridLength.Auto),
                SizeProxy("ActualSizeProxy", TemplatedParentBinding()).Set(UIElement.IsHitTestVisibleProperty, false),
                Label("OffLabel", ToggleSwitchBase.UncheckedContentProperty, ToggleSwitchBase.UncheckedForegroundProperty, new Thickness(0, 0, 6, 0)),
                Element<ClippingBorder>("SwitchRoot")
                    .FromParent(Control.BorderBrushProperty, Control.BorderBrushProperty)
                    .FromParent(Control.BorderThicknessProperty, Control.BorderThicknessProperty)
                    .Set(ClippingBorder.CornerRadiusProperty, new CornerRadius(2))
                    .Set(Control.IsTabStopProperty, false)
                    .Set(Grid.ColumnProperty, 1)
                    .FromParent(Control.BackgroundProperty, Control.BackgroundProperty)
                    .Set(FrameworkElement.CursorProperty, Cursors.Hand)
                    .Add(Element<Canvas>("SwitchTrack")
                        .Set(FrameworkElement.CursorProperty, Cursors.Hand)
                        .FromParent(FrameworkElement.HeightProperty, FrameworkElement.HeightProperty)
                        .Set(FrameworkElement.MarginProperty, new Thickness(0, -1, 0, 0))
                        .Add(Element<Thumb>("SwitchThumb")
                            .FromParent(Control.BackgroundProperty, ToggleSwitchBase.ThumbBrushProperty)
                            .Set(Control.TemplateProperty, safariThumbTemplate)
                            .Set(FrameworkElement.CursorProperty, Cursors.Hand)
                            .Bind(FrameworkElement.HeightProperty, new Binding("ActualHeightValue") { ElementName = "ActualSizeProxy" })
                            .FromParent(FrameworkElement.WidthProperty, ToggleSwitchBase.ThumbSizeProperty)
                            .Set(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Left)
                            .Set(Control.IsTabStopProperty, false))),
                Label("OnLabel", ToggleSwitchBase.CheckedContentProperty, ToggleSwitchBase.CheckedForegroundProperty, new Thickness(6, 0, 0, 0))
                    .Set(Grid.ColumnProperty, 2),
                DisabledOverlay()
                    .Set(Border.CornerRadiusProperty, new CornerRadius(4))
                    .Set(FrameworkElement.HeightProperty, 27.0)
                    .Set(Grid.ColumnProperty, 1));

        return new Style(typeof(HorizontalToggleSwitch))
            .With(FrameworkElement.WidthProperty, 120.0)
            .With(FrameworkElement.HeightProperty, 20.0)
            .With(Control.BorderBrushProperty, Solid("#FF6C6C6C"))
            .With(Control.BorderThicknessProperty, new Thickness(1))
            .With(Control.PaddingProperty, new Thickness(0, 4, 0, 4))
            .With(ToggleSwitchBase.UncheckedForegroundProperty, Solid("#FF3C3C3C"))
            .With(ToggleSwitchBase.CheckedForegroundProperty, Solid("#FF3C3C3C"))
            .With(Control.FontSizeProperty, 12.0)
            .With(ToggleSwitchBase.ThumbSizeProperty, 30.0)
            .With(ToggleSwitchBase.ContentTemplateProperty, contentTemplate)
            .With(ToggleSwitchBase.ThumbTemplateProperty, thumbTemplate)
            .With(Control.BackgroundProperty, Vertical(("#FF656565", 0), ("#FFA5A5A5", 1), ("#FF797979", 0.095)))
            .With(ToggleSwitchBase.ThumbBrushProperty, Vertical(("#FFE1E1E1", 1), ("#FFFBFBFB", 0)))
            .With(Control.TemplateProperty, Template<HorizontalToggleSwitch>(grid));
    }

    /// <summary>The sliding part of the Metro and iOS 5 looks: checked and unchecked label side by side.</summary>
    private static FrameworkElementFactory SlidingTrack(Func<string, DependencyProperty, DependencyProperty, FrameworkElementFactory> label)
    {
        var checkedBorder = Element<Border>()
            .FromParent(Border.BackgroundProperty, ToggleSwitchBase.CheckedBackgroundProperty)
            .Set(FrameworkElement.MarginProperty, new Thickness(-1, 0, 0, 0))
            .Set(Border.PaddingProperty, new Thickness(1, 0, 0, 0))
            .Add(label("SwitchChecked", ToggleSwitchBase.CheckedContentProperty, ToggleSwitchBase.CheckedForegroundProperty));

        return Element<Grid>("SwitchTrack")
            .Set(FrameworkElement.CursorProperty, Cursors.Hand)
            .Bind(FrameworkElement.HeightProperty, HeightOf("ActualSizeProxy"))
            .Set(FrameworkElement.MarginProperty, new Thickness(0, -1, 0, 0))
            .Add(Element<StackPanel>()
                .Set(StackPanel.OrientationProperty, Orientation.Horizontal)
                .Add(
                    checkedBorder,
                    Element<Border>()
                        .FromParent(Border.BackgroundProperty, ToggleSwitchBase.UncheckedBackgroundProperty)
                        .Set(FrameworkElement.MarginProperty, new Thickness(-1, 0, 0, 0))
                        .Add(label("SwitchUnchecked", ToggleSwitchBase.UncheckedContentProperty, ToggleSwitchBase.UncheckedForegroundProperty))));
    }

    private static FrameworkElementFactory SlidingLabel(string name, DependencyProperty content, DependencyProperty foreground)
    {
        return Element<ContentControl>(name)
            .FromParent(ContentControl.ContentProperty, content)
            .FromParent(Control.ForegroundProperty, foreground)
            .SameAsParent(Control.FontSizeProperty, Control.FontFamilyProperty)
            .FromParent(FrameworkElement.HorizontalAlignmentProperty, Control.HorizontalContentAlignmentProperty)
            .Set(Control.HorizontalContentAlignmentProperty, HorizontalAlignment.Center)
            .Set(Control.IsTabStopProperty, false)
            .FromParent(FrameworkElement.MarginProperty, Control.PaddingProperty)
            .FromParent(Control.TemplateProperty, ToggleSwitchBase.ContentTemplateProperty)
            .FromParent(FrameworkElement.VerticalAlignmentProperty, Control.VerticalContentAlignmentProperty)
            .Set(Control.VerticalContentAlignmentProperty, VerticalAlignment.Center);
    }

    private static Style CreateMetroStyle(ControlTemplate contentTemplate, ControlTemplate thumbTemplate)
    {
        var canvas = Element<Canvas>()
            .FromParent(FrameworkElement.MinWidthProperty, ToggleSwitchBase.ThumbSizeProperty)
            .FromParent(FrameworkElement.MinHeightProperty, Control.FontSizeProperty)
            .Add(
                SizeProxy("ActualSizeProxy", TemplatedParentBinding()),
                SlidingTrack((name, content, foreground) =>
                {
                    var label = SlidingLabel(name, content, foreground);
                    return name == "SwitchChecked" ? label.Set(Control.PaddingProperty, new Thickness(0, 0, 22, 0)) : label;
                }),
                Element<InnerGlowBorder>()
                    .Set(Control.BorderThicknessProperty, new Thickness(0))
                    .Set(Control.BackgroundProperty, Solid("#00000000"))
                    .Set(InnerGlowBorder.CornerRadiusProperty, new CornerRadius(4))
                    .Bind(FrameworkElement.HeightProperty, HeightOf("ActualSizeProxy"))
                    .Set(UIElement.IsHitTestVisibleProperty, false)
                    .Set(Control.IsTabStopProperty, false)
                    .Set(InnerGlowBorder.InnerGlowOpacityProperty, 0.25)
                    .Set(InnerGlowBorder.InnerGlowColorProperty, Colors.Black)
                    .Set(InnerGlowBorder.InnerGlowSizeProperty, new Thickness(2, 4, 2, 0))
                    .Set(FrameworkElement.MarginProperty, new Thickness(-1, -1, 0, 0))
                    .Bind(FrameworkElement.WidthProperty, WidthOf("ActualSizeProxy")),
                Element<Thumb>("SwitchThumb")
                    .FromParent(Control.BorderBrushProperty, Control.BorderBrushProperty)
                    .FromParent(Control.BackgroundProperty, ToggleSwitchBase.ThumbBrushProperty)
                    .Set(FrameworkElement.CursorProperty, Cursors.Hand)
                    .Set(Control.ForegroundProperty, Solid("#FF359CE6"))
                    .Set(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Left)
                    .Bind(FrameworkElement.HeightProperty, HeightOf("ActualSizeProxy"))
                    .Set(Control.IsTabStopProperty, false)
                    .Set(FrameworkElement.MarginProperty, new Thickness(0, -1, 0, 0))
                    .FromParent(Control.TemplateProperty, ToggleSwitchBase.ThumbTemplateProperty)
                    .FromParent(FrameworkElement.WidthProperty, ToggleSwitchBase.ThumbSizeProperty));

        var grid = Element<Grid>()
            .States(() => new[] { SwitchCommonStates(), SwitchCheckStates() })
            .Add(
                Element<ClippingBorder>("SwitchRoot")
                    .FromParent(Control.BorderBrushProperty, Control.BorderBrushProperty)
                    .Set(Control.BorderThicknessProperty, new Thickness(1))
                    .Set(ClippingBorder.CornerRadiusProperty, new CornerRadius(2))
                    .Set(Control.IsTabStopProperty, false)
                    .Add(canvas),
                DisabledOverlay().Set(Border.CornerRadiusProperty, new CornerRadius(4)));

        return new Style(typeof(HorizontalToggleSwitch))
            .With(Control.ForegroundProperty, Brushes.White)
            .With(FrameworkElement.WidthProperty, 88.0)
            .With(FrameworkElement.HeightProperty, 28.0)
            .With(Control.BorderBrushProperty, Solid("#FFBEBEBE"))
            .With(Control.BorderThicknessProperty, new Thickness(1))
            .With(Control.PaddingProperty, new Thickness(0, 4, 0, 4))
            .With(ToggleSwitchBase.UncheckedForegroundProperty, Solid("#FF5C5C5C"))
            .With(ToggleSwitchBase.CheckedForegroundProperty, Brushes.White)
            .With(ToggleSwitchBase.ThumbSizeProperty, 42.0)
            .With(Control.FontWeightProperty, FontWeights.SemiBold)
            .With(Control.FontFamilyProperty, new FontFamily("Arial"))
            .With(Control.FontSizeProperty, 12.0)
            .With(Control.HorizontalContentAlignmentProperty, HorizontalAlignment.Center)
            .With(Control.VerticalContentAlignmentProperty, VerticalAlignment.Center)
            .With(ToggleSwitchBase.ContentTemplateProperty, contentTemplate)
            .With(ToggleSwitchBase.ThumbTemplateProperty, thumbTemplate)
            .With(ToggleSwitchBase.CheckedBackgroundProperty, Vertical(("#FF81B5FB", 1), ("#FF5D9FF2", 0.50), ("#FF569BEF", 0.50), ("#FF3772B9", 0)))
            .With(ToggleSwitchBase.UncheckedBackgroundProperty, Vertical(("#FFBBBBBB", 0), ("#FFE1E2E2", 0.5), ("#FFDDDDDD", 0.5), ("White", 1)))
            .With(ToggleSwitchBase.ThumbBrushProperty, Vertical(("#FFD8D7D8", 0), ("#FFFDFCFD", 1)))
            .With(Control.TemplateProperty, Template<HorizontalToggleSwitch>(grid));
    }

    private static Style CreateIPhoneStyle(ControlTemplate contentTemplate, ControlTemplate thumbTemplate, Brush thumbBrush, ControlTemplate template)
    {
        return new Style(typeof(HorizontalToggleSwitch))
            .With(FrameworkElement.WidthProperty, 88.0)
            .With(FrameworkElement.HeightProperty, 27.0)
            .With(Control.BorderBrushProperty, Solid("#AFBEBEBE"))
            .With(ToggleSwitchBase.UncheckedForegroundProperty, Solid("#FF5C5C5C"))
            .With(ToggleSwitchBase.CheckedForegroundProperty, Brushes.White)
            .With(ToggleSwitchBase.ThumbSizeProperty, 42.0)
            .With(Control.FontSizeProperty, 12.0)
            .With(Control.BorderThicknessProperty, new Thickness(1))
            .With(Control.PaddingProperty, new Thickness(0, 4, 0, 4))
            .With(Control.FontWeightProperty, FontWeights.SemiBold)
            .With(Control.FontFamilyProperty, new FontFamily("Arial"))
            .With(Control.FontSizeProperty, 13.0)
            .With(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center)
            .With(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center)
            .With(Control.HorizontalContentAlignmentProperty, HorizontalAlignment.Center)
            .With(Control.VerticalContentAlignmentProperty, VerticalAlignment.Center)
            .With(ToggleSwitchBase.ContentTemplateProperty, contentTemplate)
            .With(ToggleSwitchBase.ThumbTemplateProperty, thumbTemplate)
            .With(ToggleSwitchBase.ThumbBrushProperty, thumbBrush)
            .With(Control.TemplateProperty, template)
            .With(ToggleSwitchBase.CheckedBackgroundProperty, Vertical(("#FF81B5FB", 1), ("#FF5D9FF2", 0.50), ("#FF569BEF", 0.50), ("#FF3772B9", 0)))
            .With(ToggleSwitchBase.UncheckedBackgroundProperty, Vertical(("#FFBBBBBB", 0), ("#FFE1E2E2", 0.5), ("#FFDDDDDD", 0.5), ("White", 1)));
    }

    private Style CreateIos5Style(ControlTemplate contentTemplate, ControlTemplate thumbTemplate, Brush thumbBrush)
    {
        var shine = Element<Rectangle>()
            .Set(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Bottom)
            .Set(Rectangle.RadiusXProperty, 8.0)
            .Set(Rectangle.RadiusYProperty, 8.0)
            .Set(Shape.StrokeThicknessProperty, 0.0)
            .Bind(FrameworkElement.HeightProperty, new Binding("ActualHeightValue")
            {
                ConverterParameter = "0.5",
                Converter = _scalarConverter,
                ElementName = "ActualSizeProxy",
                Mode = BindingMode.OneWay
            })
            .Set(FrameworkElement.MarginProperty, new Thickness(3, 0, 3, 0))
            .Set(Shape.FillProperty, Vertical(("#28FFFFFF", 0), ("#90FFFFFF", 1)));

        var canvas = Element<Canvas>()
            .FromParent(FrameworkElement.MinWidthProperty, ToggleSwitchBase.ThumbSizeProperty)
            .FromParent(FrameworkElement.MinHeightProperty, Control.FontSizeProperty)
            .Add(
                SizeProxy("ActualSizeProxy", TemplatedParentBinding()).Set(UIElement.IsHitTestVisibleProperty, false),
                SlidingTrack(SlidingLabel),
                Element<InnerGlowBorder>()
                    .Set(InnerGlowBorder.InnerGlowSizeProperty, new Thickness(1, 2, 1, 0))
                    .Set(UIElement.IsHitTestVisibleProperty, false)
                    .Set(InnerGlowBorder.InnerGlowOpacityProperty, 0.25)
                    .Set(Control.BorderThicknessProperty, new Thickness(0))
                    .Set(InnerGlowBorder.InnerGlowColorProperty, Colors.Black)
                    .Set(Control.BackgroundProperty, Solid("#00000000"))
                    .Bind(FrameworkElement.HeightProperty, HeightOf("ActualSizeProxy"))
                    .Bind(FrameworkElement.WidthProperty, WidthOf("ActualSizeProxy"))
                    .Set(FrameworkElement.MarginProperty, new Thickness(-1, -1, 0, 0))
                    .Set(Control.IsTabStopProperty, false)
                    .Add(shine),
                Element<Thumb>("SwitchThumb")
                    .FromParent(Control.BackgroundProperty, ToggleSwitchBase.ThumbBrushProperty)
                    .FromParent(Control.TemplateProperty, ToggleSwitchBase.ThumbTemplateProperty)
                    .Set(FrameworkElement.CursorProperty, Cursors.Hand)
                    .Bind(FrameworkElement.HeightProperty, HeightOf("ActualSizeProxy"))
                    .FromParent(FrameworkElement.WidthProperty, ToggleSwitchBase.ThumbSizeProperty)
                    .Set(Control.IsTabStopProperty, false)
                    .FromParent(Control.BorderBrushProperty, Control.BorderBrushProperty)
                    .Set(FrameworkElement.MarginProperty, new Thickness(46, -1, 0, 0))
                    .Set(UIElement.FocusableProperty, false));

        var grid = Element<Grid>()
            .States(() => new[] { SwitchCommonStates(), SwitchCheckStates() })
            .Add(
                Element<ClippingBorder>("SwitchRoot")
                    .FromParent(Control.BorderBrushProperty, Control.BorderBrushProperty)
                    .Bind(ClippingBorder.CornerRadiusProperty, HalfHeightCornerRadius("ActualSizeProxy"))
                    .Set(Control.IsTabStopProperty, false)
                    .Set(Control.BorderThicknessProperty, new Thickness(1))
                    .Add(canvas),
                DisabledOverlay().Bind(Border.CornerRadiusProperty, HalfHeightCornerRadius("ActualSizeProxy")));

        return new Style(typeof(HorizontalToggleSwitch))
            .With(Control.ForegroundProperty, Brushes.White)
            .With(FrameworkElement.WidthProperty, 65.0)
            .With(FrameworkElement.HeightProperty, 24.0)
            .With(Control.BorderBrushProperty, Solid("#AFBEBEBE"))
            .With(Control.BorderThicknessProperty, new Thickness(1))
            .With(Control.PaddingProperty, new Thickness(0, 4, 0, 4))
            .With(ToggleSwitchBase.UncheckedForegroundProperty, Solid("#FF5F5F5F"))
            .With(ToggleSwitchBase.CheckedForegroundProperty, Brushes.White)
            .With(ToggleSwitchBase.ThumbSizeProperty, 24.0)
            .With(Control.FontWeightProperty, FontWeights.SemiBold)
            .With(Control.FontFamilyProperty, new FontFamily("Arial"))
            .With(Control.FontSizeProperty, 12.0)
            .With(ToggleSwitchBase.ContentTemplateProperty, contentTemplate)
            .With(Control.HorizontalContentAlignmentProperty, HorizontalAlignment.Center)
            .With(Control.VerticalContentAlignmentProperty, VerticalAlignment.Center)
            .With(ToggleSwitchBase.ThumbTemplateProperty, thumbTemplate)
            .With(ToggleSwitchBase.ThumbBrushProperty, thumbBrush)
            .With(ToggleSwitchBase.CheckedBackgroundProperty, Vertical(("#FF017FED", 1), ("#FF3772B9", 0)))
            .With(ToggleSwitchBase.UncheckedBackgroundProperty, Vertical(("#FFBBBBBB", 0), ("White", 1)))
            .With(Control.TemplateProperty, Template<HorizontalToggleSwitch>(grid));
    }
}
