using System.Globalization;
using System.Windows;

namespace Nightfarerpie.App;

public partial class SettingsWindow : Window
{
    public double OverlayOpacity { get; private set; }

    public SettingsWindow(double currentOpacity)
    {
        InitializeComponent();
        OverlayOpacity = currentOpacity;
        OpacitySlider.Value = currentOpacity;
    }

    private void OnOkClicked(object sender, RoutedEventArgs e)
    {
        OverlayOpacity = OpacitySlider.Value;
        DialogResult = true;
    }
}

