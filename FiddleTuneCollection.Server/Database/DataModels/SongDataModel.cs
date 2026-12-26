namespace FiddleTuneCollection.Server.Database.DataModels;

public class SongDataModel
{
  public int SongID { get; set; }
  public Guid SongGuid { get; set; }
  public string Title { get; set; }
  public string? Key { get; set; }
  public List<InternalResourceDataModel>? InternalResources { get; set; }
  public List<YouTubeResourceDataModel>? YouTubeResources { get; set; }

  public SongDataModel(int songID, Guid songGuid, string title, string? key, List<InternalResourceDataModel>? internalResources = null, List<YouTubeResourceDataModel>? youTubeResources = null)
  {
    SongID = songID;
    SongGuid = songGuid;
    Title = title;
    Key = key;
    InternalResources = internalResources;
    YouTubeResources = youTubeResources;
  }
}
