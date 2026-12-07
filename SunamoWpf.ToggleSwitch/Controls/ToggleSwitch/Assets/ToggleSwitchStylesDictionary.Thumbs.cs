using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using SunamoWpf.Controls.ToggleSwitch.Templating;
using static SunamoWpf.Controls.ToggleSwitch.Templating.SwitchElements;
using static SunamoWpf.Controls.ToggleSwitch.Templating.TemplateBuilder;
using Path = System.Windows.Shapes.Path;

namespace SunamoWpf.Controls.ToggleSwitch.Assets;

public sealed partial class ToggleSwitchStylesDictionary
{
    private static VisualStateGroup[] DefaultThumbStates()
    {
        return new[] { ThumbCommonStates(), ThumbFocusStates(), ThumbCheckStates() };
    }

    /// <summary>Thumb with a glow, a main face, a press layer and the disabled and focus overlays.</summary>
    private static ControlTemplate CreateGlowThumbTemplate(Func<VisualStateGroup[]> states, double cornerRadius, double shadowCornerRadius, FrameworkElementFactory face)
    {
        var glow = ThumbGlow(4, 0.15, cornerRadius, shadowCornerRadius)
            .Set(Control.IsTabStopProperty, false)
            .Add(Element<Grid>().Add(
                face,
                BackgroundAnimation(cornerRadius).Set(Control.IsTabStopProperty, false),
                DisabledVisual(cornerRadius),
                FocusVisual(cornerRadius)));

        return Template<Thumb>(Element<Grid>()
            .Set(Panel.BackgroundProperty, Brushes.Transparent)
            .States(states)
            .Add(glow));
    }

    private static FrameworkElementFactory ThumbFace(double cornerRadius)
    {
        return Element<ClippingBorder>("Background")
            .FromParent(Control.BorderThicknessProperty, Control.BorderThicknessProperty)
            .Set(ClippingBorder.CornerRadiusProperty, new CornerRadius(cornerRadius))
            .Set(Control.IsTabStopProperty, false);
    }

    private static FrameworkElementFactory InnerFace()
    {
        return Element<Border>()
            .Set(Border.BorderBrushProperty, Solid("#FFEBEBEB"))
            .Set(Border.CornerRadiusProperty, new CornerRadius(3))
            .FromParent(Border.BackgroundProperty, Control.BackgroundProperty)
            .FromParent(Border.BorderThicknessProperty, Control.BorderThicknessProperty);
    }

    private static ControlTemplate CreateGroovedThumbTemplate()
    {
        FrameworkElementFactory Groove(string color, Thickness margin)
        {
            var groove = Element<Rectangle>()
                .Set(Shape.FillProperty, Solid(color))
                .Set(FrameworkElement.WidthProperty, 1.0)
                .Set(Shape.StrokeThicknessProperty, 0.0);
            return margin == default ? groove : groove.Set(FrameworkElement.MarginProperty, margin);
        }

        var spacing = new Thickness(0, 0, 1, 0);
        var face = ThumbFace(4)
            .FromParent(Control.BorderBrushProperty, Control.BorderBrushProperty)
            .Set(Control.BackgroundProperty, Brushes.White)
            .Add(InnerFace()
                .Set(Border.PaddingProperty, new Thickness(6))
                .Add(Element<StackPanel>()
                    .Set(StackPanel.OrientationProperty, Orientation.Horizontal)
                    .Set(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center)
                    .Add(
                        Groove("#7F969696", default),
                        Groove("#7FF8F8F8", spacing),
                        Groove("#7F969696", default),
                        Groove("#7FF8F8F8", spacing),
                        Groove("#7F969696", default),
                        Groove("#7FF8F8F8", default))));

        return CreateGlowThumbTemplate(DefaultThumbStates, 4, 8, face);
    }

    private static ControlTemplate CreateIos5ThumbTemplate()
    {
        var glow = ThumbGlow(1, 0.05, 10, 12)
            .Set(Control.IsTabStopProperty, false)
            .Add(Element<Grid>().Add(
                Element<Border>()
                    .FromParent(Border.BorderBrushProperty, Control.BorderBrushProperty)
                    .FromParent(Border.BorderThicknessProperty, Control.BorderThicknessProperty)
                    .Set(Border.CornerRadiusProperty, new CornerRadius(11))
                    .FromParent(Border.BackgroundProperty, Control.BackgroundProperty)
                    .Add(Element<ClippingBorder>("Background")
                        .Set(ClippingBorder.CornerRadiusProperty, new CornerRadius(12))
                        .Set(Control.IsTabStopProperty, false)
                        .FromParent(Control.BackgroundProperty, Control.BackgroundProperty)
                        .Set(Control.BorderBrushProperty, Solid("#FFEBEBEB"))
                        .Set(Control.BorderThicknessProperty, new Thickness(1))),
                BackgroundAnimation(11).Set(Control.IsTabStopProperty, false),
                DisabledVisual(11),
                FocusVisual(9)));

        return Template<Thumb>(Element<Grid>()
            .Set(Panel.BackgroundProperty, Brushes.Transparent)
            .States(DefaultThumbStates)
            .Add(glow));
    }

    private static ControlTemplate CreateBrushedThumbTemplate()
    {
        var grid = Element<Grid>()
            .Set(Panel.BackgroundProperty, Brushes.Transparent)
            .States(() => new[] { ThumbCommonStates(), ThumbFocusStates() })
            .Add(
                Element<Image>().Init(LoadKnobImage),
                Element<ClippingBorder>("BackgroundAnimation")
                    .Set(Control.BackgroundProperty, Brushes.Black)
                    .Set(UIElement.OpacityProperty, 0.0)
                    .FromParent(Control.BorderThicknessProperty, Control.BorderThicknessProperty)
                    .Set(Control.BorderBrushProperty, Brushes.Black)
                    .Set(ClippingBorder.CornerRadiusProperty, new CornerRadius(14)),
                Overlay("DisabledVisualElement", 14).Set(UIElement.IsHitTestVisibleProperty, false),
                Overlay("FocusVisualElement", 14).Set(UIElement.IsHitTestVisibleProperty, false));

        return Template<Thumb>(grid);
    }

    /// <summary>The knob image belongs to the demo application; elsewhere the thumb stays without a picture.</summary>
    private static void LoadKnobImage(FrameworkElement element)
    {
        try
        {
            ((Image)element).Source = new BitmapImage(new Uri("pack://application:,,,/ToggleSwitchControlDemo;component/Images/Knob.png"));
        }
        catch (IOException exception)
        {
            Trace.TraceWarning($"Knob image of the toggle switch thumb is not available: {exception.Message}");
        }
    }

    private static ControlTemplate CreateSimpleThumbTemplate()
    {
        var face = ThumbFace(4)
            .FromParent(Control.BorderBrushProperty, Control.BorderBrushProperty)
            .FromParent(Control.BackgroundProperty, Control.BackgroundProperty);

        return CreateGlowThumbTemplate(DefaultThumbStates, 4, 8, face);
    }

    private static ControlTemplate CreateSafariThumbTemplate()
    {
        var face = ThumbFace(2)
            .Set(Control.BorderBrushProperty, Solid("#FF656565"))
            .FromParent(Control.BackgroundProperty, Control.BackgroundProperty);

        return CreateGlowThumbTemplate(DefaultThumbStates, 2, 4, face);
    }

    private static ControlTemplate CreateDoubleArrowThumbTemplate()
    {
        FrameworkElementFactory Arrow(string data, Thickness margin)
        {
            return Element<Path>()
                .Set(Path.DataProperty, Geometry.Parse(data))
                .FromParent(Shape.FillProperty, Control.ForegroundProperty)
                .Set(Shape.StretchProperty, Stretch.Fill)
                .Set(Shape.StrokeThicknessProperty, 0.0)
                .Set(FrameworkElement.MarginProperty, margin);
        }

        var face = ThumbFace(2)
            .FromParent(Control.BorderBrushProperty, Control.BorderBrushProperty)
            .FromParent(Control.BackgroundProperty, Control.BackgroundProperty)
            .Add(Element<StackPanel>()
                .Set(StackPanel.OrientationProperty, Orientation.Horizontal)
                .Set(FrameworkElement.HeightProperty, 6.0)
                .Set(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center)
                .Set(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center)
                .Add(
                    Arrow("M0,0 L0,6 L-5,3", new Thickness(0, 0, 2, 0)),
                    Arrow("M0,0 L0,6 L5,3", new Thickness(2, 0, 0, 0))));

        return CreateGlowThumbTemplate(DefaultThumbStates, 2, 8, face);
    }

    private static VisualStateGroup[] CreateRestartStates()
    {
        var rotation = new DoubleAnimationUsingKeyFrames { BeginTime = TimeSpan.Zero };
        rotation.KeyFrames.Add(new LinearDoubleKeyFrame(0, KeyTime.FromTimeSpan(TimeSpan.Zero)));
        rotation.KeyFrames.Add(new LinearDoubleKeyFrame(359, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(1))));
        rotation.Targeting("LoadingGrid", new PropertyPath("(0).(1)", UIElement.RenderTransformProperty, RotateTransform.AngleProperty));

        var checkedState = State("Checked", rotation, Visible("LoadingGrid"), Visible("path", Visibility.Collapsed));
        checkedState.Storyboard.RepeatBehavior = RepeatBehavior.Forever;

        return new[]
        {
            ThumbCommonStates(),
            ThumbFocusStates(),
            Group("CheckStates", State("Unchecked"), checkedState)
        };
    }

    private static ControlTemplate CreateRestartThumbTemplate()
    {
        FrameworkElementFactory Spinner(string data, Point start, Point end, Matrix matrix, string firstColor, double firstOffset, string secondColor, double secondOffset)
        {
            var fill = Gradient(start, end, (firstColor, firstOffset), (secondColor, secondOffset));
            fill.MappingMode = BrushMappingMode.Absolute;
            fill.Transform = new MatrixTransform(matrix);

            return Element<Path>()
                .Set(Path.DataProperty, Geometry.Parse(data))
                .Set(FrameworkElement.HeightProperty, 9.0)
                .Set(FrameworkElement.WidthProperty, 18.0)
                .Set(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center)
                .Set(Shape.StretchProperty, Stretch.Fill)
                .Set(Shape.FillProperty, fill);
        }

        var arrow = Element<Path>("path")
            .Set(Path.DataProperty, Geometry.Parse("M3.6,2.6 L10,2.6 L10,6.6 L3.6,6.6 z M10,0 L15.5,4.6 L10,9.4 z"))
            .Set(Shape.FillProperty, Solid("#AA767676"))
            .Set(Shape.StretchProperty, Stretch.Fill)
            .Set(Shape.StrokeThicknessProperty, 0.0)
            .Set(FrameworkElement.MarginProperty, new Thickness(7, 5, 7, 5));

        var loading = Element<StackPanel>("LoadingGrid")
            .Set(UIElement.RenderTransformOriginProperty, new Point(0.5, 0.5))
            .Set(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center)
            .Set(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center)
            .Set(UIElement.VisibilityProperty, Visibility.Collapsed)
            .Init(element => element.RenderTransform = new RotateTransform())
            .Add(
                Spinner("F1 M 10,3 C 6,3 3,6 3,10 L 0,10 C 0,4.5 4.5,0 10,0 C 15.5,0 20,4.5 20,10 L 17,10 C 17,6 14,3 10,3 Z",
                    new Point(400, 240.414), new Point(420, 240.414), new Matrix(-1, 0, 0, -1, 420, 245), "#FF7F7F7F", 0.25, "#FF3F3F3F", 1),
                Spinner("F1 M17,0 C17,0 17,0 17,0 C17,4 14,7 10,7 C6,7 3,4 3,0 C3,0 3,0 3,0 L0,0 C0,0 0,0 0,0 C0,5 5,10 10,10 C15.5,10 20,5 20,0 C20,0 20,0 20,0 L17,0 z",
                    new Point(489.5, 230.5), new Point(509.5, 230.5), new Matrix(1, 0, 0, -1, -489.5, 245), "White", 0, "#FF7F7F7F", 0.75));

        var face = ThumbFace(4)
            .FromParent(Control.BorderBrushProperty, Control.BorderBrushProperty)
            .Set(Control.BackgroundProperty, Brushes.White)
            .Add(InnerFace().Add(Element<Grid>().Add(arrow, loading)));

        return CreateGlowThumbTemplate(CreateRestartStates, 4, 8, face);
    }

    private static ControlTemplate CreateVerticalThumbTemplate()
    {
        FrameworkElementFactory Line(string color, Thickness margin)
        {
            var line = Element<Rectangle>()
                .Set(Shape.FillProperty, Solid(color))
                .Set(FrameworkElement.WidthProperty, 14.0)
                .Set(FrameworkElement.HeightProperty, 1.0)
                .Set(Shape.StrokeThicknessProperty, 0.0);
            return margin == default ? line : line.Set(FrameworkElement.MarginProperty, margin);
        }

        var spacing = new Thickness(0, 0, 0, 2);
        var grid = Element<Grid>()
            .Set(Panel.BackgroundProperty, Brushes.Transparent)
            .States(() => new[] { ThumbCommonStates(), ThumbFocusStates() })
            .Add(
                ThumbFace(2)
                    .FromParent(Control.BorderBrushProperty, Control.BorderBrushProperty)
                    .FromParent(Control.BackgroundProperty, Control.BackgroundProperty)
                    .Add(Element<StackPanel>()
                        .Set(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center)
                        .Set(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center)
                        .Add(
                            Line("#7F969696", default),
                            Line("#7FF8F8F8", spacing),
                            Line("#7F969696", default),
                            Line("#7FF8F8F8", spacing),
                            Line("#7F969696", default),
                            Line("#7FF8F8F8", default))),
                BackgroundAnimation(2).Set(Control.IsTabStopProperty, false),
                DisabledVisual(2),
                FocusVisual(2).Set(Shape.StrokeProperty, Solid("#FF6DBDD1")));

        var glow = Element<OuterGlowBorder>()
            .Set(Control.BorderThicknessProperty, new Thickness(0))
            .Set(OuterGlowBorder.OuterGlowSizeProperty, 3.0)
            .Set(OuterGlowBorder.OuterGlowColorProperty, Colors.Black)
            .Set(Control.BackgroundProperty, Brushes.Transparent)
            .Set(OuterGlowBorder.CornerRadiusProperty, new CornerRadius(4))
            .Set(OuterGlowBorder.ShadowCornerRadiusProperty, new CornerRadius(2))
            .Set(OuterGlowBorder.ClipContentProperty, false)
            .Set(OuterGlowBorder.OuterGlowOpacityProperty, 0.2)
            .Set(Control.IsTabStopProperty, false)
            .Add(grid);

        return Template<Thumb>(glow);
    }
}
