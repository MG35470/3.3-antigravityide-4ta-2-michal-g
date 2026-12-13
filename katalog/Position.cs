namespace katalog;

public sealed class Position
{
    public Position(string title, int year, int rating)
    {
        Title = title;
        Year = year;
        Rating = rating;
    }

    public string Title { get; }
    public int Year { get; }
    public int Rating { get; }
}
