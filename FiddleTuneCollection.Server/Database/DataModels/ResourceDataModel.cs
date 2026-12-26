using FiddleTuneCollection.Server.Database.Interfaces;

namespace FiddleTuneCollection.Server.Database.DataModels;

public class InternalResourceDataModel : IResourceDataModel
{
  public int ResourceTypeID { get; set; }
  public string? Filename { get; set; }
  public int SongID { get; set; }
  public string? FileExtension { get; set; }
  //public DateTime CreatedOnUTCDateTime { get; set; }
  //public DateTime ModifiedOnUTCDateTime { get; set; }

  public InternalResourceDataModel() { }

  public InternalResourceDataModel(string? filename, int resourceTypeID, int songID, string? fileExtension)
  {
    Filename = filename;
    ResourceTypeID = resourceTypeID;
    SongID = songID;
    FileExtension = fileExtension;
  }
}
