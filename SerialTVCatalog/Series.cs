using System;
using System.Collections.Generic;
using System.IO;
using System.Web.Script.Serialization;

namespace SerialTVCatalog
{
    public class Series
    {
        public int TmdbId { get; set; }
        public string Title { get; set; }
        public string OriginalTitle { get; set; }
        public string Genre { get; set; }
        public string Genres { get; set; }
        public string Country { get; set; }
        public string Language { get; set; }
        public string Status { get; set; }
        public string Type { get; set; }
        public double Rating { get; set; }
        public double Popularity { get; set; }
        public int Year { get; set; }
        public int Seasons { get; set; }
        public string Description { get; set; }
        public string Poster { get; set; }
        public string TrailerUrl { get; set; }
        public string WikiUrl { get; set; }
        public string Cast { get; set; }
        public string OfficialUrl { get; set; }
    }

    internal static class CatalogStore
    {
        private static string FilePath => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SerialTVCatalog", "series.json");

        public static List<Series> Load()
        {
            try
            {
                if (File.Exists(FilePath))
                {
                    List<Series> saved = new JavaScriptSerializer().Deserialize<List<Series>>(File.ReadAllText(FilePath));
                    if (saved != null && saved.Count > 0) return saved;
                }
            }
            catch { /* При поврежденном кэше загружаем стартовый каталог. */ }
            return StarterCatalog();
        }

        private static List<Series> StarterCatalog()
        {
            return new List<Series>
            {
                Seed("The Boys", "Фантастика", "United States", "English", "Running", 2019, 4, 8.4, "Супергерои превратились в знаменитостей и злоупотребляют своей властью. Обычные люди пытаются их остановить."),
                Seed("Breaking Bad", "Криминал", "United States", "English", "Ended", 2008, 5, 9.5, "Учитель химии Уолтер Уайт начинает производить запрещенные вещества, чтобы обеспечить семью."),
                Seed("Game of Thrones", "Фэнтези", "United States", "English", "Ended", 2011, 8, 9.2, "Несколько домов борются за власть над Семью королевствами, пока на севере растет древняя угроза."),
                Seed("Stranger Things", "Фантастика", "United States", "English", "Ended", 2016, 4, 8.7, "В маленьком городе исчезновение мальчика открывает путь в опасное параллельное измерение."),
                Seed("The Office", "Комедия", "United States", "English", "Ended", 2005, 9, 8.5, "Повседневная жизнь сотрудников офиса показана в формате псевдодокументального сериала."),
                Seed("Sherlock", "Детектив", "United Kingdom", "English", "Ended", 2010, 4, 9.1, "Современный Шерлок Холмс расследует преступления вместе с доктором Ватсоном."),
                Seed("The Last of Us", "Постапокалипсис", "United States", "English", "Running", 2023, 2, 8.8, "Контрабандист сопровождает девочку через мир, разрушенный эпидемией."),
                Seed("Friends", "Комедия", "United States", "English", "Ended", 1994, 10, 8.9, "Шестеро друзей строят карьеру, отношения и жизнь в Нью-Йорке."),
                Seed("House", "Медицинский", "United States", "English", "Ended", 2004, 8, 8.7, "Гениальный, но непростой диагност доктор Хаус берется за самые загадочные случаи."),
                Seed("Black Mirror", "Триллер", "United Kingdom", "English", "Running", 2011, 7, 8.7, "Антология историй о технологиях, обществе и неожиданных последствиях прогресса."),
                Seed("The Crown", "Драма", "United Kingdom", "English", "Ended", 2016, 6, 8.6, "История правления Елизаветы II и событий, изменивших Великобританию."),
                Seed("Squid Game", "Триллер", "South Korea", "Korean", "Ended", 2021, 2, 8.0, "Участники с огромными долгами вступают в смертельно опасное соревнование."),
                Seed("One Piece", "Аниме", "Japan", "Japanese", "Running", 1999, 20, 8.8, "Монки Д. Луффи и команда пиратов отправляются на поиски легендарного сокровища."),
                Seed("Chernobyl", "Исторический", "United States", "English", "Ended", 2019, 1, 9.3, "Мини-сериал о катастрофе на Чернобыльской АЭС и людях, которые боролись с ее последствиями."),
                Seed("The Good Doctor", "Медицинский", "United States", "English", "Ended", 2017, 7, 8.0, "Молодой хирург с аутизмом и синдромом саванта начинает работать в крупной больнице."),
                Seed("Lupin", "Криминал", "France", "French", "Running", 2021, 3, 7.7, "Ассан Диоп вдохновляется приключениями Арсена Люпена и планирует изощренные ограбления.")
            };
        }

        private static Series Seed(string title, string genre, string country, string language,
            string status, int year, int seasons, double rating, string description)
        {
            return new Series
            {
                Title = title, Genre = genre, Genres = genre, Country = country, Language = language,
                Status = status, Type = "Scripted", Year = year, Seasons = seasons, Rating = rating,
                Popularity = rating * 10, Description = description,
                TrailerUrl = "https://www.youtube.com/results?search_query=" + Uri.EscapeDataString(title + " official trailer"),
                WikiUrl = "https://en.wikipedia.org/wiki/" + Uri.EscapeDataString(title.Replace(' ', '_'))
            };
        }

        public static void Save(List<Series> data)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
            var serializer = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
            File.WriteAllText(FilePath, serializer.Serialize(data));
        }
    }
}
