using System.Windows.Data;
using System.Windows.Shapes;
using SunamoWpf.Controls.ToggleSwitch.Templating;
using static SunamoWpf.Controls.ToggleSwitch.Templating.TemplateBuilder;
using Path = System.Windows.Shapes.Path;

namespace SunamoWpf.Controls.ToggleSwitch.Assets;

/// <summary>
/// Styles of the link radio button, check box, drop shadow text block and slider.
/// </summary>
public sealed class StylesDictionary : ResourceDictionary
{
    public StylesDictionary()
    {
        MergedDictionaries.Add(new BrushesDictionary());
        MergedDictionaries.Add(new FontsDictionary());

        this["LinkStyle"] = CreateLinkStyle();

        var defaultCheckBoxStyle = CreateCheckBoxStyle();
        this["DefaultCheckBoxStyle"] = defaultCheckBoxStyle;
        this[typeof(DropShadowTextBlock)] = CreateDropShadowTextBlockStyle();
        // Implicit style
        this[typeof(CheckBox)] = new Style(typeof(CheckBox), defaultCheckBoxStyle);

        AddSliderResources();
    }

    private Style CreateLinkStyle()
    {
        var hoverBackground = (Brush)this["HoverHyperlinkBackgroundBrush"];

        var grid = Element<Grid>("ButtonGrid")
            .SameAsParent(FrameworkElement.CursorProperty)
            .States(CreateLinkStates)
            .Add(
                Element<Border>("InteractiveBorder")
                    .SameAsParent(FrameworkElement.MinWidthProperty, FrameworkElement.MinHeightProperty)
                    .Set(Border.BackgroundProperty, hoverBackground)
                    .Set(Border.BorderThicknessProperty, new Thickness(1, 1, 1, 1))
                    .Set(UIElement.OpacityProperty, 0.0)
                    .Set(Border.BorderBrushProperty, hoverBackground)
                    .Set(Border.CornerRadiusProperty, new CornerRadius(0)),
                Element<ContentPresenter>("ContentPresenter")
                    .FromParent(FrameworkElement.HorizontalAlignmentProperty, Control.HorizontalContentAlignmentProperty)
                    .FromParent(FrameworkElement.VerticalAlignmentProperty, Control.VerticalContentAlignmentProperty)
                    .FromParent(FrameworkElement.MarginProperty, Control.PaddingProperty)
                    .FromParent(ContentPresenter.ContentProperty, ContentControl.ContentProperty)
                    .FromParent(ContentPresenter.ContentTemplateProperty, ContentControl.ContentTemplateProperty),
                Element<Border>("ContentBorder")
                    .SameAsParent(FrameworkElement.MinWidthProperty, FrameworkElement.MinHeightProperty)
                    .Set(Border.BorderThicknessProperty, new Thickness(0, 0, 0, 1))
                    .FromParent(Border.BorderBrushProperty, Control.ForegroundProperty),
                Element<TextBlock>("DisabledOverlay")
                    .FromParent(TextBlock.TextProperty, ContentControl.ContentProperty)
                    .Set(TextBlock.ForegroundProperty, Solid("#FFAAAAAA"))
                    .Set(UIElement.VisibilityProperty, Visibility.Collapsed)
                    .Set(UIElement.IsHitTestVisibleProperty, false)
                    .FromParent(FrameworkElement.HorizontalAlignmentProperty, Control.HorizontalContentAlignmentProperty)
                    .FromParent(FrameworkElement.VerticalAlignmentProperty, Control.VerticalContentAlignmentProperty)
                    .FromParent(FrameworkElement.MarginProperty, Control.PaddingProperty));

        return new Style(typeof(RadioButton))
            .With(Control.BorderThicknessProperty, new Thickness(1))
            .With(Control.BorderBrushProperty, Solid("#FF9D9492"))
            .With(Control.ForegroundProperty, Solid("#FF595C64"))
            .With(Control.FontFamilyProperty, this["HeaderFontFamily"])
            .With(Control.FontSizeProperty, this["NavigationFontSize"])
            .With(FrameworkElement.CursorProperty, Cursors.Hand)
            .With(FrameworkElement.MarginProperty, new Thickness(25, 0, 25, 0))
            .With(Control.VerticalContentAlignmentProperty, VerticalAlignment.Center)
            .With(Control.HorizontalContentAlignmentProperty, HorizontalAlignment.Center)
            .With(Control.FontStretchProperty, FontStretches.Condensed)
            .With(Control.FontWeightProperty, FontWeights.Light)
            .With(Control.TemplateProperty, Template<RadioButton>(grid));
    }

    private static VisualStateGroup[] CreateLinkStates()
    {
        return new[]
        {
            Group("CommonStates",
                State("Normal"),
                State("MouseOver"),
                State("Pressed",
                    Flash("ContentPresenter", 0.75),
                    Flash("InteractiveBorder", 0.25)),
                State("Disabled",
                    ShowDisabledOverlay(),
                    SetShortly("ContentPresenter", FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center),
                    SetShortly("ContentPresenter", FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center),
                    Flash("ContentPresenter", 0),
                    Flash("DisabledOverlay", 0.5))),
            Group("FocusStates",
                State("Unfocused"),
                State("Focused")),
            Group("CheckStates",
                State("Checked"),
                State("Unchecked", Fade("ContentBorder", 0)),
                State("Indeterminate"))
        };
    }

    private static Timeline ShowDisabledOverlay()
    {
        var animation = Visible("DisabledOverlay");
        animation.Duration = new Duration(TimeSpan.Zero);
        return animation;
    }

    private static Timeline SetShortly(string targetName, DependencyProperty property, object value)
    {
        var animation = SetAtStart(targetName, property, value);
        animation.BeginTime = TimeSpan.Zero;
        animation.Duration = new Duration(TimeSpan.FromMilliseconds(1));
        return animation;
    }

    private static Timeline Flash(string targetName, double opacity)
    {
        var animation = new DoubleAnimationUsingKeyFrames
        {
            BeginTime = TimeSpan.Zero,
            Duration = new Duration(TimeSpan.FromMilliseconds(1))
        };
        animation.KeyFrames.Add(new LinearDoubleKeyFrame(opacity, KeyTime.FromTimeSpan(TimeSpan.Zero)));
        return animation.Targeting(targetName, new PropertyPath(UIElement.OpacityProperty));
    }

    private Style CreateCheckBoxStyle()
    {
        return new Style(typeof(CheckBox))
            .With(Control.FontFamilyProperty, this["ContentFontFamily"])
            .With(Control.ForegroundProperty, this["BodyTextColorBrush"])
            .With(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Left)
            .With(Control.HorizontalContentAlignmentProperty, HorizontalAlignment.Left)
            .With(Control.VerticalContentAlignmentProperty, VerticalAlignment.Center)
            .With(Control.PaddingProperty, new Thickness(4, 0, 0, 0))
            .With(Control.BorderThicknessProperty, new Thickness(1))
            .With(Control.BorderBrushProperty, Solid("#FF7F7F7F"))
            .With(Control.BackgroundProperty, Vertical(("#FFE5E5E5", 0), ("White", 1)));
    }

    private static Style CreateDropShadowTextBlockStyle()
    {
        var shadow = Element<TextBlock>("PART_DropShadowText")
            .FromParent(TextBlock.TextProperty, DropShadowTextBlock.TextProperty)
            .FromParent(TextBlock.TextDecorationsProperty, DropShadowTextBlock.TextDecorationsProperty)
            .FromParent(TextBlock.TextWrappingProperty, DropShadowTextBlock.TextWrappingProperty)
            .Set(UIElement.IsHitTestVisibleProperty, false)
            .Init(element =>
            {
                var brush = new SolidColorBrush();
                var translate = new TranslateTransform(2, 2);
                ((TextBlock)element).Foreground = brush;
                element.RenderTransform = translate;
                TemplateParts.Register(element, "PART_DropShadowBrush", brush);
                TemplateParts.Register(element, "PART_DropShadowTranslate", translate);
            });

        var text = Element<TextBlock>()
            .FromParent(TextBlock.TextProperty, DropShadowTextBlock.TextProperty)
            .FromParent(TextBlock.TextDecorationsProperty, DropShadowTextBlock.TextDecorationsProperty)
            .FromParent(TextBlock.TextWrappingProperty, DropShadowTextBlock.TextWrappingProperty);

        var grid = Element<Grid>()
            .FromParent(Panel.BackgroundProperty, Control.BackgroundProperty)
            .SameAsParent(FrameworkElement.HorizontalAlignmentProperty, FrameworkElement.VerticalAlignmentProperty)
            .Add(shadow, text);

        return new Style(typeof(DropShadowTextBlock))
            .With(DropShadowTextBlock.TextProperty, "DropShadowTextBlock")
            .With(DropShadowTextBlock.DropShadowColorProperty, Colors.Black)
            .With(DropShadowTextBlock.DropShadowOpacityProperty, 0.5)
            .With(DropShadowTextBlock.DropShadowAngleProperty, 45.0)
            .With(DropShadowTextBlock.DropShadowDistanceProperty, 2.0)
            .With(Control.ForegroundProperty, Brushes.Black)
            .With(Control.TemplateProperty, Template<DropShadowTextBlock>(grid));
    }

    private void AddSliderResources()
    {
        // Brushes and geometries
        var normalInverted = Gradient(new Point(0, 1), new Point(0, 0), ("White", 0), ("#F0EFEF", 0.4), ("#D6D5D5", .8));
        var hoverInverted = Gradient(new Point(0, 1), new Point(0, 0), ("White", 0), ("#B8E2F9", 0.5), ("#B0DFF8", 1));
        var pressedInverted = Gradient(new Point(0, 1), new Point(0, 0), ("#B8E4FA", 0.25), ("#5EB4E3", 0.5), ("#4C8BB4", 1));
        var hoverBorder = new SolidColorBrush(ColorOf("#3C7FB1"));
        var pressedBorder = new SolidColorBrush(ColorOf("#2C628B"));
        var normal = Gradient(new Point(0, 0), new Point(0, 1), ("White", 0), ("#F0EFEF", 0.4), ("#D6D5D5", .8));
        var hover = Gradient(new Point(0, 0), new Point(0, 1), ("White", 0), ("#B8E2F9", 0.5), ("#B0DFF8", 1));
        var pressed = Gradient(new Point(0, 0), new Point(0, 1), ("#B8E4FA", 0.25), ("#5EB4E3", 0.5), ("#4C8BB4", 1));
        var verticalNormal = Gradient(new Point(0, 0), new Point(1, 0), ("White", 0), ("#F0EFEF", 0.4), ("#D6D5D5", .8));
        var verticalHover = Gradient(new Point(0, 0), new Point(1, 0), ("White", 0), ("#B8E2F9", 0.5), ("#B0DFF8", 1));
        var verticalPressed = Gradient(new Point(0, 0), new Point(1, 0), ("#B8E4FA", 0.25), ("#5EB4E3", 0.5), ("#4C8BB4", 1));
        var verticalNormalInverted = Gradient(new Point(1, 0), new Point(0, 0), ("White", 0), ("#F0EFEF", 0.4), ("#D6D5D5", .8));
        var verticalHoverInverted = Gradient(new Point(1, 0), new Point(0, 0), ("White", 0), ("#B8E2F9", 0.5), ("#B0DFF8", 1));
        var verticalPressedInverted = Gradient(new Point(1, 0), new Point(0, 0), ("#B8E4FA", 0.25), ("#5EB4E3", 0.5), ("#4C8BB4", 1));
        var trackNormalBackground = new SolidColorBrush(ColorOf("#FFE7EAEA"));
        var trackNormalBorder = Gradient(new Point(0, 0), new Point(1, 0), ("#FFAEB1AF", 0.1), ("White", .9));

        var disabledGeometry = Geometry.Parse("M -5,-10.5 L 5,-10.5 L 5,10.5 L -5,10.5 Z");
        var pointedDisabledGeometry = Geometry.Parse("M 4.5,-8.5 L -4.5,-8.5 L -4.5,4.5 L -0.5,8.5 L 0.5,8.5 L 4.5,4.5 Z");
        var pointedOuterGeometry = Geometry.Parse("M 4.5,-7.5 A 1 1 0 0 0 3.5,-8.5 L -3.5,-8.5 A 1 1 0 0 0 -4.5,-7.5 L -4.5,4.5 L -0.5,8.5 L 0.5,8.5 L 4.5,4.5 Z");
        var pointedMiddleGeometry = Geometry.Parse("M 3.5,-7.5 L -3.5,-7.5 L -3.5,4.5 L 0,8 L 3.5,4.5 Z");
        var outerGeometry = Geometry.Parse("M -5,-9.5 A 1 1 0 0 1 -4,-10.5 L 4,-10.5 A 1 1 0 0 1 5,-9.5 L 5,9.5 A 1 1 0 0 1 4,10.5 L -4,10.5 A 1 1 0 0 1 -5,9.5 Z");
        var middleGeometry = Geometry.Parse("M -4,-9.5 L 4,-9.5 L 4,9.5 L -4,9.5 Z");

        this["HorizontalSliderThumbHoverBackgroundInverted"] = hoverInverted;
        this["HorizontalSliderThumbHoverBorder"] = hoverBorder;
        this["HorizontalSliderThumbPressedBackgroundInverted"] = pressedInverted;
        this["HorizontalSliderThumbPressedBorder"] = pressedBorder;
        this["SliderThumbDisabledGeometry"] = disabledGeometry;
        this["SliderPointedThumbDisabledGeometry"] = pointedDisabledGeometry;
        this["SliderPointedThumbOuterBorderGeometry"] = pointedOuterGeometry;
        this["HorizontalSliderThumbNormalBackgroundInverted"] = normalInverted;
        this["SliderPointedThumbMiddleBorderGeometry"] = pointedMiddleGeometry;
        this["HorizontalSliderThumbHoverBackground"] = hover;
        this["HorizontalSliderThumbPressedBackground"] = pressed;
        this["HorizontalSliderThumbNormalBackground"] = normal;
        this["HorizontalSliderTrackNormalBackground"] = trackNormalBackground;
        this["SliderThumbOuterBorderGeometry"] = outerGeometry;
        this["SliderThumbMiddleBorderGeometry"] = middleGeometry;
        this["VerticalSliderThumbHoverBackground"] = verticalHover;
        this["VerticalSliderThumbPressedBackground"] = verticalPressed;
        this["VerticalSliderThumbNormalBackground"] = verticalNormal;
        this["VerticalSliderThumbHoverBackgroundInverted"] = verticalHoverInverted;
        this["VerticalSliderThumbPressedBackgroundInverted"] = verticalPressedInverted;
        this["VerticalSliderThumbNormalBackgroundInverted"] = verticalNormalInverted;
        this["VerticalSliderTrackNormalBorder"] = trackNormalBorder;

        // Thumb styles
        Setter[] DisabledSetters(params Geometry[] outerData)
        {
            var setters = new List<Setter>
            {
                new(Shape.FillProperty, Solid("#FFF4F4F4"), "Background"),
                new(Shape.StrokeProperty, null, "InnerBorder")
            };
            setters.Add(new Setter(Path.DataProperty, outerData[0], "OuterBorder"));
            setters.Add(new Setter(Shape.StrokeProperty, Solid("#FFAEB1AF"), "OuterBorder"));
            foreach (var data in outerData.Skip(1))
            {
                setters.Add(new Setter(Path.DataProperty, data, "OuterBorder"));
            }

            return setters.ToArray();
        }

        var upThumbStyle = CreatePathThumbStyle(18, 10, Rotated(180, 5, 9), pointedOuterGeometry, pointedMiddleGeometry,
            normalInverted, hoverInverted, pressedInverted, hoverBorder, pressedBorder,
            DisabledSetters(disabledGeometry, pointedDisabledGeometry));
        var downThumbStyle = CreatePathThumbStyle(18, 10, new TranslateTransform(5, 9), pointedOuterGeometry, pointedMiddleGeometry,
            normal, hover, pressed, hoverBorder, pressedBorder,
            DisabledSetters(disabledGeometry, pointedDisabledGeometry));
        var leftThumbStyle = CreatePathThumbStyle(10, 18, Rotated(90, 9, 5), pointedOuterGeometry, pointedMiddleGeometry,
            verticalNormal, verticalHover, verticalPressed, hoverBorder, pressedBorder,
            DisabledSetters(pointedDisabledGeometry));
        var rightThumbStyle = CreatePathThumbStyle(10, 18, Rotated(-90, 9, 5), pointedOuterGeometry, pointedMiddleGeometry,
            verticalNormalInverted, verticalHoverInverted, verticalPressedInverted, hoverBorder, pressedBorder,
            DisabledSetters(pointedDisabledGeometry));
        var verticalThumbStyle = CreatePathThumbStyle(11, 22, Rotated(90, 11, 5.5), outerGeometry, middleGeometry,
            verticalNormal, verticalHover, verticalPressed, hoverBorder, pressedBorder,
            DisabledSetters(disabledGeometry));
        var horizontalThumbStyle = CreateHorizontalThumbStyle(normal);

        var repeatButtonStyle = new Style(typeof(RepeatButton))
            .With(FrameworkElement.OverridesDefaultStyleProperty, true)
            .With(Control.IsTabStopProperty, false)
            .With(UIElement.FocusableProperty, false)
            .With(Control.TemplateProperty, Template<RepeatButton>(Element<Rectangle>().Set(Shape.FillProperty, Brushes.Transparent)));

        this["HorizontalSliderUpThumbStyle"] = upThumbStyle;
        this["HorizontalSliderDownThumbStyle"] = downThumbStyle;
        this["SliderRepeatButtonStyle"] = repeatButtonStyle;
        this["HorizontalSliderThumbStyle"] = horizontalThumbStyle;
        this["VerticalSliderLeftThumbStyle"] = leftThumbStyle;
        this["VerticalSliderRightThumbStyle"] = rightThumbStyle;
        this["VerticalSliderThumbStyle"] = verticalThumbStyle;

        // Slider
        var horizontalTemplate = CreateHorizontalSliderTemplate(repeatButtonStyle, horizontalThumbStyle, upThumbStyle, downThumbStyle);
        var verticalTemplate = CreateVerticalSliderTemplate(repeatButtonStyle, verticalThumbStyle, leftThumbStyle, rightThumbStyle,
            trackNormalBorder, trackNormalBackground);

        var sliderStyle = new Style(typeof(Slider))
            .With(Stylus.IsPressAndHoldEnabledProperty, false)
            .With(Control.BackgroundProperty, Brushes.Transparent)
            .With(Control.ForegroundProperty, Solid("#FFC4C4C4"))
            .With(Control.TemplateProperty, horizontalTemplate);
        sliderStyle.Triggers.Add(When(Slider.OrientationProperty, Orientation.Vertical,
            new Setter(Control.TemplateProperty, verticalTemplate)));
        this["SliderStyle"] = sliderStyle;
    }

    private static TransformGroup Rotated(double angle, double x, double y)
    {
        var group = new TransformGroup();
        group.Children.Add(new RotateTransform(angle));
        group.Children.Add(new TranslateTransform(x, y));
        return group;
    }

    private static Style CreateThumbStyle(double height, double width, ControlTemplate template)
    {
        return new Style(typeof(Thumb))
            .With(UIElement.FocusableProperty, false)
            .With(FrameworkElement.OverridesDefaultStyleProperty, true)
            .With(FrameworkElement.HeightProperty, height)
            .With(FrameworkElement.WidthProperty, width)
            .With(Control.ForegroundProperty, Brushes.Gray)
            .With(Control.TemplateProperty, template);
    }

    private static Style CreatePathThumbStyle(double height, double width, Transform transform, Geometry outer, Geometry middle,
        Brush normal, Brush hover, Brush pressed, Brush hoverBorder, Brush pressedBorder, Setter[] disabledSetters)
    {
        var canvas = Element<Canvas>()
            .Set(UIElement.SnapsToDevicePixelsProperty, true)
            .Set(UIElement.RenderTransformProperty, transform)
            .Add(
                Element<Path>("Background")
                    .Set(Path.DataProperty, outer)
                    .Set(Shape.FillProperty, normal),
                Element<Path>("InnerBorder")
                    .Set(Path.DataProperty, middle)
                    .Set(Shape.StrokeProperty, Brushes.White)
                    .Set(Shape.StrokeThicknessProperty, 1.0),
                Element<Path>("OuterBorder")
                    .Set(Path.DataProperty, outer)
                    .Set(Shape.StrokeProperty, Solid("#FF929292"))
                    .Set(Shape.StrokeThicknessProperty, 1.0));

        Setter[] Highlight(Brush fill, Brush stroke)
        {
            return new[]
            {
                new Setter(Shape.FillProperty, fill, "Background"),
                new Setter(Shape.StrokeProperty, stroke, "OuterBorder")
            };
        }

        var template = Template<Thumb>(canvas,
            When(UIElement.IsMouseOverProperty, true, Highlight(hover, hoverBorder)),
            When(Control.ForegroundProperty, Brushes.Blue, Highlight(hover, hoverBorder)),
            When(Thumb.IsDraggingProperty, true, Highlight(pressed, pressedBorder)),
            When(UIElement.IsEnabledProperty, false, disabledSetters));

        return CreateThumbStyle(height, width, template);
    }

    private Style CreateHorizontalThumbStyle(Brush normal)
    {
        var grid = Element<Grid>().Add(
            Element<Rectangle>()
                .Set(Shape.FillProperty, normal)
                .Set(FrameworkElement.WidthProperty, 8.0)
                .Set(FrameworkElement.HeightProperty, 16.0)
                .Set(Rectangle.RadiusXProperty, 2.0)
                .Set(Rectangle.RadiusYProperty, 2.0)
                .FromParent(Shape.StrokeProperty, Control.BorderBrushProperty),
            Element<TextBlock>()
                .Bind(TextBlock.TextProperty, new Binding("ToolTip") { RelativeSource = RelativeSource.TemplatedParent, StringFormat = "{0:N1}" })
                .Set(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Bottom)
                .Set(TextBlock.ForegroundProperty, this["BodyTextColorBrush"])
                .Set(UIElement.IsHitTestVisibleProperty, false)
                .Set(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Right)
                .Set(FrameworkElement.WidthProperty, 18.0)
                .Set(FrameworkElement.MarginProperty, new Thickness(0, 0, -1, 0)));

        return CreateThumbStyle(22, 11, Template<Thumb>(grid));
    }

    private static FrameworkElementFactory CreateSliderBorder(FrameworkElementFactory content)
    {
        return Element<Border>()
            .FromParent(Border.BorderBrushProperty, Control.BorderBrushProperty)
            .FromParent(Border.BorderThicknessProperty, Control.BorderThicknessProperty)
            .FromParent(Border.BackgroundProperty, Control.BackgroundProperty)
            .Set(UIElement.SnapsToDevicePixelsProperty, true)
            .Add(content);
    }

    private static FrameworkElementFactory CreateSelectionRange()
    {
        return Element<Rectangle>("PART_SelectionRange")
            .Resource(Shape.FillProperty, SystemColors.HighlightBrushKey)
            .Resource(Shape.StrokeProperty, SystemColors.ControlDarkDarkBrushKey)
            .Set(Shape.StrokeThicknessProperty, 1.0)
            .Set(UIElement.VisibilityProperty, Visibility.Hidden);
    }

    private ControlTemplate CreateHorizontalSliderTemplate(Style repeatButtonStyle, Style thumbStyle, Style upThumbStyle, Style downThumbStyle)
    {
        var trackBrush = (Brush)this["SliderTrackBrush"];

        var track = Element<SliderTrack>("PART_Track")
            .Set(Grid.RowProperty, 1)
            .Set(SliderTrack.ThumbStyleProperty, thumbStyle)
            .Init(element => ((SliderTrack)element).CreateParts(repeatButtonStyle, thumb =>
            {
                thumb.BorderBrush = trackBrush;
                thumb.BorderThickness = new Thickness(1);
                thumb.SetBinding(FrameworkElement.ToolTipProperty, new Binding("Value")
                {
                    RelativeSource = new RelativeSource(RelativeSourceMode.FindAncestor, typeof(Slider), 1)
                });
                thumb.Height = 45;
                thumb.Width = 18;
            }));

        var grid = Element<Grid>().Add(
            Element<RowDefinition>().Set(RowDefinition.HeightProperty, GridLength.Auto),
            Element<RowDefinition>()
                .Set(RowDefinition.HeightProperty, GridLength.Auto)
                .FromParent(RowDefinition.MinHeightProperty, FrameworkElement.MinHeightProperty),
            Element<RowDefinition>().Set(RowDefinition.HeightProperty, GridLength.Auto),
            Element<Border>("TrackBackground")
                .Set(Border.BorderThicknessProperty, new Thickness(1))
                .Resource(Border.BackgroundProperty, "SliderTrackBrush")
                .Set(Border.CornerRadiusProperty, new CornerRadius(1))
                .Set(FrameworkElement.HeightProperty, 4.0)
                .Set(FrameworkElement.MarginProperty, new Thickness(5, 0, 5, 0))
                .Set(Grid.RowProperty, 1)
                .Set(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center)
                .Add(Element<Canvas>()
                    .Set(FrameworkElement.MarginProperty, new Thickness(-6, -1, -6, -1))
                    .Add(CreateSelectionRange().Set(FrameworkElement.HeightProperty, 4.0))),
            track);

        return Template<Slider>(CreateSliderBorder(grid),
            When(Slider.TickPlacementProperty, TickPlacement.TopLeft,
                new Setter(SliderTrack.ThumbStyleProperty, upThumbStyle, "PART_Track"),
                new Setter(FrameworkElement.MarginProperty, new Thickness(5, 2, 5, 0), "TrackBackground")),
            When(Slider.TickPlacementProperty, TickPlacement.BottomRight,
                new Setter(SliderTrack.ThumbStyleProperty, downThumbStyle, "PART_Track"),
                new Setter(FrameworkElement.MarginProperty, new Thickness(5, 0, 5, 2), "TrackBackground")),
            When(Slider.IsSelectionRangeEnabledProperty, true,
                new Setter(UIElement.VisibilityProperty, Visibility.Visible, "PART_SelectionRange")),
            When(UIElement.IsKeyboardFocusedProperty, true,
                new Setter(SliderTrack.ThumbForegroundProperty, Brushes.Blue, "PART_Track")));
    }

    private static ControlTemplate CreateVerticalSliderTemplate(Style repeatButtonStyle, Style thumbStyle, Style leftThumbStyle,
        Style rightThumbStyle, Brush trackBorder, Brush trackBackground)
    {
        FrameworkElementFactory TickBarFactory(string name, int column, TickBarPlacement placement)
        {
            return Element<TickBar>(name)
                .Set(Grid.ColumnProperty, column)
                .FromParent(TickBar.FillProperty, Control.ForegroundProperty)
                .Set(TickBar.PlacementProperty, placement)
                .Set(UIElement.VisibilityProperty, Visibility.Collapsed)
                .Set(FrameworkElement.WidthProperty, 4.0);
        }

        var track = Element<SliderTrack>("PART_Track")
            .Set(Grid.ColumnProperty, 1)
            .Set(SliderTrack.ThumbStyleProperty, thumbStyle)
            .Init(element => ((SliderTrack)element).CreateParts(repeatButtonStyle));

        var grid = Element<Grid>().Add(
            Element<ColumnDefinition>().Set(ColumnDefinition.WidthProperty, GridLength.Auto),
            Element<ColumnDefinition>()
                .FromParent(ColumnDefinition.MinWidthProperty, FrameworkElement.MinWidthProperty)
                .Set(ColumnDefinition.WidthProperty, GridLength.Auto),
            Element<ColumnDefinition>().Set(ColumnDefinition.WidthProperty, GridLength.Auto),
            TickBarFactory("TopTick", 0, TickBarPlacement.Left),
            TickBarFactory("BottomTick", 2, TickBarPlacement.Right),
            Element<Border>("TrackBackground")
                .Set(Border.BorderBrushProperty, trackBorder)
                .Set(Border.BorderThicknessProperty, new Thickness(1))
                .Set(Border.BackgroundProperty, trackBackground)
                .Set(Grid.ColumnProperty, 1)
                .Set(Border.CornerRadiusProperty, new CornerRadius(1))
                .Set(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center)
                .Set(FrameworkElement.MarginProperty, new Thickness(0, 5, 0, 5))
                .Set(FrameworkElement.WidthProperty, 4.0)
                .Add(Element<Canvas>()
                    .Set(FrameworkElement.MarginProperty, new Thickness(-1, -6, -1, -6))
                    .Add(CreateSelectionRange().Set(FrameworkElement.WidthProperty, 4.0))),
            track);

        var topTickVisible = new Setter(UIElement.VisibilityProperty, Visibility.Visible, "TopTick");
        var bottomTickVisible = new Setter(UIElement.VisibilityProperty, Visibility.Visible, "BottomTick");

        return Template<Slider>(CreateSliderBorder(grid),
            When(Slider.TickPlacementProperty, TickPlacement.TopLeft,
                topTickVisible,
                new Setter(SliderTrack.ThumbStyleProperty, leftThumbStyle, "PART_Track"),
                new Setter(FrameworkElement.MarginProperty, new Thickness(2, 5, 0, 5), "TrackBackground")),
            When(Slider.TickPlacementProperty, TickPlacement.BottomRight,
                bottomTickVisible,
                new Setter(SliderTrack.ThumbStyleProperty, rightThumbStyle, "PART_Track"),
                new Setter(FrameworkElement.MarginProperty, new Thickness(0, 5, 2, 5), "TrackBackground")),
            When(Slider.TickPlacementProperty, TickPlacement.Both,
                new Setter(UIElement.VisibilityProperty, Visibility.Visible, "TopTick"),
                new Setter(UIElement.VisibilityProperty, Visibility.Visible, "BottomTick")),
            When(Slider.IsSelectionRangeEnabledProperty, true,
                new Setter(UIElement.VisibilityProperty, Visibility.Visible, "PART_SelectionRange")),
            When(UIElement.IsKeyboardFocusedProperty, true,
                new Setter(SliderTrack.ThumbForegroundProperty, Brushes.Blue, "PART_Track")));
    }
}
