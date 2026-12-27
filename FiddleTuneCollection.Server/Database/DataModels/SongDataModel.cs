namespace FiddleTuneCollection.Server.Database.DataModels;

public class SongDataModel
{
  public int ID { get; set; }
  public Guid SongGuid { get; set; }
  public string Title { get; set; }
  public string? Comment { get; set; }
  public string? Key { get; set; }
  public string? Filename { get; set; }
  public string? FileExtension { get; set; }
  public string? YouTubeUrl { get; set; }
  public int? ResourceTypeID { get; set; }
  public string? ResourceType { get; set; }
  public string? ResourceTitle { get; set; }

  public SongDataModel(int id, Guid songGuid, string title, string? comment, string? key, string? fileName, string? fileExtension, string? youTubeUrl, int? resourceTypeID, string? resourceType, string? resourceTitle)
  {
    ID = id;
    SongGuid = songGuid;
    Title = title;
    Comment = comment;
    Key = key;
    Filename = fileName;
    FileExtension = fileExtension;
    YouTubeUrl = youTubeUrl;
    ResourceTypeID = resourceTypeID;
    ResourceType = resourceType;
    ResourceTitle = resourceTitle;
  }
}
