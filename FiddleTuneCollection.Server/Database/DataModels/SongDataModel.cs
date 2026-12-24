namespace FiddleTuneCollection.Server.Database.DataModels;

public class SongDataModel
{
  public int SongID { get; set; }
  public Guid SongGuid { get; set; }
  public string Title { get; set; }
  public string? Key { get; set; }
  public ResourceDataModel? Resource { get; set; }

  public SongDataModel(int songID, Guid songGuid, string title, string? key, ResourceDataModel? resource = null)
  {
    SongID = songID;
    SongGuid = songGuid;
    Title = title;
    Key = key;
    Resource = resource;
  }
}
