namespace collaborative_presentation.Models;

public class TextElement
{
    public int Slide { get; set; }
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string? Text { get; set; }
    public float X { get; set; } = 200;
    public float Y { get; set; } = 300;
}
