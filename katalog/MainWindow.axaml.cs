using Avalonia.Controls;
using Avalonia.Interactivity;

namespace katalog;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        ShowList();
    }

    public void ShowList()
    {
        ScreenHost.Children.Clear();
        ScreenHost.Children.Add(new ListScreen(this));
    }

    public void ShowDetails(Position position)
    {
        ScreenHost.Children.Clear();
        ScreenHost.Children.Add(new DetailsScreen(this, position));
    }

    public void ShowAdd()
    {
        ScreenHost.Children.Clear();
        ScreenHost.Children.Add(new AddScreen(this));
    }
}