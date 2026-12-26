using FiddleTuneCollection.Server.Database.Interfaces;

namespace FiddleTuneCollection.Server.Database.DataModels;

public class YouTubeResourceDataModel : IResourceDataModel
{
  public int ResourceTypeID { get; set; }
  public string Url { get; set; }
  public int SongID { get; set; }
  //public DateTime CreatedOnUTCDateTime { get; set; }
  //public DateTime ModifiedOnUTCDateTime { get; set; }

  public YouTubeResourceDataModel(string url, int resourceTypeID, int songID)
  {
    Url = url;
    ResourceTypeID = resourceTypeID;
    SongID = songID;
    //CreatedOnUTCDateTime = createdOnUTCDateTime;
    //ModifiedOnUTCDateTime = modifiedOnUTCDateTime;
  }
}
