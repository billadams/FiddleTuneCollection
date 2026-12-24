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
      _connectionString = configuration["ConnectionStrings:AZURE_SQL_CONNECTIONSTRING"]!;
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
    var songs = new List<SongDataModel>();

    using var command = new SqlCommand("dbo.Pr_GetSongs", _connection);
    command.CommandType = CommandType.StoredProcedure;

    // Add parameters when needed.

    OpenConnection();

    using SqlDataReader reader = command.ExecuteReader();
    while (reader.Read())
    {
      int songID = reader.GetInt32(reader.GetOrdinal("SongID"));
      Guid songGuid = reader.GetGuid(reader.GetOrdinal("SongGuid"));
      var title = reader.GetString(reader.GetOrdinal("Title"));
      Guid? filename = reader.IsDBNull(reader.GetOrdinal("Filename")) ? null : reader.GetGuid(reader.GetOrdinal("Filename"));
      int? resourceTypeID = reader.IsDBNull(reader.GetOrdinal("ResourceTypeID")) ? null : reader.GetInt32(reader.GetOrdinal("ResourceTypeID"));
      string? resourceType = reader.IsDBNull(reader.GetOrdinal("ResourceType")) ? null : reader.GetString(reader.GetOrdinal("ResourceType"));
      string? songKey = reader.IsDBNull(reader.GetOrdinal("SongKey")) ? null : reader.GetString(reader.GetOrdinal("SongKey"));

      ResourceDataModel? resource = null;
      if (filename.HasValue && resourceTypeID.HasValue && !string.IsNullOrWhiteSpace(resourceType))
      {
        resource = new ResourceDataModel
        {
          Filename = filename.Value,
          ResourceTypeID = resourceTypeID.Value,
          ResourceType = resourceType
        };
      }

      var song = new SongDataModel(songID, songGuid, title, songKey, resource);

      songs.Add(song);
    }

    CloseConnection();

    return songs;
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
