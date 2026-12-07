// SunamoWpfControlsToggleSwitch
namespace SunamoWpf.Controls.ToggleSwitch;

public partial class HorizontalToggleSwitchWithLabel : UserControl
{
    /// <summary>
    /// Initializes a new instance of the horizontal toggle switch with label class.
    /// </summary>
    public HorizontalToggleSwitchWithLabel()
    {
        try
        {
            InitializeComponent();
        }
        catch (Exception)
        {
#if DEBUG
            Debugger.Break();
#endif
        }
    }

    /// <summary>
    /// The label.
    /// </summary>
    public string Label
    {
        set => tb.Text = value;
    }

    internal TextBlock tb = null!;
    /// <summary>The toggle switch shown next to the label.</summary>
    public HorizontalToggleSwitch monitorClipboard = null!;
    private bool _isUiBuilt;

    /// <summary>Builds the layout of the control; calling it again does nothing.</summary>
    public void InitializeComponent()
    {
        if (_isUiBuilt)
        {
            return;
        }

        _isUiBuilt = true;

        var grid = new Grid();
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(25) });

        tb = new TextBlock
        {
            Name = "tb",
            Text = "Monitor clipboard: ",
            VerticalAlignment = VerticalAlignment.Center,
            Padding = new Thickness(10, 0, 10, 0)
        };
        monitorClipboard = new HorizontalToggleSwitch { Name = "monitorClipboard", IsChecked = false };
        Grid.SetColumn(monitorClipboard, 1);
        grid.Children.Add(tb);
        grid.Children.Add(monitorClipboard);

        NameScope.SetNameScope(this, new NameScope());
        RegisterName("tb", tb);
        RegisterName("monitorClipboard", monitorClipboard);
        Content = grid;
    }
}
