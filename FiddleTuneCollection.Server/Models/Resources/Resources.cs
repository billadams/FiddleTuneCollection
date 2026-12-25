namespace FiddleTuneCollection.Server.Models.Resources;

public class Resources
{
  public List<AudioFile>? AudioFiles { get; set; }
  public List<SheetMusicFile>? SheetMusicFiles { get; set; }
  public Video? Video { get; set; }
  public CoverArtFile? CoverArtFile { get; set; }
}
