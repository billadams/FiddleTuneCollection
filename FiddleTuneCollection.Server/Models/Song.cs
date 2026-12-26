using FiddleTuneCollection.Server.Models.Resources;

namespace FiddleTuneCollection.Server.Models;

public class Song
{
  const short AudioResourceTypeID = 1;
  const short SheetMusicResourceTypeID = 2;
  const short YouTubeVideoResourceTypeID = 3;

  public int ID { get; set; }
  public Guid SongGuid { get; set; }
  public required string Title { get; set; }
  public string? Comment { get; set; }
  public string? Key { get; set; }
  public Resources.Resources? Resources { get; set; }

  public Song() { }

  public Song(int songID, Guid songGuid, string? key, Resources.Resources? resources, string title)
  {
    ID = songID;
    SongGuid = songGuid;
    Key = key;
    Resources = resources;
    Title = title;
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
        ID = firstSongDataModel.ID,
        Title = firstSongDataModel.Title,
        Comment = firstSongDataModel.Comment,
        Key = firstSongDataModel.Key,
      };

      foreach (var songDataModel in group)
      {
        if (!string.IsNullOrWhiteSpace(songDataModel.Filename))
        {
          var resources =  new Resources.Resources();

          if (songDataModel.ResourceTypeID == AudioResourceTypeID)
          {
            resources.AudioFiles ??= new List<AudioFile>();

            resources.AudioFiles.Add(new AudioFile($"{songDataModel.Filename}.{songDataModel.FileExtension}", songDataModel.Title, songDataModel.ResourceTypeID.Value, songDataModel.ResourceType!));
          }
          else if (songDataModel.ResourceTypeID == YouTubeVideoResourceTypeID)
          {
            resources.Video = new Video(songDataModel.YouTubeUrl!);
          }
          else if (songDataModel.ResourceTypeID == SheetMusicResourceTypeID)
          {
          var sheetMusicFiles = new List<SheetMusicFile>();
            sheetMusicFiles.Add(new SheetMusicFile($"{songDataModel.Filename}.{songDataModel.FileExtension}", songDataModel.Title, songDataModel.ResourceTypeID.Value, songDataModel.ResourceType!));

            resources.SheetMusicFiles = sheetMusicFiles;
          }

          song.Resources = resources;
        }
      }

      return song;
    })];

    return songs;
  }
}
