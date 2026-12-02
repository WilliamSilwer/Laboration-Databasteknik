namespace MusicManager.Models
{
    public class ArtistAndSongsModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int? BirthYear { get; set; }
        public string Country { get; set; } = string.Empty;
        public string SongTitles { get; set; } = string.Empty;
    }
}