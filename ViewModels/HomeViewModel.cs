using MusicHub.Models;

namespace MusicHub.ViewModels
{
    public class HomeViewModel
    {
        // os 4 cards do topo: as músicas mais curtidas
        public List<Musica> Hits { get; set; } = new();

        public List<Musica> TopTracks { get; set; } = new();

        public List<Album> Trending { get; set; } = new();

        public List<Album> Releases { get; set; } = new();
    }
}