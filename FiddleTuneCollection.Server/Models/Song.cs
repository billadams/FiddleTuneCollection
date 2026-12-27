using FiddleTuneCollection.Server.Database.DataModels;
using FiddleTuneCollection.Server.Models.Resources;

namespace FiddleTuneCollection.Server.Models;

public class Song
{
  const short AudioResourceTypeID = 1;
  const short SheetMusicResourceTypeID = 2;
  const short YouTubeVideoResourceTypeID = 3;

  public int ID { get; set; }
  public Guid SongGuid { get; set; }
  public string Title { get; set; }
  public string? Comment { get; set; }
  public string? Key { get; set; }
  public Resources.Resources? Resources { get; set; }

  public Song(int songID, Guid songGuid, string title, string? comment, string? key, Resources.Resources? resources)
  {
    ID = songID;
    SongGuid = songGuid;
    Title = title;
    Comment = comment;
    Key = key;
    Resources = resources;
  }

  public static List<Song> GetSongs()
  {
    var database = new Database.Database(new ConfigurationBuilder().AddJsonFile("appsettings.json").Build());
    var songDataModels = database.GetAllSongs();
    var songs = new List<Song>();

    IEnumerable<IGrouping<Guid, SongDataModel>> groupedSongDataModels = Enumerable.Empty<IGrouping<Guid, SongDataModel>>();
    groupedSongDataModels = songDataModels.GroupBy(s => s.SongGuid);

    songs = [.. groupedSongDataModels.Select(group =>
    {
      var firstSongDataModel = group.First();
      var song = new Song(firstSongDataModel.ID, firstSongDataModel.SongGuid, firstSongDataModel.Title, firstSongDataModel.Comment, firstSongDataModel.Key, new Models.Resources.Resources());

      var resources =  new Resources.Resources();

      foreach (var songDataModel in group)
      {
        if (!string.IsNullOrWhiteSpace(songDataModel.Filename))
        {
          string resourceTitle = !string.IsNullOrWhiteSpace(songDataModel.ResourceTitle) ? songDataModel.ResourceTitle : songDataModel.Title;

          if (songDataModel.ResourceTypeID == AudioResourceTypeID)
          {
            resources.AudioFiles ??= new List<AudioFile>();

            resources.AudioFiles.Add(new AudioFile($"{songDataModel.Filename}.{songDataModel.FileExtension}", resourceTitle, songDataModel.ResourceTypeID.Value, songDataModel.ResourceType!));
          }
          else if (songDataModel.ResourceTypeID == SheetMusicResourceTypeID)
          {
            resources.SheetMusicFiles ??= new List<SheetMusicFile>();

            resources.SheetMusicFiles.Add(new SheetMusicFile($"{songDataModel.Filename}.{songDataModel.FileExtension}", resourceTitle, songDataModel.ResourceTypeID.Value, songDataModel.ResourceType!));
          }
        }

        if (songDataModel.ResourceTypeID == YouTubeVideoResourceTypeID && !string.IsNullOrWhiteSpace(songDataModel.YouTubeUrl))
        {
          resources.Video = new Video(songDataModel.YouTubeUrl);
        }
      }

      song.Resources = resources;

      return song;
    })];

    return songs;
  }
}
