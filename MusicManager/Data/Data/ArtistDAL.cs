using Npgsql;
using MusicManager.Models;

namespace MusicManager.Data
{
    public class ArtistDAL
    {
        private readonly DatabaseConnection _databaseConnection;

        public ArtistDAL(DatabaseConnection databaseConnection)
        {
            _databaseConnection = databaseConnection;
        }

        public async Task<List<Artist>> GetAllArtistsAsync()
        {
            var artists = new List<Artist>();

            using var connection = _databaseConnection.GetConnection();

            await connection.OpenAsync();

            string sql = @"
                SELECT ar_id, ar_name, ar_birth_year, ar_country
                FROM artists
                ORDER BY ar_name;";

            using var command = new NpgsqlCommand(sql, connection);

            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                var artist = new Artist
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    BirthYear = reader.IsDBNull(2) ? null : reader.GetInt32(2),
                    Country = reader.GetString(3)
                };

                artists.Add(artist);
            }

            return artists;
        }




public async Task<List<ArtistAndSongsModel>> GetArtistsAndSongsAsync(string searchTerm = "", string country = "", string sortOrder = "name_asc")
{
    var artists = new List<ArtistAndSongsModel>();

    using var connection = _databaseConnection.GetConnection();
    await connection.OpenAsync();

    string orderBy = sortOrder switch
    {
        "name_desc" => "a.ar_name DESC", "birth_asc" => "a.ar_birth_year ASC NULLS LAST",
        "birth_desc" => "a.ar_birth_year DESC NULLS LAST", "song_asc" => "song_titles ASC NULLS LAST", "song_desc" => "song_titles DESC NULLS LAST",
        _ => "a.ar_name ASC"
    };

    string sql = $@"
        SELECT
            a.ar_id,
            a.ar_name,
            a.ar_birth_year,
            a.ar_country,
            STRING_AGG(s.so_title, ', ' ORDER BY s.so_title) AS song_titles
        FROM artists a
        LEFT JOIN songs_artists sa ON a.ar_id = sa.ar_id
        LEFT JOIN songs s ON sa.so_id = s.so_id
        WHERE (a.ar_name ILIKE @search OR s.so_title ILIKE @search)
        AND (@country = '' OR a.ar_country = @country)
        GROUP BY
            a.ar_id,
            a.ar_name,
            a.ar_birth_year,
            a.ar_country
        ORDER BY {orderBy};";

    using var command = new NpgsqlCommand(sql, connection);
    command.Parameters.AddWithValue("@search", "%" + searchTerm + "%");
    command.Parameters.AddWithValue("@country", country);
    using var reader = await command.ExecuteReaderAsync();

    while (await reader.ReadAsync())
    {
        var artist = new ArtistAndSongsModel
        {
            Id = reader.GetInt32(0),
            Name = reader.GetString(1),
            BirthYear = reader.IsDBNull(2) ? null : reader.GetInt32(2),
            Country = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
            SongTitles = reader.IsDBNull(4) ? "Inga registrerade låtar" : reader.GetString(4)
        };

        artists.Add(artist);
    }

    return artists;
}


public async Task<List<string>> GetAllCountriesAsync()
{
    var countries = new List<string>();
    using var connection = _databaseConnection.GetConnection();
    await connection.OpenAsync();

    string sql = @"
        SELECT DISTINCT ar_country
        FROM artists
        WHERE ar_country IS NOT NULL
        ORDER BY ar_country;";

    using var command = new NpgsqlCommand(sql, connection);
    using var reader = await command.ExecuteReaderAsync();
    while (await reader.ReadAsync())
    {
        countries.Add(reader.GetString(0));
    }

    return countries;
}




        public async Task<Artist?> GetArtistByIdAsync(int id)
        {
            using var connection = _databaseConnection.GetConnection();

            await connection.OpenAsync();

            string sql = @"
                SELECT ar_id, ar_name, ar_birth_year, ar_country
                FROM artists
                WHERE ar_id = @id;";

            using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("@id", id);

            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new Artist
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    BirthYear = reader.IsDBNull(2) ? null : reader.GetInt32(2),
                    Country = reader.GetString(3)
                };
            }

            return null;
        }

        public async Task AddArtistAsync(Artist artist)
        {
           using var connection = _databaseConnection.GetConnection();
           await connection.OpenAsync();

           string sql = @"
                INSERT INTO artists (ar_name, ar_birth_year, ar_country)
                VALUES (@name, @birthYear, @country);";

            using var command = new NpgsqlCommand(sql, connection);

            command.Parameters.AddWithValue("@name", artist.Name);
            command.Parameters.AddWithValue("@birthYear", artist.BirthYear.HasValue ? artist.BirthYear.Value : DBNull.Value);
            command.Parameters.AddWithValue("@country", artist.Country);
            await command.ExecuteNonQueryAsync();
        }

        public async Task UpdateArtistAsync(Artist artist)
        {
            using var connection = _databaseConnection.GetConnection();
            await connection.OpenAsync();

            string sql = @"
                UPDATE artists
                SET ar_name = @name,
                    ar_birth_year = @birthYear,
                    ar_country = @country
                WHERE ar_id = @id;";

            using var command = new NpgsqlCommand(sql, connection);

            
            command.Parameters.AddWithValue("@name", artist.Name);
            command.Parameters.AddWithValue("@birthYear", artist.BirthYear.HasValue ? artist.BirthYear.Value : DBNull.Value);
            command.Parameters.AddWithValue("@country", artist.Country);
            command.Parameters.AddWithValue("@id", artist.Id);

            await command.ExecuteNonQueryAsync();
        }



        public async Task DeleteArtistAsync(int id)
        {
            using var connection = _databaseConnection.GetConnection();
            await connection.OpenAsync();

            string sql = @"
                DELETE FROM artists
                WHERE ar_id = @id;";

            using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("@id", id);

            await command.ExecuteNonQueryAsync();
        }

        public async Task<List<ArtistAndSongsCount>> GetArtistSongCountsAsync()
{
    var results = new List<ArtistAndSongsCount>();

    using var connection = _databaseConnection.GetConnection();
    await connection.OpenAsync();

    string sql = @"
        SELECT
            a.ar_name,
            COUNT(sa.so_id) AS song_count
        FROM artists a
        LEFT JOIN songs_artists sa ON a.ar_id = sa.ar_id
        GROUP BY a.ar_id, a.ar_name
        ORDER BY song_count DESC, a.ar_name;";

    using var command = new NpgsqlCommand(sql, connection);
    using var reader = await command.ExecuteReaderAsync();

    while (await reader.ReadAsync())
    {
        results.Add(new ArtistAndSongsCount
        {
            ArtistName = reader.GetString(0),
            SongCount = reader.GetInt32(1)
        });
    }

    return results;
}

public async Task<List<Song>> GetAllSongsAsync()
{
    var songs = new List<Song>();

    using var connection = _databaseConnection.GetConnection();
    await connection.OpenAsync();

    string sql = @"
        SELECT so_id, so_title
        FROM songs
        ORDER BY so_title;";

    using var command = new NpgsqlCommand(sql, connection);
    using var reader = await command.ExecuteReaderAsync();

    while (await reader.ReadAsync())
    {
        songs.Add(new Song
        {
            Id = reader.GetInt32(0),
            Title = reader.GetString(1)
        });
    }

    return songs;
}

public async Task AddSongToArtistAsync(int artistId, int songId)
{
    using var connection = _databaseConnection.GetConnection();
    await connection.OpenAsync();

    string sql = @"
        INSERT INTO songs_artists (ar_id, so_id)
        VALUES (@artistId, @songId)
        ON CONFLICT (so_id, ar_id) DO NOTHING;";

    using var command = new NpgsqlCommand(sql, connection);

    command.Parameters.AddWithValue("@artistId", artistId);
    command.Parameters.AddWithValue("@songId", songId);

    await command.ExecuteNonQueryAsync();
}

    }
}