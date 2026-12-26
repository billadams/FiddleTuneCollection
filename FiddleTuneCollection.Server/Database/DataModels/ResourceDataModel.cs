using FiddleTuneCollection.Server.Database.Interfaces;

namespace FiddleTuneCollection.Server.Database.DataModels;

public class InternalResourceDataModel : IResourceDataModel
{
  public int ResourceID { get; }
  public int ResourceTypeID { get; set; }
  public Guid Filename { get; set; }
  public int SongID { get; set; }
  public int FileExtensionID { get; set; }
  public DateTime CreatedOnUTCDateTime { get; set; }
  public DateTime ModifiedOnUTCDateTime { get; set; }

  public InternalResourceDataModel(int resourceID, Guid filename, int resourceTypeID, int songID, int fileExtensionID, DateTime createdOnUTCDateTime, DateTime modifiedOnUTCDateTime)
  {
    ResourceID = resourceID;
    Filename = filename;
    ResourceTypeID = resourceTypeID;
    SongID = songID;
    FileExtensionID = fileExtensionID;
    CreatedOnUTCDateTime = createdOnUTCDateTime;
    ModifiedOnUTCDateTime = modifiedOnUTCDateTime;
  }
}
