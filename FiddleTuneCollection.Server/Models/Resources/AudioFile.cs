using FiddleTuneCollection.Server.Models.Interfaces;

namespace FiddleTuneCollection.Server.Models.Resources;

public class AudioFile : IFileResource
{
  public string FileName { get; set; }
  public string ResourceTitle { get; set; }
  public int ResourceTypeID { get; set; }
  public string ResourceType { get; set; }

  public AudioFile(string fileName, string resourceTitle, int resourceTypeID, string resourceType)
  {
    FileName = fileName;
    ResourceTitle = resourceTitle;
    ResourceTypeID = resourceTypeID;
    ResourceType = resourceType;
  }
}
