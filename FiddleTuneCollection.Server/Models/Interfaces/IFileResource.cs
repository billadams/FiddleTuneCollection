namespace FiddleTuneCollection.Server.Models.Interfaces;

public interface IFileResource : IFile
{
  public string ResourceTitle { get; set; }
  public int ResourceTypeID { get; set; }
  public string ResourceType { get; set; }
}
