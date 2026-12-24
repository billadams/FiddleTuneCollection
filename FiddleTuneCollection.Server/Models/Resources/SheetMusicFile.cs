using FiddleTuneCollection.Server.Models.Interfaces;

namespace FiddleTuneCollection.Server.Models.Resources;

public class SheetMusicFile : IFileResource
{
  public Guid FileName { get; set; }
  public string Title { get; set; }
  public int ResourceTypeID { get; set; }
  public string ResourceType { get; set; }

  public SheetMusicFile(Guid fileName, string title, int resourceTypeID, string resourceType)
  {
    FileName = fileName;
    Title = title;
    ResourceTypeID = resourceTypeID;
    ResourceType = resourceType;
  }
}
