using FiddleTuneCollection.Server.Models.Interfaces;

namespace FiddleTuneCollection.Server.Models.Resources;

public class SheetMusicFile : IFileResource
{
  public string FileName { get; set; }
  public string ResourceTitle { get; set; }
  public int ResourceTypeID { get; set; }
  public string ResourceType { get; set; }

  public SheetMusicFile(string fileName, string title, int resourceTypeID, string resourceType)
  {
    FileName = fileName;
    ResourceTitle = title;
    ResourceTypeID = resourceTypeID;
    ResourceType = resourceType;
  }
}
