using System;
using System.Collections.Generic;
using System.IO;
using System.Web.Script.Serialization;

namespace SerialTVCatalog
{
    public class Series
    {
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
                    if (saved != null && saved.Count > 0)
                    {
                        foreach (Series seed in StarterCatalog())
                            if (!saved.Exists(x => x != null && String.Equals(x.Title, seed.Title, StringComparison.OrdinalIgnoreCase)))
                                saved.Add(seed);
                        return saved;
                    }
                }
            }
            catch { /* При поврежденном кэше загружаем стартовый каталог. */ }
            return StarterCatalog();
        }

        private static List<Series> StarterCatalog()
        {
            var catalog = new List<Series>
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
                Seed("Lupin", "Криминал", "France", "French", "Running", 2021, 3, 7.7, "Ассан Диоп вдохновляется приключениями Арсена Люпена и планирует изощренные ограбления."),
                Seed("Better Call Saul", "Криминал", "Не указана", "", "", 2015, 0, 0, ""),
                Seed("Mad Men", "Драма", "Не указана", "", "", 2007, 0, 0, ""),
                Seed("Succession", "Драма", "Не указана", "", "", 2018, 0, 0, ""),
                Seed("The Wire", "Криминал", "Не указана", "", "", 2002, 0, 0, ""),
                Seed("The Sopranos", "Криминал", "Не указана", "", "", 1999, 0, 0, ""),
                Seed("Ozark", "Криминал", "Не указана", "", "", 2017, 0, 0, ""),
                Seed("Fargo", "Криминал", "Не указана", "", "", 2014, 0, 0, ""),
                Seed("Mindhunter", "Криминал", "Не указана", "", "", 2017, 0, 0, ""),
                Seed("Narcos", "Криминал", "Не указана", "", "", 2015, 0, 0, ""),
                Seed("Peaky Blinders", "Криминал", "Не указана", "", "", 2013, 0, 0, ""),
                Seed("Vikings", "Исторический", "Не указана", "", "", 2013, 0, 0, ""),
                Seed("The Walking Dead", "Ужасы", "Не указана", "", "", 2010, 0, 0, ""),
                Seed("Dexter", "Криминал", "Не указана", "", "", 2006, 0, 0, ""),
                Seed("Lost", "Фантастика", "Не указана", "", "", 2004, 0, 0, ""),
                Seed("Prison Break", "Триллер", "Не указана", "", "", 2005, 0, 0, ""),
                Seed("Supernatural", "Фэнтези", "Не указана", "", "", 2005, 0, 0, ""),
                Seed("The 100", "Фантастика", "Не указана", "", "", 2014, 0, 0, ""),
                Seed("Westworld", "Фантастика", "Не указана", "", "", 2016, 0, 0, ""),
                Seed("Severance", "Фантастика", "Не указана", "", "", 2022, 0, 0, ""),
                Seed("Dark", "Фантастика", "Не указана", "", "", 2017, 0, 0, ""),
                Seed("Mr. Robot", "Триллер", "Не указана", "", "", 2015, 0, 0, ""),
                Seed("The Expanse", "Фантастика", "Не указана", "", "", 2015, 0, 0, ""),
                Seed("Foundation", "Фантастика", "Не указана", "", "", 2021, 0, 0, ""),
                Seed("For All Mankind", "Фантастика", "Не указана", "", "", 2019, 0, 0, ""),
                Seed("Silo", "Фантастика", "Не указана", "", "", 2023, 0, 0, ""),
                Seed("Fallout", "Фантастика", "Не указана", "", "", 2024, 0, 0, ""),
                Seed("Arcane", "Аниме", "Не указана", "", "", 2021, 0, 0, ""),
                Seed("Invincible", "Аниме", "Не указана", "", "", 2021, 0, 0, ""),
                Seed("Avatar: The Last Airbender", "Фэнтези", "Не указана", "", "", 2005, 0, 0, ""),
                Seed("Attack on Titan", "Аниме", "Не указана", "", "", 2013, 0, 0, ""),
                Seed("Death Note", "Аниме", "Не указана", "", "", 2006, 0, 0, ""),
                Seed("Fullmetal Alchemist: Brotherhood", "Аниме", "Не указана", "", "", 2009, 0, 0, ""),
                Seed("Demon Slayer", "Аниме", "Не указана", "", "", 2019, 0, 0, ""),
                Seed("Naruto", "Аниме", "Не указана", "", "", 2002, 0, 0, ""),
                Seed("Cowboy Bebop", "Аниме", "Не указана", "", "", 1998, 0, 0, ""),
                Seed("Rick and Morty", "Аниме", "Не указана", "", "", 2013, 0, 0, ""),
                Seed("BoJack Horseman", "Комедия", "Не указана", "", "", 2014, 0, 0, ""),
                Seed("The Big Bang Theory", "Комедия", "Не указана", "", "", 2007, 0, 0, ""),
                Seed("How I Met Your Mother", "Комедия", "Не указана", "", "", 2005, 0, 0, ""),
                Seed("Modern Family", "Комедия", "Не указана", "", "", 2009, 0, 0, ""),
                Seed("Brooklyn Nine-Nine", "Комедия", "Не указана", "", "", 2013, 0, 0, ""),
                Seed("Parks and Recreation", "Комедия", "Не указана", "", "", 2009, 0, 0, ""),
                Seed("Community", "Комедия", "Не указана", "", "", 2009, 0, 0, ""),
                Seed("Ted Lasso", "Комедия", "Не указана", "", "", 2020, 0, 0, ""),
                Seed("The Bear", "Драма", "Не указана", "", "", 2022, 0, 0, ""),
                Seed("Yellowstone", "Драма", "Не указана", "", "", 2018, 0, 0, ""),
                Seed("The Mandalorian", "Фантастика", "Не указана", "", "", 2019, 0, 0, ""),
                Seed("Andor", "Фантастика", "Не указана", "", "", 2022, 0, 0, ""),
                Seed("Loki", "Фантастика", "Не указана", "", "", 2021, 0, 0, ""),
                Seed("WandaVision", "Фантастика", "Не указана", "", "", 2021, 0, 0, ""),
                Seed("Daredevil", "Шпионский", "Не указана", "", "", 2015, 0, 0, ""),
                Seed("Jessica Jones", "Шпионский", "Не указана", "", "", 2015, 0, 0, ""),
                Seed("Agents of S.H.I.E.L.D.", "Фантастика", "Не указана", "", "", 2013, 0, 0, ""),
                Seed("Doctor Who", "Фантастика", "Не указана", "", "", 1963, 0, 0, ""),
                Seed("Luther", "Детектив", "Не указана", "", "", 2010, 0, 0, ""),
                Seed("Broadchurch", "Детектив", "Не указана", "", "", 2013, 0, 0, ""),
                Seed("Endeavour", "Детектив", "Не указана", "", "", 2012, 0, 0, ""),
                Seed("The Night Manager", "Шпионский", "Не указана", "", "", 2016, 0, 0, ""),
                Seed("Killing Eve", "Триллер", "Не указана", "", "", 2018, 0, 0, ""),
                Seed("True Detective", "Детектив", "Не указана", "", "", 2014, 0, 0, ""),
                Seed("Mare of Easttown", "Детектив", "Не указана", "", "", 2021, 0, 0, ""),
                Seed("The Queen's Gambit", "Драма", "Не указана", "", "", 2020, 0, 0, ""),
                Seed("Maid", "Драма", "Не указана", "", "", 2021, 0, 0, ""),
                Seed("Fleabag", "Комедия", "Не указана", "", "", 2016, 0, 0, ""),
                Seed("Normal People", "Мелодрама", "Не указана", "", "", 2020, 0, 0, ""),
                Seed("Euphoria", "Драма", "Не указана", "", "", 2019, 0, 0, ""),
                Seed("Sex Education", "Комедия", "Не указана", "", "", 2019, 0, 0, ""),
                Seed("Bridgerton", "Мелодрама", "Не указана", "", "", 2020, 0, 0, ""),
                Seed("Downton Abbey", "Исторический", "Не указана", "", "", 2010, 0, 0, ""),
                Seed("Outlander", "Фэнтези", "Не указана", "", "", 2014, 0, 0, ""),
                Seed("Anne with an E", "Драма", "Не указана", "", "", 2017, 0, 0, ""),
                Seed("Call the Midwife", "Драма", "Не указана", "", "", 2012, 0, 0, ""),
                Seed("Grey's Anatomy", "Медицинский", "Не указана", "", "", 2005, 0, 0, ""),
                Seed("ER", "Медицинский", "Не указана", "", "", 1994, 0, 0, ""),
                Seed("Scrubs", "Комедия", "Не указана", "", "", 2001, 0, 0, ""),
                Seed("Bones", "Детектив", "Не указана", "", "", 2005, 0, 0, ""),
                Seed("NCIS", "Детектив", "Не указана", "", "", 2003, 0, 0, ""),
                Seed("Criminal Minds", "Детектив", "Не указана", "", "", 2005, 0, 0, ""),
                Seed("Law & Order: SVU", "Детектив", "Не указана", "", "", 1999, 0, 0, ""),
                Seed("CSI: Crime Scene Investigation", "Детектив", "Не указана", "", "", 2000, 0, 0, ""),
                Seed("The X-Files", "Фантастика", "Не указана", "", "", 1993, 0, 0, ""),
                Seed("Buffy the Vampire Slayer", "Фэнтези", "Не указана", "", "", 1997, 0, 0, ""),
                Seed("The Vampire Diaries", "Фэнтези", "Не указана", "", "", 2009, 0, 0, ""),
                Seed("The Haunting of Hill House", "Ужасы", "Не указана", "", "", 2018, 0, 0, ""),
                Seed("American Horror Story", "Ужасы", "Не указана", "", "", 2011, 0, 0, ""),
                Seed("Schitt's Creek", "Комедия", "Не указана", "", "", 2015, 0, 0, ""),
                Seed("Derry Girls", "Комедия", "Не указана", "", "", 2018, 0, 0, ""),
                Seed("Abbott Elementary", "Комедия", "Не указана", "", "", 2021, 0, 0, ""),
                Seed("Only Murders in the Building", "Детектив", "Не указана", "", "", 2021, 0, 0, ""),
                Seed("The White Lotus", "Драма", "Не указана", "", "", 2021, 0, 0, ""),
                Seed("Slow Horses", "Шпионский", "Не указана", "", "", 2022, 0, 0, ""),
                Seed("Reacher", "Шпионский", "Не указана", "", "", 2022, 0, 0, ""),
                Seed("Jack Ryan", "Шпионский", "Не указана", "", "", 2018, 0, 0, ""),
                Seed("Bosch", "Детектив", "Не указана", "", "", 2014, 0, 0, ""),
                Seed("Boardwalk Empire", "Исторический", "Не указана", "", "", 2010, 0, 0, ""),
                Seed("Homeland", "Шпионский", "Не указана", "", "", 2011, 0, 0, ""),
                Seed("24", "Шпионский", "Не указана", "", "", 2001, 0, 0, "")
            };
            foreach (Series series in catalog)
            {
                // Starter values are a curated index; leave unverifiable details explicitly blank.
                series.Rating = 0;
                series.Seasons = 0;
                series.Cast = String.Empty;
                series.Popularity = 0;
                if (String.IsNullOrWhiteSpace(series.Country)) series.Country = "Не указана";
            }
            return catalog;
        }

        private static Series Seed(string title, string genre, string country, string language,
            string status, int year, int seasons, double rating, string description)
        {
            return new Series
            {
                Title = title, Genre = genre, Genres = genre, Country = country, Language = language,
                Status = status, Type = genre == "Аниме" ? "Animation" : "Scripted", Year = year, Seasons = seasons, Rating = rating,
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
