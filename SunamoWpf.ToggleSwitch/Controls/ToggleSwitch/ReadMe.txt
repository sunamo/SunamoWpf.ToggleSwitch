Merge the ToggleSwitch resources in the application startup code:

    Resources.MergedDictionaries.Add(new SunamoWpf.Controls.ToggleSwitch.Assets.StylesDictionary());
    Resources.MergedDictionaries.Add(new SunamoWpf.Controls.ToggleSwitch.Assets.ToggleSwitchStylesDictionary());
    Resources["VisibilityConverter"] = new System.Windows.Controls.BooleanToVisibilityConverter();

	Always place the control in a Grid column/row sized Auto.