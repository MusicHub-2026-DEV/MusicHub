namespace MusicHub.ViewModels;

public class MusicaViewModel
{
    public string Name { get; set; } = null!;
    public string Artist { get; set; } = null!;
    public string? Cover { get; set; }
    public int DurationMs { get; set; }
    public string? SpotifyUri { get; set; }
    public string? AudioPath { get; set; }
}