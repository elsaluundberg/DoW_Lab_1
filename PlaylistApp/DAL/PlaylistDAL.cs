using Npgsql;
using PlaylistApp.Models;

namespace PlaylistApp.DAL
{
    public class PlaylistDAL
    {
        public string ConnectionString { get; set; }

        public PlaylistDAL(IConfiguration configuration)
        {
            ConnectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        // Gemensam SELECT med JOIN. Kolumnordningen här måste matcha MapSong nedan.
        private const string SelectSongs = @"SELECT s.id, s.name, s.length, s.album_name, s.artist_id, a.name
                                             FROM songs s
                                             JOIN artists a ON a.id = s.artist_id";

        // Gör om en rad från databasen till ett Song-objekt
        private static Song MapSong(NpgsqlDataReader reader)
        {
            return new Song
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Length = reader.GetInt32(2),
                AlbumName = reader.GetString(3),
                ArtistId = reader.GetInt32(4),
                ArtistName = reader.GetString(5)
            };
        }

        // --- METODERNA ---

        // Hämta låtar med sökning, filter på artist och sortering (för Index-vyn)
        public List<Song> GetSongs(string? search, string? artist, string? sortBy)
        {
            var songs = new List<Song>();

            // ORDER BY kan inte vara en parameter, så vi väljer ett färdigt fragment (whitelist).
            // Användarens text hamnar aldrig i SQL:en.
            string orderBy = sortBy switch
            {
                "name_desc"   => "s.name DESC",
                "artist_asc"  => "a.name ASC, s.name ASC",
                "artist_desc" => "a.name DESC, s.name ASC",
                "length_asc"  => "s.length ASC",
                "length_desc" => "s.length DESC",
                _             => "s.name ASC"
            };

            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();

                string sql = SelectSongs + " WHERE 1 = 1";

                // Lägg bara till villkor när användaren har fyllt i något
                if (!string.IsNullOrWhiteSpace(search))
                {
                    sql += " AND (s.name ILIKE @search OR a.name ILIKE @search OR s.album_name ILIKE @search)";
                }
                if (!string.IsNullOrWhiteSpace(artist))
                {
                    sql += " AND a.name = @artist";
                }

                sql += " ORDER BY " + orderBy;

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    if (!string.IsNullOrWhiteSpace(search))
                    {
                        cmd.Parameters.AddWithValue("@search", "%" + search.Trim() + "%");
                    }
                    if (!string.IsNullOrWhiteSpace(artist))
                    {
                        cmd.Parameters.AddWithValue("@artist", artist);
                    }

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            songs.Add(MapSong(reader));
                        }
                    }
                }
            }

            return songs;
        }

        // Hämta en låt via ID (för Details-vyn). Returnerar null om ingen låt hittas.
        public Song? GetSongById(int id)
        {
            Song? song = null;

            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();

                string sql = SelectSongs + " WHERE s.id = @id";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            song = MapSong(reader);
                        }
                    }
                }
            }

            return song;
        }

        // Lägg till låt (för Create). Sparar artist_id (FK), inte artistens namn.
        public void AddSong(Song song)
        {
            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();

                string sql = @"INSERT INTO songs (name, length, album_name, artist_id)
                               VALUES (@name, @length, @albumName, @artistId)";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@name", song.Name);
                    cmd.Parameters.AddWithValue("@length", song.Length);
                    cmd.Parameters.AddWithValue("@albumName", song.AlbumName);
                    cmd.Parameters.AddWithValue("@artistId", song.ArtistId);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Hittar artistens id, eller skapar artisten om den inte finns
        public int GetOrAddArtist(string name)
        {
            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();

                using (var findCmd = new NpgsqlCommand("SELECT id FROM artists WHERE LOWER(name) = LOWER(@name)", conn))
                {
                    findCmd.Parameters.AddWithValue("@name", name);
                    object? id = findCmd.ExecuteScalar();

                    if (id != null)
                    {
                        return (int)id;
                    }
                }

                using (var addCmd = new NpgsqlCommand("INSERT INTO artists (name) VALUES (@name) RETURNING id", conn))
                {
                    addCmd.Parameters.AddWithValue("@name", name);
                    return (int)addCmd.ExecuteScalar()!;
                }
            }
        }

        // Uppdatera låt (för Edit)
        public void UpdateSong(Song song)
        {
            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();

                string sql = @"UPDATE songs
                               SET name = @name, length = @length, album_name = @albumName, artist_id = @artistId
                               WHERE id = @id";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@name", song.Name);
                    cmd.Parameters.AddWithValue("@length", song.Length);
                    cmd.Parameters.AddWithValue("@albumName", song.AlbumName);
                    cmd.Parameters.AddWithValue("@artistId", song.ArtistId);
                    cmd.Parameters.AddWithValue("@id", song.Id);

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

                string sql = "DELETE FROM songs WHERE id = @id";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Hämta alla artister (till dropplistorna i Index, Create och Edit)
        public List<Artist> GetArtists()
        {
            var artists = new List<Artist>();

            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();

                string sql = "SELECT id, name FROM artists ORDER BY name ASC";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            artists.Add(new Artist
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1)
                            });
                        }
                    }
                }
            }

            return artists;
        }
    }
}