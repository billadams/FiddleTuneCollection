namespace FiddleTuneCollection.Server.Database.DataModels;

public class ResourceDataModel
{
  public Guid Filename { get; set; }
  public int ResourceTypeID { get; set; }
  public required string ResourceType { get; set; }

}
