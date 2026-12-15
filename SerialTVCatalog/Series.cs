using System; using System.Collections.Generic; using System.IO; using System.Web.Script.Serialization;
namespace SerialTVCatalog {
 public class Series { public string Title {get;set;} public string Genre {get;set;} public int Year {get;set;} public int Seasons {get;set;} public string Description {get;set;} public string Poster {get;set;} }
 internal static class CatalogStore {
  static string FilePath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SerialTVCatalog", "series.json");
  public static List<Series> Load() { try { if(File.Exists(FilePath)) return new JavaScriptSerializer().Deserialize<List<Series>>(File.ReadAllText(FilePath)) ?? new List<Series>(); } catch {} return new List<Series>(); }
  public static void Save(List<Series> data) { Directory.CreateDirectory(Path.GetDirectoryName(FilePath)); File.WriteAllText(FilePath,new JavaScriptSerializer{MaxJsonLength=int.MaxValue}.Serialize(data)); }
 }
}
