using FiddleTuneCollection.Server.Models.Resources;

namespace FiddleTuneCollection.Server.Models;

public class Song
{
  const short AudioResourceTypeID = 1;
  const short SheetMusicResourceTypeID = 2;
  const short VideoResourceTypeID = 3;

  public int SongID { get; set; }
  public Guid SongGuid { get; set; }
  public string? Key { get; set; }
  public Resources.Resources? Resources { get; set; }
  public required string Title { get; set; }
  //public List<Filter>? Filters { get; set; }
  //public List<AudioFile>? AudioFiles { get; set; }
  //public CoverArtFile? CoverArtFile { get; set; }
  //public List<SheetMusicFile>? SheetMusicFiles { get; set; }
  //public Video? Video { get; set; }

  public Song() { }

  //public Song(int songID, List<AudioFile>? audioFiles, CoverArtFile? coverArtFile, List<Filter>? filters, List<SheetMusicFile>? sheetMusicFiles, string title, Video? video)
  //{
  //  SongID = songID;
  //  AudioFiles = audioFiles;
  //  CoverArtFile = coverArtFile;
  //  Filters = filters;
  //  SheetMusicFiles = sheetMusicFiles;
  //  Title = title;
  //  Video = video;
  //}

  public Song(int songID, Guid songGuid, string? key, Resources.Resources? resources, string title)
  {
    SongID = songID;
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
        SongID = firstSongDataModel.SongID,
        Title = firstSongDataModel.Title
      };

      foreach (var songDataModel in group)
      {
        if (songDataModel.Resource is not null) {
          var resourceDataModel = songDataModel.Resource;
          var resources =  new Resources.Resources();

          if (resourceDataModel.ResourceTypeID == AudioResourceTypeID)
            {
              var audioFiles = new List<AudioFile>();
              audioFiles.Add(new AudioFile(resourceDataModel.Filename, songDataModel.Title, resourceDataModel.ResourceTypeID, resourceDataModel.ResourceType));

              resources.AudioFiles = audioFiles;
            }
            else if (resourceDataModel.ResourceTypeID == VideoResourceTypeID)
            {
              resources.Video = new Video(resourceDataModel.Filename.ToString());
            }
            else if (resourceDataModel.ResourceTypeID == SheetMusicResourceTypeID)
            {
              song.SheetMusicFiles ??= new List<SheetMusicFile>();
              song.SheetMusicFiles.Add(new SheetMusicFile(resourceDataModel.Filename, songDataModel.Title, resourceDataModel.ResourceTypeID, resourceDataModel.ResourceType));
            }
        }
      }

      return song;
    })];

    return songs;
  }
}
