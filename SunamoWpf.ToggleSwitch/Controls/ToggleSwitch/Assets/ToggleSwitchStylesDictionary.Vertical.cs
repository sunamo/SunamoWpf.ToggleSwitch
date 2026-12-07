using System.Windows.Data;
using System.Windows.Shapes;
using static SunamoWpf.Controls.ToggleSwitch.Templating.SwitchElements;
using static SunamoWpf.Controls.ToggleSwitch.Templating.TemplateBuilder;
using Path = System.Windows.Shapes.Path;

namespace SunamoWpf.Controls.ToggleSwitch.Assets;

public sealed partial class ToggleSwitchStylesDictionary
{
    private static VisualStateGroup[] CreateVerticalStates()
    {
        Timeline[] CheckedLook(params Timeline[] extra)
        {
            return new Timeline[] { Visible("rectangle1", Visibility.Collapsed), Visible("rectangle") }.Concat(extra).ToArray();
        }

        Timeline[] UncheckedLook()
        {
            return new Timeline[]
            {
                Visible("rectangle", Visibility.Collapsed),
                Visible("rectangle1"),
                Fade("SwitchCheckedLabel", 0.75)
            };
        }

        return new[]
        {
            SwitchCommonStates(),
            SwitchCheckStates(
                State("Checked", CheckedLook(Fade("SwitchUncheckedLabel", 0.75))),
                State("Unchecked", UncheckedLook()),
                State("Dragging"),
                State("DraggingChecked", CheckedLook(
                    Animate("SwitchThumb", Canvas.TopProperty, -81),
                    Animate("rectangle", Rectangle.RadiusXProperty, 5),
                    Animate("rectangle", Rectangle.RadiusYProperty, 5),
                    Fade("SwitchUncheckedLabel", 0.75))),
                State("DraggingUnchecked", UncheckedLook()))
        };
    }

    /// <summary>One of the two labels of the vertical switch with its pressed-in highlight.</summary>
    private static FrameworkElementFactory VerticalLabel(string highlightName, string strokeBottom, string strokeTop, FrameworkElementFactory label)
    {
        return Element<Grid>()
            .Set(FrameworkElement.HeightProperty, 18.0)
            .Add(
                Element<Rectangle>(highlightName)
                    .Set(Rectangle.RadiusYProperty, 4.0)
                    .Set(Rectangle.RadiusXProperty, 4.0)
                    .Set(FrameworkElement.MarginProperty, new Thickness(-4, 0, 1, 0))
                    .Set(UIElement.VisibilityProperty, Visibility.Collapsed)
                    .Set(Shape.StrokeProperty, Vertical((strokeBottom, 1), (strokeTop, 0)))
                    .Set(Shape.FillProperty, Vertical(("#442D2D2D", 0), ("#44AFAFAF", 1), ("#445C5C5C", 0.189))),
                label);
    }

    private static FrameworkElementFactory VerticalContent(string name, DependencyProperty content, DependencyProperty foreground)
    {
        return Element<ContentControl>(name)
            .FromParent(ContentControl.ContentProperty, content)
            .FromParent(Control.TemplateProperty, ToggleSwitchBase.ContentTemplateProperty)
            .Set(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Stretch)
            .FromParent(Control.ForegroundProperty, foreground)
            .Set(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Left)
            .Set(Control.PaddingProperty, new Thickness(2, 0, 4, 0))
            .Set(Control.IsTabStopProperty, false)
            .SameAsParent(Control.FontFamilyProperty, Control.FontSizeProperty, Control.FontWeightProperty, Control.FontStyleProperty);
    }

    private static Style CreateVerticalStyle(ControlTemplate contentTemplate, ControlTemplate thumbTemplate)
    {
        var labels = Element<Grid>()
            .Set(Grid.ColumnProperty, 1)
            .Add(
                Element<RowDefinition>().Set(RowDefinition.HeightProperty, new GridLength(0.5, GridUnitType.Star)),
                Element<RowDefinition>().Set(RowDefinition.HeightProperty, new GridLength(0.5, GridUnitType.Star)),
                Element<ClippingBorder>()
                    .Set(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Top)
                    .Set(FrameworkElement.MarginProperty, new Thickness(0, 4, 1, 0))
                    .Set(FrameworkElement.CursorProperty, Cursors.Hand)
                    .Add(VerticalLabel("rectangle", "#88E9E9E9", "#885E5E5E",
                        VerticalContent("SwitchCheckedLabel", ToggleSwitchBase.CheckedContentProperty, ToggleSwitchBase.CheckedForegroundProperty)
                            .FromParent(Control.BackgroundProperty, ToggleSwitchBase.CheckedBackgroundProperty))),
                Element<ClippingBorder>()
                    .Set(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Bottom)
                    .Set(Grid.RowProperty, 1)
                    .Set(FrameworkElement.MarginProperty, new Thickness(0, 0, 1, 4))
                    .Set(FrameworkElement.CursorProperty, Cursors.Hand)
                    .Add(VerticalLabel("rectangle1", "#88C2C2C2", "#886A6A6A",
                        VerticalContent("SwitchUncheckedLabel", ToggleSwitchBase.UncheckedContentProperty, ToggleSwitchBase.UncheckedForegroundProperty))));

        var chevrons = Element<StackPanel>()
            .Set(StackPanel.OrientationProperty, Orientation.Vertical)
            .Set(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
        var chevron = Geometry.Parse("M-0.79419744,59.372883 L15.553296,49.89521 L31.891663,59.372883 L31.891663,67.875198 L15.548733,58.462936 L-0.79419744,67.906197 z");
        for (var index = 0; index < 6; index++)
        {
            chevrons.Add(Element<Path>()
                .Set(Path.DataProperty, chevron)
                .Set(Shape.FillProperty, Solid("#3FFFFFFF"))
                .Set(Shape.StretchProperty, Stretch.Fill)
                .Set(Shape.StrokeThicknessProperty, 0.0)
                .Set(FrameworkElement.MarginProperty, new Thickness(2, -3, 2, -3))
                .Set(FrameworkElement.HeightProperty, 27.0));
        }

        var track = Element<ClippingBorder>()
            .Set(FrameworkElement.MarginProperty, new Thickness(0))
            .Set(ClippingBorder.CornerRadiusProperty, new CornerRadius(4))
            .Set(Control.BackgroundProperty, Vertical(("#FF0ACC0D", 0), ("#FFF9FF92", 1)))
            .Add(Element<Grid>().Add(
                Element<InnerGlowBorder>()
                    .Set(InnerGlowBorder.InnerGlowColorProperty, Colors.Black)
                    .Set(InnerGlowBorder.ClipContentProperty, false)
                    .Set(Control.BorderThicknessProperty, new Thickness(0))
                    .Set(InnerGlowBorder.CornerRadiusProperty, new CornerRadius(4))
                    .Set(InnerGlowBorder.InnerGlowOpacityProperty, 0.15)
                    .Set(Control.BackgroundProperty, null)
                    .Set(InnerGlowBorder.InnerGlowSizeProperty, new Thickness(3, 5, 3, 2))
                    .Set(Control.IsTabStopProperty, false),
                chevrons,
                Element<Canvas>("SwitchTrack")
                    .Set(FrameworkElement.CursorProperty, Cursors.Hand)
                    .Add(
                        SizeProxy("ActualSizePropertyProxy", new Binding { ElementName = "SwitchTrack", Mode = BindingMode.OneWay }),
                        Element<Thumb>("SwitchThumb")
                            .Bind(FrameworkElement.WidthProperty, WidthOf("ActualSizePropertyProxy"))
                            .FromParent(FrameworkElement.HeightProperty, ToggleSwitchBase.ThumbSizeProperty)
                            .FromParent(Control.BackgroundProperty, ToggleSwitchBase.ThumbBrushProperty)
                            .FromParent(Control.TemplateProperty, ToggleSwitchBase.ThumbTemplateProperty)
                            .Set(Control.BorderThicknessProperty, new Thickness(1))
                            .Set(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Bottom)
                            .Set(Control.IsTabStopProperty, false)
                            .FromParent(Control.BorderBrushProperty, Control.BorderBrushProperty))));

        var frame = Element<ClippingBorder>()
            .FromParent(FrameworkElement.HeightProperty, FrameworkElement.HeightProperty)
            .FromParent(FrameworkElement.WidthProperty, FrameworkElement.WidthProperty)
            .SameAsParent(Control.BorderBrushProperty, Control.BorderThicknessProperty)
            .Set(ClippingBorder.CornerRadiusProperty, new CornerRadius(3))
            .Set(Control.PaddingProperty, new Thickness(4, 6, 3, 4))
            .SameAsParent(FrameworkElement.HorizontalAlignmentProperty, FrameworkElement.VerticalAlignmentProperty)
            .Set(Control.BackgroundProperty, Vertical(("#FFD0D0D0", 1), ("#FFF3F3F3", 0)))
            .Add(Element<Grid>("SwitchRoot")
                .SameAsParent(FrameworkElement.HorizontalAlignmentProperty, FrameworkElement.VerticalAlignmentProperty)
                .Add(
                    Element<ColumnDefinition>().Set(ColumnDefinition.WidthProperty, new GridLength(1, GridUnitType.Star)),
                    Element<ColumnDefinition>().Set(ColumnDefinition.WidthProperty, GridLength.Auto),
                    labels,
                    track));

        var grid = Element<Grid>()
            .SameAsParent(FrameworkElement.HorizontalAlignmentProperty, FrameworkElement.VerticalAlignmentProperty)
            .States(CreateVerticalStates)
            .Add(
                frame,
                DisabledOverlay()
                    .Set(Border.CornerRadiusProperty, new CornerRadius(6))
                    .SameAsParent(FrameworkElement.HorizontalAlignmentProperty, FrameworkElement.VerticalAlignmentProperty));

        return new Style(typeof(VerticalToggleSwitch))
            .With(Control.ForegroundProperty, Brushes.White)
            .With(FrameworkElement.HeightProperty, 118.0)
            .With(FrameworkElement.WidthProperty, 83.0)
            .With(Control.BorderBrushProperty, Solid("#FFCACACA"))
            .With(Control.BorderThicknessProperty, new Thickness(1))
            .With(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center)
            .With(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center)
            .With(ToggleSwitchBase.UncheckedForegroundProperty, Solid("#FF666666"))
            .With(ToggleSwitchBase.CheckedForegroundProperty, Solid("#FF565656"))
            .With(ToggleSwitchBase.ThumbSizeProperty, 25.0)
            .With(ToggleSwitchBase.ThumbBrushProperty, Brushes.WhiteSmoke)
            .With(ToggleSwitchBase.ThumbTemplateProperty, thumbTemplate)
            .With(ToggleSwitchBase.ContentTemplateProperty, contentTemplate)
            .With(Control.TemplateProperty, Template<VerticalToggleSwitch>(grid));
    }
}
