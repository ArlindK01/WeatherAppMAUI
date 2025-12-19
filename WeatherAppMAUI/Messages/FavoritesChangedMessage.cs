namespace WeatherAppMAUI.Messages;

public class FavoritesChangedMessage
{
    public string City { get; }
    public bool IsAdded { get; }
    public FavoritesChangedMessage(string city, bool isAdded)
    {
        City = city;
        IsAdded = isAdded;
    }
}
