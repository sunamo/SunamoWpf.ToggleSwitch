using System.Windows.Data;
using System.Windows.Shapes;
using SunamoWpf.Controls.ToggleSwitch.Templating;
using static SunamoWpf.Controls.ToggleSwitch.Templating.SwitchElements;
using static SunamoWpf.Controls.ToggleSwitch.Templating.TemplateBuilder;
using Path = System.Windows.Shapes.Path;

namespace SunamoWpf.Controls.ToggleSwitch.WPF.Themes;

/// <summary>
/// Default styles of the borders and of the horizontal toggle switch.
/// </summary>
public sealed class GenericDictionary : ResourceDictionary
{
    public GenericDictionary()
    {
        this[typeof(ClippingBorder)] = CreateClippingBorderStyle();
        this[typeof(InnerGlowBorder)] = CreateInnerGlowBorderStyle();
        this[typeof(OuterGlowBorder)] = CreateOuterGlowBorderStyle();

        var presenterContentTemplate = CreatePresenterContentTemplate();
        var horizontalThumbTemplate = CreateHorizontalThumbTemplate();
        var horizontalToggleSwitchTemplate = CreateHorizontalToggleSwitchTemplate();
        this["PresenterContentTemplate"] = presenterContentTemplate;
        this["HorizontalThumbTemplate"] = horizontalThumbTemplate;
        this["HorizontalToggleSwitchTemplate"] = horizontalToggleSwitchTemplate;
        this[typeof(HorizontalToggleSwitch)] = CreateHorizontalToggleSwitchStyle(presenterContentTemplate, horizontalThumbTemplate, horizontalToggleSwitchTemplate);
    }

    private static Style CreateClippingBorderStyle()
    {
        FrameworkElementFactory ClippedLayer(string controlName, string clipName)
        {
            return Element<ContentControl>(controlName)
                .Set(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Stretch)
                .Set(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Stretch)
                .Set(Control.HorizontalContentAlignmentProperty, HorizontalAlignment.Stretch)
                .Set(Control.VerticalContentAlignmentProperty, VerticalAlignment.Stretch)
                .Set(Control.IsTabStopProperty, false)
                .Set(UIElement.FocusableProperty, false)
                .Init(element =>
                {
                    var clip = new RectangleGeometry();
                    element.Clip = clip;
                    TemplateParts.Register(element, clipName, clip);
                });
        }

        var border = Element<Border>("PART_Border")
            .FromParent(Border.BackgroundProperty, Control.BackgroundProperty)
            .FromParent(Border.BorderBrushProperty, Control.BorderBrushProperty)
            .FromParent(Border.BorderThicknessProperty, Control.BorderThicknessProperty)
            .FromParent(Border.CornerRadiusProperty, ClippingBorder.CornerRadiusProperty)
            .Add(Element<Grid>().Add(
                ClippedLayer("PART_TopLeftContentControl", "PART_TopLeftClip").Add(
                    ClippedLayer("PART_TopRightContentControl", "PART_TopRightClip").Add(
                        ClippedLayer("PART_BottomRightContentControl", "PART_BottomRightClip").Add(
                            ClippedLayer("PART_BottomLeftContentControl", "PART_BottomLeftClip").Add(
                                Element<ContentPresenter>().FromParent(FrameworkElement.MarginProperty, Control.PaddingProperty)))))));

        return new Style(typeof(ClippingBorder))
            .With(ClippingBorder.ClipContentProperty, true)
            .With(Control.IsTabStopProperty, false)
            .With(UIElement.FocusableProperty, false)
            .With(Control.TemplateProperty, Template<ClippingBorder>(border));
    }

    private static Style CreateInnerGlowBorderStyle()
    {
        FrameworkElementFactory Glow(string name, Point start, Point end)
        {
            return Element<Border>(name)
                .Set(Panel.ZIndexProperty, 0)
                .Set(UIElement.IsHitTestVisibleProperty, false)
                .FromParent(UIElement.OpacityProperty, InnerGlowBorder.InnerGlowOpacityProperty)
                .Init(element =>
                {
                    var brush = Gradient(start, end, ("#FF000000", 0), ("#00000000", 1));
                    ((Border)element).Background = brush;
                    TemplateParts.Register(element, name + "Stop0", brush.GradientStops[0]);
                    TemplateParts.Register(element, name + "Stop1", brush.GradientStops[1]);
                });
        }

        var border = Element<ClippingBorder>()
            .FromParent(Control.BackgroundProperty, Control.BackgroundProperty)
            .FromParent(Control.BorderBrushProperty, Control.BorderBrushProperty)
            .FromParent(Control.BorderThicknessProperty, Control.BorderThicknessProperty)
            .FromParent(ClippingBorder.ClipContentProperty, InnerGlowBorder.ClipContentProperty)
            .FromParent(ClippingBorder.CornerRadiusProperty, InnerGlowBorder.CornerRadiusProperty)
            .Add(Element<Grid>().Add(
                Element<ContentPresenter>()
                    .FromParent(FrameworkElement.MarginProperty, Control.PaddingProperty)
                    .FromParent(Panel.ZIndexProperty, InnerGlowBorder.ContentZIndexProperty),
                Glow("PART_LeftGlow", new Point(0, 0.5), new Point(1, 0.5))
                    .Set(FrameworkElement.WidthProperty, 10.0)
                    .Set(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Left)
                    .Set(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Stretch),
                Glow("PART_TopGlow", new Point(0.5, 0), new Point(0.5, 1))
                    .Set(FrameworkElement.HeightProperty, 10.0)
                    .Set(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Stretch)
                    .Set(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Top),
                Glow("PART_RightGlow", new Point(1, 0.5), new Point(0, 0.5))
                    .Set(FrameworkElement.WidthProperty, 10.0)
                    .Set(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Right)
                    .Set(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Stretch),
                Glow("PART_BottomGlow", new Point(0.5, 1), new Point(0.5, 0))
                    .Set(FrameworkElement.HeightProperty, 10.0)
                    .Set(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Stretch)
                    .Set(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Bottom)));

        return new Style(typeof(InnerGlowBorder))
            .With(InnerGlowBorder.InnerGlowSizeProperty, new Thickness(10, 10, 10, 10))
            .With(InnerGlowBorder.InnerGlowOpacityProperty, 0.5)
            .With(InnerGlowBorder.InnerGlowColorProperty, ColorOf("#ff000000"))
            .With(InnerGlowBorder.ClipContentProperty, true)
            .With(InnerGlowBorder.ContentZIndexProperty, 0)
            .With(Control.BackgroundProperty, Solid("#ffffffff"))
            .With(Control.BorderBrushProperty, Solid("#ff000000"))
            .With(Control.BorderThicknessProperty, new Thickness(1, 1, 1, 1))
            .With(Control.IsTabStopProperty, false)
            .With(UIElement.FocusableProperty, false)
            .With(Control.TemplateProperty, Template<InnerGlowBorder>(border));
    }

    private static Style CreateOuterGlowBorderStyle()
    {
        var glow = Element<Border>("PART_OuterGlowBorder")
            .Set(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Stretch)
            .Set(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Stretch)
            .FromParent(Border.CornerRadiusProperty, OuterGlowBorder.ShadowCornerRadiusProperty)
            .Set(UIElement.IsHitTestVisibleProperty, false)
            .FromParent(UIElement.OpacityProperty, OuterGlowBorder.OuterGlowOpacityProperty)
            .Init(element =>
            {
                var vertical = Gradient(new Point(0.5, 0), new Point(0.5, 1),
                    ("#00000000", 0), ("#ff000000", 0.1), ("#ff000000", 0.9), ("#00000000", 1));
                var horizontal = Gradient(new Point(0.0, 0.5), new Point(1.0, 0.5),
                    ("#00000000", 0), ("#FF000000", 0.1), ("#FF000000", 0.9), ("#00000000", 1));
                var border = (Border)element;
                border.Background = vertical;
                border.OpacityMask = horizontal;
                TemplateParts.Register(element, "PART_ShadowOuterStop1", vertical.GradientStops[0]);
                TemplateParts.Register(element, "PART_ShadowVertical1", vertical.GradientStops[1]);
                TemplateParts.Register(element, "PART_ShadowVertical2", vertical.GradientStops[2]);
                TemplateParts.Register(element, "PART_ShadowOuterStop2", vertical.GradientStops[3]);
                TemplateParts.Register(element, "PART_ShadowHorizontal1", horizontal.GradientStops[1]);
                TemplateParts.Register(element, "PART_ShadowHorizontal2", horizontal.GradientStops[2]);
            });

        var content = Element<ClippingBorder>()
            .FromParent(Control.BackgroundProperty, Control.BackgroundProperty)
            .FromParent(Control.BorderBrushProperty, Control.BorderBrushProperty)
            .FromParent(Control.BorderThicknessProperty, Control.BorderThicknessProperty)
            .FromParent(ClippingBorder.ClipContentProperty, OuterGlowBorder.ClipContentProperty)
            .FromParent(ClippingBorder.CornerRadiusProperty, OuterGlowBorder.CornerRadiusProperty)
            .FromParent(Control.PaddingProperty, Control.PaddingProperty)
            .Add(Element<ContentPresenter>());

        return new Style(typeof(OuterGlowBorder))
            .With(OuterGlowBorder.OuterGlowSizeProperty, 10.0)
            .With(OuterGlowBorder.OuterGlowOpacityProperty, 0.5)
            .With(OuterGlowBorder.OuterGlowColorProperty, ColorOf("#ff000000"))
            .With(OuterGlowBorder.ClipContentProperty, true)
            .With(Control.BackgroundProperty, Solid("#ffffffff"))
            .With(Control.BorderBrushProperty, Solid("#ff000000"))
            .With(Control.BorderThicknessProperty, new Thickness(1))
            .With(Control.IsTabStopProperty, false)
            .With(UIElement.FocusableProperty, false)
            .With(Control.TemplateProperty, Template<OuterGlowBorder>(Element<Grid>().Add(glow, content)));
    }

    private static ControlTemplate CreatePresenterContentTemplate()
    {
        var viewbox = Element<Viewbox>()
            .FromParent(FrameworkElement.MarginProperty, Control.PaddingProperty)
            .Set(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Stretch)
            .Set(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Stretch)
            .Set(Viewbox.StretchDirectionProperty, StretchDirection.DownOnly)
            .Add(Element<ContentPresenter>()
                .FromParent(FrameworkElement.HorizontalAlignmentProperty, Control.HorizontalContentAlignmentProperty)
                .FromParent(FrameworkElement.VerticalAlignmentProperty, Control.VerticalContentAlignmentProperty)
                .FromParent(ContentPresenter.ContentProperty, ContentControl.ContentProperty));

        return Template<ContentControl>(viewbox);
    }

    private static ControlTemplate CreateHorizontalThumbTemplate()
    {
        var arrow = Element<Path>("path")
            .Set(Path.DataProperty, Geometry.Parse("M3.6,2.6 L10,2.6 L10,6.6 L3.6,6.6 z M10,0 L15.5,4.6 L10,9.4 z"))
            .Set(Shape.FillProperty, Solid("#AA767676"))
            .Set(Shape.StretchProperty, Stretch.Fill)
            .Set(Shape.StrokeThicknessProperty, 0.0)
            .Set(UIElement.RenderTransformOriginProperty, new Point(0.5, 0.5))
            .Set(FrameworkElement.MarginProperty, new Thickness(7, 5, 7, 5))
            .Init(element => element.RenderTransform = new ScaleTransform());

        var glow = Element<OuterGlowBorder>()
            .Set(Control.BackgroundProperty, Brushes.Transparent)
            .Set(Control.BorderThicknessProperty, new Thickness(0))
            .Set(OuterGlowBorder.CornerRadiusProperty, new CornerRadius(4))
            .Set(OuterGlowBorder.OuterGlowColorProperty, Colors.Black)
            .Set(OuterGlowBorder.OuterGlowOpacityProperty, 0.15)
            .Set(OuterGlowBorder.OuterGlowSizeProperty, 4.0)
            .Set(OuterGlowBorder.ShadowCornerRadiusProperty, new CornerRadius(8))
            .Add(Element<Grid>().Add(
                Element<ClippingBorder>("Background")
                    .Set(Control.BackgroundProperty, Brushes.White)
                    .FromParent(Control.BorderBrushProperty, Control.BorderBrushProperty)
                    .FromParent(Control.BorderThicknessProperty, Control.BorderThicknessProperty)
                    .Set(ClippingBorder.CornerRadiusProperty, new CornerRadius(4))
                    .Add(Element<Border>()
                        .Set(Border.BorderBrushProperty, Solid("#FFEBEBEB"))
                        .Set(Border.BorderThicknessProperty, new Thickness(1))
                        .Set(Border.CornerRadiusProperty, new CornerRadius(3))
                        .FromParent(Border.BackgroundProperty, Control.BackgroundProperty)
                        .Add(arrow)),
                Element<ClippingBorder>("BackgroundAnimation")
                    .Set(Control.BackgroundProperty, Brushes.Black)
                    .Set(Control.BorderBrushProperty, Brushes.Black)
                    .FromParent(Control.BorderThicknessProperty, Control.BorderThicknessProperty)
                    .Set(ClippingBorder.CornerRadiusProperty, new CornerRadius(4))
                    .Set(UIElement.OpacityProperty, 0.0),
                Overlay("FocusVisualElement", 4)
                    .Set(FrameworkElement.MarginProperty, new Thickness(1))
                    .Set(UIElement.IsHitTestVisibleProperty, true)
                    .Set(Shape.StrokeThicknessProperty, 1.0),
                Overlay("DisabledVisualElement", 4)
                    .Set(Shape.FillProperty, Solid("#FFFFFFFF"))
                    .Set(UIElement.IsHitTestVisibleProperty, false)));

        var grid = Element<Grid>()
            .Set(Panel.BackgroundProperty, Brushes.Transparent)
            .States(() => new[]
            {
                ThumbCommonStates(),
                ThumbFocusStates(),
                Group("CheckStates",
                    State("Unchecked"),
                    State("Checked", new DoubleAnimation { Duration = new Duration(TimeSpan.Zero), To = -1 }
                        .Targeting("path", new PropertyPath("(0).(1)", UIElement.RenderTransformProperty, ScaleTransform.ScaleXProperty))))
            })
            .Add(glow);

        return Template<Thumb>(grid);
    }

    private static ControlTemplate CreateHorizontalToggleSwitchTemplate()
    {
        FrameworkElementFactory Label(string name, DependencyProperty content, DependencyProperty foreground)
        {
            return Element<ContentControl>(name)
                .FromParent(FrameworkElement.MarginProperty, Control.PaddingProperty)
                .FromParent(FrameworkElement.HorizontalAlignmentProperty, Control.HorizontalContentAlignmentProperty)
                .FromParent(FrameworkElement.VerticalAlignmentProperty, Control.VerticalContentAlignmentProperty)
                .FromParent(ContentControl.ContentProperty, content)
                .FromParent(Control.FontFamilyProperty, Control.FontFamilyProperty)
                .FromParent(Control.FontSizeProperty, Control.FontSizeProperty)
                .FromParent(Control.ForegroundProperty, foreground)
                .FromParent(Control.HorizontalContentAlignmentProperty, Control.HorizontalContentAlignmentProperty)
                .Set(Control.IsTabStopProperty, false)
                .FromParent(Control.TemplateProperty, ToggleSwitchBase.ContentTemplateProperty)
                .FromParent(Control.VerticalContentAlignmentProperty, Control.VerticalContentAlignmentProperty)
                .Set(UIElement.FocusableProperty, false);
        }

        var track = Element<Grid>("SwitchTrack")
            .Bind(FrameworkElement.HeightProperty, HeightOf("ActualSizeProxy"))
            .Set(FrameworkElement.MarginProperty, new Thickness(0, -1, 0, 0))
            .Set(FrameworkElement.CursorProperty, Cursors.Hand)
            .Add(Element<StackPanel>()
                .Set(StackPanel.OrientationProperty, Orientation.Horizontal)
                .Add(
                    Element<Border>()
                        .Set(FrameworkElement.MarginProperty, new Thickness(-1, 0, 0, 0))
                        .FromParent(Border.BackgroundProperty, ToggleSwitchBase.CheckedBackgroundProperty)
                        .Set(Border.PaddingProperty, new Thickness(1, 0, 0, 0))
                        .Add(Label("SwitchChecked", ToggleSwitchBase.CheckedContentProperty, ToggleSwitchBase.CheckedForegroundProperty)
                            .Set(Control.PaddingProperty, new Thickness(0, 0, 22, 0))),
                    Element<Border>()
                        .Set(FrameworkElement.MarginProperty, new Thickness(-1, 0, 0, 0))
                        .FromParent(Border.BackgroundProperty, ToggleSwitchBase.UncheckedBackgroundProperty)
                        .Add(Label("SwitchUnchecked", ToggleSwitchBase.UncheckedContentProperty, ToggleSwitchBase.UncheckedForegroundProperty))));

        var canvas = Element<Canvas>()
            .FromParent(FrameworkElement.MinWidthProperty, ToggleSwitchBase.ThumbSizeProperty)
            .FromParent(FrameworkElement.MinHeightProperty, Control.FontSizeProperty)
            .Add(
                SizeProxy("ActualSizeProxy", TemplatedParentBinding()).Set(UIElement.IsHitTestVisibleProperty, false),
                track,
                Element<InnerGlowBorder>()
                    .Bind(FrameworkElement.WidthProperty, WidthOf("ActualSizeProxy"))
                    .Bind(FrameworkElement.HeightProperty, HeightOf("ActualSizeProxy"))
                    .Set(FrameworkElement.MarginProperty, new Thickness(-1, -1, 0, 0))
                    .Set(Control.BackgroundProperty, Solid("#00000000"))
                    .Set(Control.BorderThicknessProperty, new Thickness(0))
                    .Set(InnerGlowBorder.CornerRadiusProperty, new CornerRadius(4))
                    .Set(InnerGlowBorder.InnerGlowColorProperty, Colors.Black)
                    .Set(InnerGlowBorder.InnerGlowOpacityProperty, 0.25)
                    .Set(InnerGlowBorder.InnerGlowSizeProperty, new Thickness(2, 4, 2, 0)),
                Element<Thumb>("SwitchThumb")
                    .FromParent(FrameworkElement.WidthProperty, ToggleSwitchBase.ThumbSizeProperty)
                    .Bind(FrameworkElement.HeightProperty, HeightOf("ActualSizeProxy"))
                    .Set(FrameworkElement.MarginProperty, new Thickness(0, -1, 0, 0))
                    .Set(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Left)
                    .FromParent(Control.BackgroundProperty, ToggleSwitchBase.ThumbBrushProperty)
                    .FromParent(Control.BorderBrushProperty, Control.BorderBrushProperty)
                    .Set(FrameworkElement.CursorProperty, Cursors.Hand)
                    .FromParent(Control.TemplateProperty, ToggleSwitchBase.ThumbTemplateProperty)
                    .Set(Control.IsTabStopProperty, false));

        var grid = Element<Grid>()
            .States(() => new[]
            {
                SwitchCommonStates(),
                SwitchCheckStates(),
                Group("FocusStates", State("Unfocused"), State("Focused"))
            })
            .Add(
                Element<ClippingBorder>("SwitchRoot")
                    .FromParent(Control.BorderBrushProperty, Control.BorderBrushProperty)
                    .Set(Control.BorderThicknessProperty, new Thickness(1))
                    .Set(ClippingBorder.CornerRadiusProperty, new CornerRadius(4))
                    .Add(canvas),
                DisabledOverlay()
                    .Set(Border.CornerRadiusProperty, new CornerRadius(4))
                    .Set(UIElement.IsHitTestVisibleProperty, false));

        return Template<HorizontalToggleSwitch>(grid);
    }

    private static Style CreateHorizontalToggleSwitchStyle(ControlTemplate contentTemplate, ControlTemplate thumbTemplate, ControlTemplate template)
    {
        return new Style(typeof(HorizontalToggleSwitch))
            .With(FrameworkElement.WidthProperty, 88.0)
            .With(FrameworkElement.HeightProperty, 25.0)
            .With(Control.BorderBrushProperty, Solid("#77979797"))
            .With(Control.BorderThicknessProperty, new Thickness(1))
            .With(Control.PaddingProperty, new Thickness(0, 4, 0, 4))
            .With(ToggleSwitchBase.UncheckedForegroundProperty, Brushes.White)
            .With(ToggleSwitchBase.CheckedForegroundProperty, Brushes.White)
            .With(ToggleSwitchBase.ThumbSizeProperty, 40.0)
            .With(Control.FontWeightProperty, FontWeights.SemiBold)
            .With(Control.FontFamilyProperty, new FontFamily("Arial"))
            .With(Control.FontSizeProperty, 13.0)
            .With(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center)
            .With(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center)
            .With(Control.HorizontalContentAlignmentProperty, HorizontalAlignment.Center)
            .With(Control.VerticalContentAlignmentProperty, VerticalAlignment.Center)
            .With(ToggleSwitchBase.ContentTemplateProperty, contentTemplate)
            .With(Control.TemplateProperty, template)
            .With(ToggleSwitchBase.ThumbTemplateProperty, thumbTemplate)
            .With(ToggleSwitchBase.CheckedBackgroundProperty, Vertical(("#FF5EAD09", 1), ("#FF478108", 0)))
            .With(ToggleSwitchBase.UncheckedBackgroundProperty, Vertical(("#FFC80000", 1), ("#FFB00000", 0)))
            .With(ToggleSwitchBase.ThumbBrushProperty, Vertical(("#FFE2E2E2", 1), ("#FFFDFCFD", 0), ("#FFF8F8F8", 0.5), ("#FFE8E8E8", 0.5)));
    }
}
