using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace SimplePlayerWLA.Views;

public partial class MainView : UserControl
{
    public MainView()
    {
        AvaloniaXamlLoader.Load(this);
    }
}