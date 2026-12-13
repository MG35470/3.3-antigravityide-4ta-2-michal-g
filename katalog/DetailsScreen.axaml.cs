using Avalonia.Controls;
using Avalonia.Interactivity;

namespace katalog;

public partial class DetailsScreen : UserControl
{
    private readonly MainWindow _window;

    public DetailsScreen()
    {
        InitializeComponent();
        _window = null!;
    }

    public DetailsScreen(MainWindow window, Position position)
    {
        InitializeComponent();
        _window = window;
        TitleText.Text = position.Title;
        YearText.Text = $"Rok wydania: {position.Year}";
        RatingText.Text = $"Ocena: {position.Rating}";
    }

    private void OnBackClick(object? sender, RoutedEventArgs e)
    {
        _window.ShowList();
    }
}
