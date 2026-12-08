using MusicHub.Models;

namespace MusicHub.ViewModels
{
    public class HomeViewModel
    {
        public List<Musica> TopTracks { get; set; } = new();

        public List<Album> Trending { get; set; } = new();

        public List<Album> Releases { get; set; } = new();
    }
}