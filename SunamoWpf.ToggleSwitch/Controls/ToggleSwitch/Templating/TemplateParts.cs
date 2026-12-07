namespace SunamoWpf.Controls.ToggleSwitch.Templating;

/// <summary>
/// Named template parts which cannot be registered in the name scope of a code built template (brushes, stops, geometries,
/// transforms). They are remembered on the element which owns them.
/// </summary>
internal static class TemplateParts
{
    private static readonly DependencyProperty PartsProperty = DependencyProperty.RegisterAttached(
        "Parts", typeof(Dictionary<string, object>), typeof(TemplateParts));

    /// <summary>Remembers a named part on its owner.</summary>
    public static void Register(DependencyObject owner, string name, object part)
    {
        var parts = (Dictionary<string, object>?)owner.GetValue(PartsProperty);
        if (parts == null)
        {
            parts = new Dictionary<string, object>();
            owner.SetValue(PartsProperty, parts);
        }

        parts[name] = part;
    }

    /// <summary>Returns the part remembered on the owner, or null (custom templates keep using their own names).</summary>
    public static object? Find(DependencyObject? owner, string name)
    {
        var parts = (Dictionary<string, object>?)owner?.GetValue(PartsProperty);
        return parts != null && parts.TryGetValue(name, out var part) ? part : null;
    }
}
