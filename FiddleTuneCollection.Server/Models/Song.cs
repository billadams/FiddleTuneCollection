using FiddleTuneCollection.Server.Models.Resources;

namespace FiddleTuneCollection.Server.Models;

public class Song
{
  const short AudioResourceTypeID = 1;
  const short SheetMusicResourceTypeID = 2;
  const short VideoResourceTypeID = 3;

  public int ID { get; set; }
  public List<AudioFile>? AudioFiles { get; set; }
  public CoverArtFile? CoverArtFile { get; set; }
  public List<Filter>? Filters { get; set; }
  public List<SheetMusicFile>? SheetMusicFiles { get; set; }
  public required string Title { get; set; }
  public Video? Video { get; set; }

  public Song() { }

  public Song(int id, List<AudioFile>? audioFiles, CoverArtFile? coverArtFile, List<Filter>? filters, List<SheetMusicFile>? sheetMusicFiles, string title, Video? video)
  {
    ID = id;
    AudioFiles = audioFiles;
    CoverArtFile = coverArtFile;
    Filters = filters;
    SheetMusicFiles = sheetMusicFiles;
    Title = title;
    Video = video;
  }

  public static List<Song> GetSongs()
  {
    var database = new Database.Database(new ConfigurationBuilder().AddJsonFile("appsettings.json").Build());
    var songDataModels = database.GetAllSongs();
    var songs = new List<Song>();

    var groupedSongDataModels = songDataModels.GroupBy(s => s.SongGuid);

    songs = [.. groupedSongDataModels.Select(group =>
    {
      var firstSongDataModel = group.First();
      var song = new Song()
      {
        ID = firstSongDataModel.SongID,
        Title = firstSongDataModel.Title
      };

      foreach (var songDataModel in group)
      {
        if (songDataModel.Resource is not null) {
          var resource = songDataModel.Resource;

          if (resource.ResourceTypeID == AudioResourceTypeID)
            {
              song.AudioFiles ??= new List<AudioFile>();
              song.AudioFiles.Add(new AudioFile(resource.Filename, songDataModel.Title, resource.ResourceTypeID, resource.ResourceType));
            }
            else if (resource.ResourceTypeID == VideoResourceTypeID)
            {
              song.Video = new Video(resource.Filename.ToString());
            }
            else if (resource.ResourceTypeID == SheetMusicResourceTypeID)
            {
              song.SheetMusicFiles ??= new List<SheetMusicFile>();
              song.SheetMusicFiles.Add(new SheetMusicFile(resource.Filename, songDataModel.Title, resource.ResourceTypeID, resource.ResourceType));
            }
        }
      }

      return song;
    })];

    return songs;
  }
}
