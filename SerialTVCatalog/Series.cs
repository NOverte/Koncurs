using System;
using System.Collections.Generic;
using System.IO;
using System.Web.Script.Serialization;

namespace SerialTVCatalog
{
    public class Series
    {
        public int TvMazeId { get; set; }
        public string Title { get; set; }
        public string Genre { get; set; }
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
                    return new JavaScriptSerializer().Deserialize<List<Series>>(File.ReadAllText(FilePath)) ?? new List<Series>();
            }
            catch { /* При поврежденном кэше загружаем стартовый каталог. */ }
            return StarterCatalog();
        }

        private static List<Series> StarterCatalog()
        {
            return new List<Series>
            {
                new Series { Title = "The Boys", Genre = "Фантастика", Year = 2019, Seasons = 4, Description = "Супергерои превратились в знаменитостей и злоупотребляют своей властью. Обычные люди пытаются их остановить." },
                new Series { Title = "Breaking Bad", Genre = "Криминал", Year = 2008, Seasons = 5, Description = "Учитель химии Уолтер Уайт начинает производить запрещенные вещества, чтобы обеспечить семью." },
                new Series { Title = "Game of Thrones", Genre = "Фэнтези", Year = 2011, Seasons = 8, Description = "Несколько домов борются за власть над Семью королевствами, пока на севере растет древняя угроза." },
                new Series { Title = "Stranger Things", Genre = "Фантастика", Year = 2016, Seasons = 4, Description = "В маленьком городе исчезновение мальчика открывает путь в опасное параллельное измерение." },
                new Series { Title = "The Office", Genre = "Комедия", Year = 2005, Seasons = 9, Description = "Повседневная жизнь сотрудников офиса показана в формате псевдодокументального сериала." },
                new Series { Title = "Sherlock", Genre = "Детектив", Year = 2010, Seasons = 4, Description = "Современный Шерлок Холмс расследует преступления вместе с доктором Ватсоном." },
                new Series { Title = "The Last of Us", Genre = "Постапокалипсис", Year = 2023, Seasons = 2, Description = "Контрабандист сопровождает девочку через мир, разрушенный эпидемией." },
                new Series { Title = "Friends", Genre = "Комедия", Year = 1994, Seasons = 10, Description = "Шестеро друзей строят карьеру, отношения и жизнь в Нью-Йорке." },
                new Series { Title = "House", Genre = "Медицинский", Year = 2004, Seasons = 8, Description = "Гениальный, но непростой диагност доктор Хаус берется за самые загадочные случаи." },
                new Series { Title = "Black Mirror", Genre = "Триллер", Year = 2011, Seasons = 7, Description = "Антология историй о технологиях, обществе и неожиданных последствиях прогресса." }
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
