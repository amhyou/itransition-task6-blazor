namespace collaborative_presentation.Services;
using collaborative_presentation.Models;
using Microsoft.JSInterop;
public class GlobalAppState
{
    private static GlobalAppState? _instance;

    public static GlobalAppState Instance
    {
        get
        {
            if (_instance == null)
                throw new InvalidOperationException("GlobalAppState has not been initialized.");
            return _instance;
        }
    }

    public GlobalAppState()
    {
        _instance = this;
    }

    public List<Presentation> Pres { get; private set; } = new List<Presentation>() { };
    public event Action? OnChange;
    private void NotifyStateChanged() => OnChange?.Invoke();

    public void AddPresentation(string? user, string title)
    {
        var p = new Presentation
        {
            Id = Pres.Count,
            User = user,
            Title = title,
            CreatedAt = DateTime.Now.ToUniversalTime()
        };
        Pres.Add(p);
        Console.WriteLine($"pres added {p.Title}");
        NotifyStateChanged();
    }

    public string AddTextElement(string? user, int presId, int slide)
    {
        var p = new TextElement
        {
            Text = "hello",
            Slide = slide
        };
        Pres[presId].TextElements.Add(p);
        Console.WriteLine("text added");
        NotifyStateChanged();
        return p.Id;
    }

    [JSInvokable]
    public static void UpdateTextElementPosition(int presId, string textId, float x, float y)
    {
        Console.WriteLine(Instance.Pres);
        for (int i = 0; i < Instance.Pres[presId].TextElements.Count; i++)
        {
            if (Instance.Pres[presId].TextElements[i].Id == textId)
            {
                Instance.Pres[presId].TextElements[i].X = x;
                Instance.Pres[presId].TextElements[i].Y = y;
            }
        }
        Console.WriteLine("text was positioned");
    }



    public int AddSlide(string? user, int presId)
    {
        Pres[presId].Slides = Pres[presId].Slides + 1;
        Console.WriteLine($"slide added {Pres[presId].Slides}");
        NotifyStateChanged();
        return Pres[presId].Slides;
    }

    public void AddUser(string? user, int presId)
    {
        Pres[presId].Users.Add(user!);
        NotifyStateChanged();
    }

    public void DeleteUser(string? user, int presId)
    {
        Pres[presId].Users.Remove(user!);
        NotifyStateChanged();
    }

}