namespace FiddleTuneCollection.Server.Database.Interfaces;

public interface IResourceDataModel
{
  public int ResourceID { get; }
  public int ResourceTypeID { get; set; }
  public int SongID { get; set; }
  public DateTime CreatedOnUTCDateTime { get; set; }
  public DateTime ModifiedOnUTCDateTime { get; set; }
}
