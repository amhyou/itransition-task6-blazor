using collaborative_presentation.Models;

public class Presentation
{
    public int Id { get; set; }
    public string? User { get; set; }
    public string? Title { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<TextElement> TextElements { get; set; } = new List<TextElement>() { };
    public int Slides { get; set; } = 1;

    public HashSet<string> Users { get; set; } = new HashSet<string>() { };
}