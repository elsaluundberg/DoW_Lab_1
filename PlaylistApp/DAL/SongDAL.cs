using Npgsql;
using PlaylistApp.Models;

namespace PlaylistApp.DAL
{
    public class SongDAL
    {
        public string ConnectionString { get; set; }

        public SongDAL(IConfiguration configuration)
        {
            ConnectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        // --- METODERNA ---

        // Hämta alla låtar (för Index-vyn)
        public List<Song> GetAllSongs() {}

        // Hämta EN låt via ID (för Details-vyn!)
        public  Task<Song?> GetSongById(int id) {}

        // Lägg till låt (för Create)
        public Task AddSong(Song song) {}

        // Uppdatera låt (för uppdatering i Details)
        public Task UpdateSong(Song song) {}

        // Ta bort låt (för Delete i details)
        public Task DeleteSong(int id) {}
    }
}