using Avalonia.Controls;
using Avalonia.Interactivity;

namespace katalog;

public partial class AddScreen : UserControl
{
    private readonly MainWindow _window;

    public AddScreen()
    {
        InitializeComponent();
        _window = null!;
    }

    public AddScreen(MainWindow window)
    {
        InitializeComponent();
        _window = window;
    }

    private void OnSaveClick(object? sender, RoutedEventArgs e)
    {
        var title = TitleBox.Text?.Trim();
        if (string.IsNullOrWhiteSpace(title))
        {
            MessageText.Text = "Podaj tytuł.";
            return;
        }

        if (!int.TryParse(YearBox.Text, out var year))
        {
            MessageText.Text = "Rok musi być liczbą.";
            return;
        }

        if (!int.TryParse(RatingBox.Text, out var rating))
        {
            MessageText.Text = "Ocena musi być liczbą.";
            return;
        }

        PositionRepository.Add(new Position(title, year, rating));
        MessageText.Text = "Dodano pozycję.";
        TitleBox.Text = string.Empty;
        YearBox.Text = string.Empty;
        RatingBox.Text = string.Empty;
    }

    private void OnBackClick(object? sender, RoutedEventArgs e)
    {
        _window.ShowList();
    }
}
