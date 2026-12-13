using Avalonia.Controls;
using Avalonia.Interactivity;

namespace katalog;

public partial class ListScreen : UserControl
{
    private readonly MainWindow _window;

    public ListScreen()
    {
        InitializeComponent();
        _window = null!;
    }

    public ListScreen(MainWindow window)
    {
        InitializeComponent();
        _window = window;
        LoadPositions();
    }

    private void LoadPositions()
    {
        PositionList.Items.Clear();
        foreach (var position in PositionRepository.ReadAll())
        {
            PositionList.Items.Add($"{position.Title} ({position.Year})");
        }
    }

    private void OnDetailsClick(object? sender, RoutedEventArgs e)
    {
        var index = PositionList.SelectedIndex;
        var positions = PositionRepository.ReadAll();
        if (index >= 0 && index < positions.Count)
        {
            _window.ShowDetails(positions[index]);
        }
    }

    private void OnAddClick(object? sender, RoutedEventArgs e)
    {
        _window.ShowAdd();
    }

    private void OnCountClick(object? sender, RoutedEventArgs e)
    {
        var lines = PositionRepository.Count();
        CountText.Text = $"Pozycji w pliku: {lines}";
    }
}
