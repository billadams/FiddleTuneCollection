namespace FiddleTuneCollection.Server.Models.Resources;

public class Video
{
  public string Url { get; set; }

  public Video(string url)
  {

    Url = url;
  }
}
