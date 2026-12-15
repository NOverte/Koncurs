using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Web.Script.Serialization;

namespace SerialTVCatalog
{
    /// <summary>TMDB client. Accepts a v4 Read Access Token or a v3 API key.</summary>
    internal static class TMDbService
    {
        private const string ApiRoot = "https://api.themoviedb.org/3";
        private const string ImageRoot = "https://image.tmdb.org/t/p/w185";

        public static string LoadToken()
        {
            try
            {
                string path = SettingsPath;
                if (!File.Exists(path)) return "";
                byte[] protectedBytes = File.ReadAllBytes(path);
                return Encoding.UTF8.GetString(ProtectedData.Unprotect(protectedBytes, null, DataProtectionScope.CurrentUser));
            }
            catch { return ""; }
        }

        public static void SaveToken(string token)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath));
            byte[] value = Encoding.UTF8.GetBytes(token ?? "");
            File.WriteAllBytes(SettingsPath, ProtectedData.Protect(value, null, DataProtectionScope.CurrentUser));
        }

        private static string SettingsPath => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SerialTVCatalog", "tmdb-token.dat");

        public static List<Series> Search(string query, string token, string language, int page = 1)
        {
            string url = ApiRoot + "/search/tv?query=" + Uri.EscapeDataString(query) +
                "&language=" + Uri.EscapeDataString(language) + "&page=" + page;
            object[] rows = Get(url, token)["results"] as object[] ?? new object[0];
            var results = new List<Series>();
            foreach (object row in rows)
            {
                var data = row as Dictionary<string, object>;
                if (data != null) results.Add(ToSeries(data));
            }
            return results;
        }

        public static List<Series> Popular(string token, string language, int page)
        {
            string url = ApiRoot + "/tv/popular?language=" + Uri.EscapeDataString(language) + "&page=" + page;
            object[] rows = Get(url, token)["results"] as object[] ?? new object[0];
            var results = new List<Series>();
            foreach (object row in rows)
            {
                var data = row as Dictionary<string, object>;
                if (data != null) results.Add(ToSeries(data));
            }
            return results;
        }

        public static Series Enrich(Series series, string token, string language)
        {
            if (series.TmdbId <= 0)
            {
                List<Series> matches = Search(series.Title, token, language);
                Series match = null;
                foreach (Series candidate in matches)
                {
                    if (String.Equals(candidate.Title, series.Title, StringComparison.OrdinalIgnoreCase))
                    {
                        match = candidate;
                        break;
                    }
                }
                if (match == null && matches.Count > 0) match = matches[0];
                if (match != null)
                {
                    series.TmdbId = match.TmdbId;
                    if (!String.IsNullOrWhiteSpace(match.Title)) series.Title = match.Title;
                    series.Poster = match.Poster;
                    series.Rating = match.Rating;
                    series.Popularity = match.Popularity;
                    series.Genre = match.Genre;
                    series.Genres = match.Genres;
                    series.Country = match.Country;
                    series.Language = match.Language;
                    if (!String.IsNullOrWhiteSpace(match.Description)) series.Description = match.Description;
                }
            }
            if (series.TmdbId <= 0) return series;

            var details = Get(ApiRoot + "/tv/" + series.TmdbId + "?language=" + Uri.EscapeDataString(language) + "&append_to_response=credits,videos", token);
            string overview = Text(details, "overview");
            if (!String.IsNullOrWhiteSpace(overview)) series.Description = overview;
            series.Seasons = Number(details, "number_of_seasons");
            series.Status = Text(details, "status");
            series.OfficialUrl = Text(details, "homepage");
            string posterPath = Text(details, "poster_path");
            if (!String.IsNullOrWhiteSpace(posterPath)) series.Poster = ImageRoot + posterPath;
            series.Cast = ReadCast(details);
            series.TrailerUrl = ReadTrailer(details, series.Title);
            return series;
        }

        private static Series ToSeries(Dictionary<string, object> data)
        {
            string title = Text(data, "name");
            string year = Text(data, "first_air_date");
            DateTime date;
            int premiered = DateTime.TryParse(year, out date) ? date.Year : 0;
            var ids = data.ContainsKey("genre_ids") ? data["genre_ids"] as object[] : null;
            var genres = new List<string>();
            foreach (object id in ids ?? new object[0])
            {
                string mapped = GenreName(Convert.ToInt32(id));
                if (!String.IsNullOrWhiteSpace(mapped)) genres.Add(mapped);
            }
            string path = Text(data, "poster_path");
            string wikiUrl = "https://en.wikipedia.org/wiki/" + Uri.EscapeDataString(title.Replace(' ', '_'));
            return new Series
            {
                TmdbId = Number(data, "id"), Title = title, OriginalTitle = Text(data, "original_name"),
                Genre = genres.Count == 0 ? "Драма" : genres[0], Genres = String.Join(", ", genres),
                Country = Country(TextArrayFirst(data, "origin_country")),
                Language = Language(Text(data, "original_language")),
                Status = "", Type = "Scripted", Year = premiered,
                Rating = Decimal(data, "vote_average"), Popularity = Decimal(data, "popularity"),
                Description = Text(data, "overview"), Poster = String.IsNullOrWhiteSpace(path) ? "" : ImageRoot + path,
                TrailerUrl = "https://www.youtube.com/results?search_query=" + Uri.EscapeDataString(title + " official trailer"),
                WikiUrl = wikiUrl
            };
        }

        private static Dictionary<string, object> Get(string url, string token)
        {
            if (String.IsNullOrWhiteSpace(token)) throw new InvalidOperationException("Сначала сохраните TMDB API-токен.");
            bool bearer = token.StartsWith("eyJ", StringComparison.OrdinalIgnoreCase) || token.Split('.').Length >= 3;
            if (!bearer) url += (url.Contains("?") ? "&" : "?") + "api_key=" + Uri.EscapeDataString(token);
            using (var client = new WebClient())
            {
                client.Encoding = Encoding.UTF8;
                client.Headers[HttpRequestHeader.UserAgent] = "SerialTVCatalog/1.0";
                if (bearer) client.Headers[HttpRequestHeader.Authorization] = "Bearer " + token;
                var serializer = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
                return serializer.Deserialize<Dictionary<string, object>>(client.DownloadString(url));
            }
        }

        private static string ReadCast(Dictionary<string, object> data)
        {
            object credits;
            if (!data.TryGetValue("credits", out credits)) return "";
            var creditData = credits as Dictionary<string, object>;
            object castValue;
            if (creditData == null || !creditData.TryGetValue("cast", out castValue)) return "";
            var names = new List<string>();
            foreach (object person in castValue as object[] ?? new object[0])
            {
                var item = person as Dictionary<string, object>;
                if (item != null && !String.IsNullOrWhiteSpace(Text(item, "name"))) names.Add(Text(item, "name"));
                if (names.Count == 12) break;
            }
            return String.Join(", ", names);
        }

        private static string ReadTrailer(Dictionary<string, object> data, string title)
        {
            object videos;
            if (data.TryGetValue("videos", out videos))
            {
                var videoData = videos as Dictionary<string, object>;
                object results;
                if (videoData != null && videoData.TryGetValue("results", out results))
                {
                    foreach (object video in results as object[] ?? new object[0])
                    {
                        var item = video as Dictionary<string, object>;
                        if (item != null && Text(item, "site") == "YouTube" && Text(item, "type") == "Trailer")
                            return "https://www.youtube.com/watch?v=" + Text(item, "key");
                    }
                }
            }
            return "https://www.youtube.com/results?search_query=" + Uri.EscapeDataString(title + " official trailer");
        }

        private static string GenreName(int id)
        {
            switch (id)
            {
                case 10759: return "Шпионский";
                case 16: return "Аниме";
                case 35: return "Комедия";
                case 80: return "Криминал";
                case 99: return "Документальный";
                case 18: return "Драма";
                case 9648: return "Детектив";
                case 10765: return "Фантастика";
                case 10768: return "Исторический";
                case 10751: case 10762: return "Фэнтези";
                case 10766: return "Мелодрама";
                case 10764: return "Реалити";
                case 10763: return "Новости";
                case 10767: return "Ток-шоу";
                case 37: return "Вестерн";
                case 10770: return "Фильм";
                default: return "";
            }
        }

        private static string Country(string code)
        {
            switch (code)
            {
                case "US": return "United States";
                case "GB": return "United Kingdom";
                case "CA": return "Canada";
                case "AU": return "Australia";
                case "JP": return "Japan";
                case "KR": return "South Korea";
                case "FR": return "France";
                case "DE": return "Germany";
                default: return code;
            }
        }

        private static string Language(string code)
        {
            switch (code)
            {
                case "en": return "English";
                case "ja": return "Japanese";
                case "ko": return "Korean";
                case "fr": return "French";
                case "de": return "German";
                case "es": return "Spanish";
                case "ru": return "Russian";
                default: return code;
            }
        }

        private static string TextArrayFirst(Dictionary<string, object> data, string key)
        {
            object value;
            if (!data.TryGetValue(key, out value)) return "";
            object[] values = value as object[];
            return values != null && values.Length > 0 ? Convert.ToString(values[0]) : "";
        }

        private static string Text(Dictionary<string, object> data, string key)
        {
            object value;
            return data.TryGetValue(key, out value) && value != null ? Convert.ToString(value) : "";
        }

        private static int Number(Dictionary<string, object> data, string key)
        {
            int result;
            return int.TryParse(Text(data, key), out result) ? result : 0;
        }

        private static double Decimal(Dictionary<string, object> data, string key)
        {
            object value;
            double result;
            return data.TryGetValue(key, out value) && double.TryParse(Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture),
                System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out result) ? result : 0;
        }
    }
}
