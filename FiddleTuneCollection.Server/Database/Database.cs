using System.Data;
using FiddleTuneCollection.Server.Database.DataModels;
using Microsoft.Data.SqlClient;

namespace FiddleTuneCollection.Server.Database;

public class Database
{
  private readonly SqlConnection _connection;
  private readonly string _connectionString;

  public Database(IConfiguration configuration)
  {
    try
    {
      _connectionString = configuration["ConnectionStrings:LOCAL_SQL_CONNECTIONSTRING"]!;
      _connection = new SqlConnection(_connectionString);
    }
    catch (Exception ex)
    {
      Console.WriteLine($"Error initializing database connection: {ex.Message}");
      throw;
    }
  }

  public List<SongDataModel> GetAllSongs()
  {
    var songDataModels = new List<SongDataModel>();

    using var command = new SqlCommand("Song.Pr_GetSongs", _connection);
    command.CommandType = CommandType.StoredProcedure;

    // Add parameters when needed.

    OpenConnection();

    using SqlDataReader reader = command.ExecuteReader();
    while (reader.Read())
    {
      int id = reader.GetInt32(reader.GetOrdinal("SongID"));
      Guid songGuid = reader.GetGuid(reader.GetOrdinal("SongGuid"));
      var title = reader.GetString(reader.GetOrdinal("Title"));
      string? comment = reader.IsDBNull(reader.GetOrdinal("Comment")) ? null : reader.GetString(reader.GetOrdinal("Comment"));
      string? key = reader.IsDBNull(reader.GetOrdinal("Key")) ? null : reader.GetString(reader.GetOrdinal("Key"));
      string? filename = reader.IsDBNull(reader.GetOrdinal("Filename")) ? null : reader.GetString(reader.GetOrdinal("Filename"));
      string? fileExtension = reader.IsDBNull(reader.GetOrdinal("FileExtension")) ? null : reader.GetString(reader.GetOrdinal("FileExtension"));
      string? youTubeUrl = reader.IsDBNull(reader.GetOrdinal("YouTubeUrl")) ? null : reader.GetString(reader.GetOrdinal("YouTubeUrl"));
      int? resourceTypeID = reader.IsDBNull(reader.GetOrdinal("ResourceTypeID")) ? null : reader.GetInt32(reader.GetOrdinal("ResourceTypeID"));
      string? resourceType = reader.IsDBNull(reader.GetOrdinal("ResourceType")) ? null : reader.GetString(reader.GetOrdinal("ResourceType"));
      string? resourceTitle = reader.IsDBNull(reader.GetOrdinal("ResourceTitle")) ? null : reader.GetString(reader.GetOrdinal("ResourceTitle"));

      var dataModel = new SongDataModel(id, songGuid, title, comment, key, filename, fileExtension, youTubeUrl, resourceTypeID, resourceType, resourceTitle);

      songDataModels.Add(dataModel);
    }

    CloseConnection();

    return songDataModels;
  }

  private void OpenConnection()
  {
    _connection.Open();
  }

  private void CloseConnection()
  {
    _connection.Close();
  }
}
