using FiddleTuneCollection.Server.Database.Interfaces;

namespace FiddleTuneCollection.Server.Database.DataModels;

public class YouTubeResourceDataModel : IResourceDataModel
{
  public int ResourceID { get; }
  public int ResourceTypeID { get; set; }
  public required string Url { get; set; }
  public int SongID { get; set; }
  public DateTime CreatedOnUTCDateTime { get; set; }
  public DateTime ModifiedOnUTCDateTime { get; set; }

  public YouTubeResourceDataModel(int resourceID, string url, int resourceTypeID, int songID, DateTime createdOnUTCDateTime, DateTime modifiedOnUTCDateTime)
  {
    ResourceID = resourceID;
    Url = url;
    ResourceTypeID = resourceTypeID;
    SongID = songID;
    CreatedOnUTCDateTime = createdOnUTCDateTime;
    ModifiedOnUTCDateTime = modifiedOnUTCDateTime;
  }
}
