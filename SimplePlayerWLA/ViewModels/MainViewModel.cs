using CommunityToolkit.Mvvm.ComponentModel;

namespace SimplePlayerWLA.ViewModels;

public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    private string _greeting = "Welcome to Avalonia!";
}
