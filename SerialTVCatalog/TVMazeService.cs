using System;
using System.Collections.Generic;
using System.Net;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

namespace SerialTVCatalog
{
    /// <summary>Клиент TVMaze API. Для публичного поиска ключ API не требуется.</summary>
    internal static class TVMazeService
    {
        private const string ApiRoot = "https://api.tvmaze.com";

        public static List<Series> Search(string query)
        {
            string url = ApiRoot + "/search/shows?q=" + Uri.EscapeDataString(query);
            object[] results = Get(url) as object[] ?? new object[0];
            var shows = new List<Series>();
            foreach (object result in results)
            {
                var row = result as Dictionary<string, object>;
                var show = row == null ? null : row["show"] as Dictionary<string, object>;
                if (show != null) shows.Add(ParseShow(show));
            }
            return shows;
        }

        public static Series GetDetails(Series series)
        {
            if (series.TvMazeId <= 0)
            {
                List<Series> matches = Search(series.Title);
                foreach (Series match in matches)
                {
                    if (String.Equals(match.Title, series.Title, StringComparison.OrdinalIgnoreCase))
                    {
                        series.TvMazeId = match.TvMazeId;
                        if (String.IsNullOrWhiteSpace(series.Description)) series.Description = match.Description;
                        if (String.IsNullOrWhiteSpace(series.Poster)) series.Poster = match.Poster;
                        break;
                    }
                }
            }
            if (series.TvMazeId <= 0) return series;
            string url = ApiRoot + "/shows/" + series.TvMazeId + "?embed[]=cast";
            var show = Get(url) as Dictionary<string, object>;
            if (show == null) return series;

            series.Description = CleanText(Value(show, "summary"));
            series.OfficialUrl = Value(show, "officialSite");
            string poster = ImageUrl(show);
            if (!String.IsNullOrWhiteSpace(poster)) series.Poster = poster;
            if (String.IsNullOrWhiteSpace(series.TrailerUrl))
                series.TrailerUrl = "https://www.youtube.com/results?search_query=" + Uri.EscapeDataString(series.Title + " official trailer");
            if (String.IsNullOrWhiteSpace(series.WikiUrl))
                series.WikiUrl = "https://en.wikipedia.org/wiki/" + Uri.EscapeDataString(series.Title.Replace(' ', '_'));
            object seasonResponse = Get(ApiRoot + "/shows/" + series.TvMazeId + "/seasons");
            series.Seasons = (seasonResponse as object[] ?? new object[0]).Length;
            object embedded;
            if (show.TryGetValue("_embedded", out embedded))
            {
                var embeddedData = embedded as Dictionary<string, object>;
                object castValue;
                if (embeddedData != null && embeddedData.TryGetValue("cast", out castValue))
                {
                    var cast = new List<string>();
                    foreach (object entry in castValue as object[] ?? new object[0])
                    {
                        var castRow = entry as Dictionary<string, object>;
                        var person = castRow == null ? null : castRow["person"] as Dictionary<string, object>;
                        if (person != null) cast.Add(Value(person, "name"));
                    }
                    series.Cast = string.Join(", ", cast);
                }
            }
            return series;
        }

        private static object Get(string url)
        {
            using (var client = new WebClient())
            {
                client.Encoding = System.Text.Encoding.UTF8;
                client.Headers[HttpRequestHeader.UserAgent] = "SerialTVCatalog/1.0";
                string json = client.DownloadString(url);
                return new JavaScriptSerializer { MaxJsonLength = int.MaxValue }.DeserializeObject(json);
            }
        }

        private static Series ParseShow(Dictionary<string, object> show)
        {
            var genres = new List<string>();
            object genreValue;
            if (show.TryGetValue("genres", out genreValue))
                foreach (object genre in genreValue as object[] ?? new object[0]) genres.Add(Convert.ToString(genre));

            int premieredYear = 0;
            DateTime premiered;
            if (DateTime.TryParse(Value(show, "premiered"), out premiered)) premieredYear = premiered.Year;
            string title = Value(show, "name");
            string wiki = "https://en.wikipedia.org/wiki/" + Uri.EscapeDataString(title.Replace(' ', '_'));
            List<string> localizedGenres = new List<string>();
            foreach (string apiGenre in genres)
            {
                string localized = MatchGenre(new List<string> { apiGenre });
                if (!localizedGenres.Contains(localized)) localizedGenres.Add(localized);
            }
            string primaryGenre = localizedGenres.Count == 0 ? "Драма" : localizedGenres[0];
            var series = new Series
            {
                TvMazeId = Number(show, "id"),
                Title = title,
                Genre = primaryGenre,
                Genres = String.Join(", ", localizedGenres),
                Country = CountryName(show),
                Language = Value(show, "language"),
                Status = Value(show, "status"),
                Type = Value(show, "type"),
                Rating = DecimalValue(show, "rating", "average"),
                Popularity = DecimalValue(show, "weight"),
                Year = premieredYear,
                Seasons = 0,
                Description = CleanText(Value(show, "summary")),
                Poster = ImageUrl(show),
                TrailerUrl = "https://www.youtube.com/results?search_query=" + Uri.EscapeDataString(title + " official trailer"),
                WikiUrl = wiki,
                OfficialUrl = Value(show, "officialSite")
            };
            return series;
        }

        private static string CountryName(Dictionary<string, object> show)
        {
            foreach (string source in new[] { "network", "webChannel" })
            {
                object value;
                if (!show.TryGetValue(source, out value) || !(value is Dictionary<string, object>)) continue;
                object countryValue;
                var channel = (Dictionary<string, object>)value;
                if (!channel.TryGetValue("country", out countryValue) || !(countryValue is Dictionary<string, object>)) continue;
                var country = (Dictionary<string, object>)countryValue;
                object name;
                if (country.TryGetValue("name", out name) && name != null) return Convert.ToString(name);
            }
            return "Не указана";
        }

        private static double DecimalValue(Dictionary<string, object> values, string key, string childKey = null)
        {
            object value;
            if (!values.TryGetValue(key, out value) || value == null) return 0;
            if (childKey != null)
            {
                var nested = value as Dictionary<string, object>;
                if (nested == null || !nested.TryGetValue(childKey, out value) || value == null) return 0;
            }
            double result;
            return double.TryParse(Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture), System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out result) ? result : 0;
        }

        private static string MatchGenre(List<string> apiGenres)
        {
            var pairs = new Dictionary<string, string>
            {
                { "Drama", "Драма" }, { "Comedy", "Комедия" }, { "Thriller", "Триллер" },
                { "Horror", "Ужасы" }, { "Science-Fiction", "Фантастика" }, { "Fantasy", "Фэнтези" },
                { "Mystery", "Детектив" }, { "Crime", "Криминал" }, { "Romance", "Мелодрама" },
                { "History", "Исторический" }, { "Anime", "Аниме" }, { "Medical", "Медицинский" },
                { "Action", "Шпионский" }, { "Adventure", "Фэнтези" }, { "War", "Исторический" }
            };
            foreach (string genre in apiGenres)
                if (pairs.ContainsKey(genre)) return pairs[genre];
            return "Драма";
        }

        private static string ImageUrl(Dictionary<string, object> show)
        {
            object image;
            if (show.TryGetValue("image", out image) && image is Dictionary<string, object>)
                return Convert.ToString(((Dictionary<string, object>)image).ContainsKey("original")
                    ? ((Dictionary<string, object>)image)["original"] : ((Dictionary<string, object>)image)["medium"]);
            return "";
        }

        private static int Number(Dictionary<string, object> values, string key)
        {
            int result;
            return int.TryParse(Value(values, key), out result) ? result : 0;
        }

        private static string Value(Dictionary<string, object> values, string key)
        {
            object value;
            return values.TryGetValue(key, out value) && value != null ? Convert.ToString(value) : "";
        }

        private static string CleanText(string html)
        {
            string text = Regex.Replace(html ?? "", "<[^>]+>", " ");
            return WebUtility.HtmlDecode(Regex.Replace(text, @"\s+", " ")).Trim();
        }
    }
}
