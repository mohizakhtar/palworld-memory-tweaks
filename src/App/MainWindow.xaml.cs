using System.Windows;
using PalTweaks.Core.Services;

namespace PalTweaks.App;

public partial class MainWindow : Window
{
    private readonly CheatSession _session;

    public MainWindow(CheatSession session)
    {
        InitializeComponent();
        _session = session;
        AttachStatus.Text = "  [attached]";
        AttachStatus.Foreground = System.Windows.Media.Brushes.LightGreen;
    }

    private void OnApply(object sender, RoutedEventArgs e)
    {
        _session.Apply(new CheatToggles
        {
            EspEnabled = EspEnabled.IsChecked == true,
            ShowBoxes = EspBoxes.IsChecked == true,
            ShowHealth = EspHealth.IsChecked == true,
            AimbotEnabled = AimbotEnabled.IsChecked == true,
            AimbotFov = (int)AimbotFov.Value,
            SpeedHack = SpeedHack.IsChecked == true,
            NoRecoil = NoRecoil.IsChecked == true
        });
    }

    private void OnPanic(object sender, RoutedEventArgs e)
    {
        _session.PanicRestore();
        Close();
    }
}