using System.Windows.Data;
using System.Windows.Media.Effects;

namespace SunamoWpf.Controls.ToggleSwitch.Templating;

/// <summary>
/// Short helpers for building control templates, styles, brushes and visual states in code.
/// </summary>
internal static class TemplateBuilder
{
    private static readonly DependencyProperty InitializerProperty = DependencyProperty.RegisterAttached(
        "Initializer", typeof(Action<FrameworkElement>), typeof(TemplateBuilder),
        new PropertyMetadata(null, OnInitializerChanged));

    private static void OnInitializerChanged(DependencyObject target, DependencyPropertyChangedEventArgs eventArgs)
    {
        if (target is FrameworkElement element && eventArgs.NewValue is Action<FrameworkElement> initializer)
        {
            initializer(element);
        }
    }

    /// <summary>Creates a factory of a template element, optionally named.</summary>
    public static FrameworkElementFactory Element<T>(string? name = null)
    {
        var factory = new FrameworkElementFactory(typeof(T));
        if (name != null)
        {
            // The factory name registers the part in the template; the property keeps Name set on the element as XAML does.
            factory.Name = name;
            factory.SetValue(FrameworkElement.NameProperty, name);
        }

        return factory;
    }

    /// <summary>Sets a property value shared by all template instances.</summary>
    public static FrameworkElementFactory Set(this FrameworkElementFactory factory, DependencyProperty property, object? value)
    {
        factory.SetValue(property, value);
        return factory;
    }

    /// <summary>Binds a property to a property of the templated control.</summary>
    public static FrameworkElementFactory FromParent(this FrameworkElementFactory factory, DependencyProperty property, DependencyProperty source)
    {
        factory.SetValue(property, new TemplateBindingExtension(source));
        return factory;
    }

    /// <summary>Binds properties to the properties of the same name on the templated control.</summary>
    public static FrameworkElementFactory SameAsParent(this FrameworkElementFactory factory, params DependencyProperty[] properties)
    {
        foreach (var property in properties)
        {
            factory.SetValue(property, new TemplateBindingExtension(property));
        }

        return factory;
    }

    /// <summary>Applies a binding to a property.</summary>
    public static FrameworkElementFactory Bind(this FrameworkElementFactory factory, DependencyProperty property, BindingBase binding)
    {
        factory.SetBinding(property, binding);
        return factory;
    }

    /// <summary>Applies a dynamic resource reference to a property.</summary>
    public static FrameworkElementFactory Resource(this FrameworkElementFactory factory, DependencyProperty property, object resourceKey)
    {
        factory.SetResourceReference(property, resourceKey);
        return factory;
    }

    /// <summary>Appends child factories in the given order.</summary>
    public static FrameworkElementFactory Add(this FrameworkElementFactory factory, params FrameworkElementFactory[] children)
    {
        foreach (var child in children)
        {
            factory.AppendChild(child);
        }

        return factory;
    }

    /// <summary>
    /// Runs code on every created instance of the element; used for objects which must not be shared between instances
    /// (mutable brushes, geometries, transforms and visual states).
    /// </summary>
    public static FrameworkElementFactory Init(this FrameworkElementFactory factory, Action<FrameworkElement> initializer)
    {
        factory.SetValue(InitializerProperty, initializer);
        return factory;
    }

    /// <summary>Adds the visual state groups to every created instance of the element.</summary>
    public static FrameworkElementFactory States(this FrameworkElementFactory factory, Func<VisualStateGroup[]> createGroups)
    {
        return factory.Init(element => AddStates(element, createGroups()));
    }

    /// <summary>Adds the visual state groups to an element.</summary>
    public static void AddStates(FrameworkElement element, params VisualStateGroup[] groups)
    {
        var target = VisualStateManager.GetVisualStateGroups(element);
        foreach (var group in groups)
        {
            target.Add(group);
        }
    }

    /// <summary>Creates a control template with the given visual tree.</summary>
    public static ControlTemplate Template<T>(FrameworkElementFactory visualTree, params TriggerBase[] triggers)
    {
        var template = new ControlTemplate(typeof(T)) { VisualTree = visualTree };
        foreach (var trigger in triggers)
        {
            template.Triggers.Add(trigger);
        }

        return template;
    }

    /// <summary>Creates a property trigger.</summary>
    public static Trigger When(DependencyProperty property, object value, params Setter[] setters)
    {
        var trigger = new Trigger { Property = property, Value = value };
        foreach (var setter in setters)
        {
            trigger.Setters.Add(setter);
        }

        return trigger;
    }

    /// <summary>Adds a setter to the style.</summary>
    public static Style With(this Style style, DependencyProperty property, object? value)
    {
        style.Setters.Add(new Setter(property, value));
        return style;
    }

    /// <summary>Creates a visual state group.</summary>
    public static VisualStateGroup Group(string name, params VisualState[] states)
    {
        var group = new VisualStateGroup { Name = name };
        foreach (var state in states)
        {
            group.States.Add(state);
        }

        return group;
    }

    /// <summary>Adds generated transitions of the given length to the target states.</summary>
    public static VisualStateGroup Transitions(this VisualStateGroup group, TimeSpan duration, params string[] targetStates)
    {
        foreach (var targetState in targetStates)
        {
            group.Transitions.Add(new VisualTransition { GeneratedDuration = new Duration(duration), To = targetState });
        }

        return group;
    }

    /// <summary>Creates a visual state; a storyboard is attached only when animations are given.</summary>
    public static VisualState State(string name, params Timeline[] animations)
    {
        var state = new VisualState { Name = name };
        if (animations.Length > 0)
        {
            var storyboard = new Storyboard();
            foreach (var animation in animations)
            {
                storyboard.Children.Add(animation);
            }

            state.Storyboard = storyboard;
        }

        return state;
    }

    /// <summary>Points an animation to a property of a named template element.</summary>
    public static T Targeting<T>(this T animation, string targetName, PropertyPath property) where T : Timeline
    {
        Storyboard.SetTargetName(animation, targetName);
        Storyboard.SetTargetProperty(animation, property);
        return animation;
    }

    /// <summary>Creates an immediate animation to a number.</summary>
    public static DoubleAnimation Animate(string targetName, DependencyProperty property, double to)
    {
        return new DoubleAnimation { Duration = new Duration(TimeSpan.Zero), To = to }.Targeting(targetName, new PropertyPath(property));
    }

    /// <summary>Creates an immediate opacity animation.</summary>
    public static DoubleAnimation Fade(string targetName, double to)
    {
        return Animate(targetName, UIElement.OpacityProperty, to);
    }

    /// <summary>Creates an animation which sets a value at the start.</summary>
    public static ObjectAnimationUsingKeyFrames SetAtStart(string targetName, DependencyProperty property, object value)
    {
        var animation = new ObjectAnimationUsingKeyFrames();
        animation.KeyFrames.Add(new DiscreteObjectKeyFrame(value, KeyTime.FromTimeSpan(TimeSpan.Zero)));
        return animation.Targeting(targetName, new PropertyPath(property));
    }

    /// <summary>Creates an animation which makes an element visible or collapsed.</summary>
    public static ObjectAnimationUsingKeyFrames Visible(string targetName, Visibility visibility = Visibility.Visible)
    {
        return SetAtStart(targetName, UIElement.VisibilityProperty, visibility);
    }

    /// <summary>Parses a color written as #AARRGGBB, #RRGGBB or a color name.</summary>
    public static Color ColorOf(string text)
    {
        return (Color)ColorConverter.ConvertFromString(text);
    }

    /// <summary>Creates a solid brush; color names give the shared system brushes.</summary>
    public static Brush Solid(string text)
    {
        return (Brush)new BrushConverter().ConvertFromInvariantString(text)!;
    }

    /// <summary>Creates a gradient brush with the stops kept in the given order.</summary>
    public static LinearGradientBrush Gradient(Point start, Point end, params (string Color, double Offset)[] stops)
    {
        var brush = new LinearGradientBrush { StartPoint = start, EndPoint = end };
        foreach (var stop in stops)
        {
            brush.GradientStops.Add(new GradientStop(ColorOf(stop.Color), stop.Offset));
        }

        return brush;
    }

    /// <summary>Creates a top to bottom gradient brush.</summary>
    public static LinearGradientBrush Vertical(params (string Color, double Offset)[] stops)
    {
        return Gradient(new Point(0.5, 0), new Point(0.5, 1), stops);
    }
}
