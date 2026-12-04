namespace PlaylistApp.Models
{
    public class Song
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Length { get; set; } // Låtens längd i sekunder
        public string AlbumName { get; set; } = string.Empty;
        
        // Koppling till två relaterade tabeller
        public int ArtistId { get; set; }               // Främmande nyckel (FK)
        public string ArtistName { get; set; } = string.Empty; // Fylls via JOIN
    }
}