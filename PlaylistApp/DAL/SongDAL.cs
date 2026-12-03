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

                String sql = "SELECT id, name, artist_name, album_name, length FROM songs ORDER BY artist_name ASC, name ASC";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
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
                String sql = "SELECT id, name, artist_name, album_name, length FROM songs WHERE id = @id";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);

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
            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();

                // SQL-fråga
                string sql = @"INSERT INTO songs (name, artist_name, album_name, length) 
                            VALUES (@name, @artistName, @albumName, @length)";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    // Packa upp song-objektets egenskaper till parametrarna
                    cmd.Parameters.AddWithValue("@name", song.Name);
                    cmd.Parameters.AddWithValue("@artistName", song.ArtistName);
                    cmd.Parameters.AddWithValue("@albumName", song.AlbumName);
                    cmd.Parameters.AddWithValue("@length", song.Length);

                    //Kör kommandot i databasen
                    cmd.ExecuteNonQuery();
                }
            }

        }

        // Uppdatera låt (för Update/Edit)
        public void UpdateSong(Song song)
        {
            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();

                // SQL-fråga
                string sql = @"UPDATE songs 
                            SET name = @name, artist_name = @artistName, album_name = @albumName, length = @length 
                            WHERE id = @id";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    // Packa upp song-objektets egenskaper till parametrarna
                    cmd.Parameters.AddWithValue("@name", song.Name);
                    cmd.Parameters.AddWithValue("@artistName", song.ArtistName);
                    cmd.Parameters.AddWithValue("@albumName", song.AlbumName);
                    cmd.Parameters.AddWithValue("@length", song.Length);
                    cmd.Parameters.AddWithValue("@id", song.Id);

                    //Kör kommandot i databasen
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Ta bort låt (för Delete)
        public void DeleteSong(int id)
        {

            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();

                // SQL-fråga med platshållare (@id)
                string sql = "DELETE FROM songs WHERE id = @id";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    // 2. Koppla in id-parametern säkert
                    cmd.Parameters.AddWithValue("@id", id);

                    // 3. Kör kommandot i databasen för att ta bort raden
                    cmd.ExecuteNonQuery();
                }
            }
        }    
    }            
}
