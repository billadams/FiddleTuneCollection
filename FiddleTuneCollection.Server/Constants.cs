namespace FiddleTuneCollection.Server;

public static class Constants
{
  public static class FileExtensions
  {
    public const string MP3 = ".mp3";
    public const string PDF = ".pdf";
    public const string JPG = ".jpg";
    public const string JPEG = ".jpeg";
    public const string PNG = ".png";

    /// <summary>
    /// Maps file extension IDs to file extension names.
    /// </summary>
    public static readonly Dictionary<int, string> FileExtensionDictionary = new()
    {
      { 1, MP3 },
      { 2, PDF },
      { 3, JPG },
      { 4, JPEG },
      { 5, PNG }
    };
  }
}
