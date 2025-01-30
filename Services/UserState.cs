namespace collaborative_presentation.Services;

public class UserState
{
    public string? Username { get; set; }
    public event Action? OnChange;

    private void NotifyStateChanged() => OnChange?.Invoke();

    public void SetUsername(string name)
    {
        Username = name;
        Console.WriteLine($"username added {name}");
        NotifyStateChanged();
    }
}