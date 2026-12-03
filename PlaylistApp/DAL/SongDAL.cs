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
        public List<Song> GetAllSongs()
        {
            var songs = new List<Song>();

            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();

                using (var cmd = new NpgsqlCommand("SELECT id, name, artist_name, album_name, length FROM songs ORDER BY artist_name ASC, name ASC", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        songs.Add(new Song
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            ArtistName = reader.GetString(2),
                            AlbumName = reader.GetString(3),
                            Length = reader.GetInt32(4)
                        });
                    }
                }
            }

            return songs;
        }
       // Hämta en låt via ID (för Details-vyn)
        public Song GetSongById(int id)
        {
            // Skapa ett Song-objekt med värdet null (ifall ingen låt hittas)
            Song? song = null;

            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();

                // SQL-fråga som filtrerar på specifikt ID
                using (var cmd = new NpgsqlCommand("SELECT id, name, artist_name, album_name, length FROM songs WHERE id = { id }", conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        // Läs in låtens data om det finns en matchande rad i databasen
                        if (reader.Read())
                        {
                            song = new Song
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                ArtistName = reader.GetString(2),
                                AlbumName = reader.GetString(3),
                                Length = reader.GetInt32(4)
                            };
                        }
                    }
                }
            }

            // Returnera Song-objektet om det hittades, annars null
            return song;
        }

        // Lägg till låt (för Create)
        public void AddSong(Song song)
        {


        }

        // 4. Uppdatera låt (för Update/Edit)
        public void UpdateSong(Song song)
        {
            // Fylls i framöver
        }

        // 5. Ta bort låt (för Delete)
        public void DeleteSong(int id)
        {
            // Fylls i framöver
        }
    }
}