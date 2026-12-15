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
                        var unique = new List<Series>();
                        foreach (Series item in saved)
                        {
                            if (item == null || String.IsNullOrWhiteSpace(item.Title)) continue;
                            if (!unique.Exists(x => String.Equals(x.Title.Trim(), item.Title.Trim(), StringComparison.OrdinalIgnoreCase)))
                                unique.Add(item);
                        }
                        foreach (Series seed in StarterCatalog())
                            if (!unique.Exists(x => String.Equals(x.Title.Trim(), seed.Title.Trim(), StringComparison.OrdinalIgnoreCase)))
                                unique.Add(seed);
                        return unique;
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
                if (String.IsNullOrWhiteSpace(series.Description)) series.Description = KnownDescription(series.Title);
            }
            return catalog;
        }

        private static string KnownDescription(string title)
        {
            switch (title)
            {
                case "Better Call Saul": return "Адвокат Джимми Макгилл пытается построить карьеру в Альбукерке и постепенно превращается в ловкого юриста Сола Гудмана.";
                case "Mad Men": return "Рекламное агентство Нью-Йорка 1960-х переживает конкуренцию, перемены общества и личные кризисы сотрудников.";
                case "Succession": return "Дети медиамагната борются за влияние и будущее семейной корпорации.";
                case "The Wire": return "Балтимор показан через работу полиции, наркоторговцев, портовых рабочих, политиков и журналистов.";
                case "The Sopranos": return "Мафиозный босс Тони Сопрано балансирует между криминальной семьёй и домашней жизнью, обращаясь к психотерапевту.";
                case "Ozark": return "Финансовый консультант перевозит семью в Озарк и вынужден отмывать деньги для наркокартеля.";
                case "Fargo": return "Антология криминальных историй о случайных людях, чьи решения приводят к насилию и хаосу.";
                case "Mindhunter": return "Агенты ФБР изучают психологию серийных убийц, чтобы лучше расследовать преступления.";
                case "Narcos": return "История наркокартелей Колумбии и правоохранителей, пытающихся остановить их влияние.";
                case "Peaky Blinders": return "В послевоенном Бирмингеме амбициозная семья Шелби строит криминальную империю.";
                case "Vikings": return "Воин Рагнар Лодброк и его потомки отправляются в набеги и борются за власть в средневековой Скандинавии.";
                case "The Walking Dead": return "Группа выживших ищет безопасное место в мире, охваченном нашествием ходячих мертвецов.";
                case "Dexter": return "Судмедэксперт полиции Майами скрывает двойную жизнь и выслеживает преступников, избежавших правосудия.";
                case "Lost": return "Пассажиры разбившегося самолёта пытаются выжить на таинственном острове и раскрыть его секреты.";
                case "Prison Break": return "Мужчина намеренно попадает в тюрьму, чтобы организовать побег брата, приговорённого к смерти.";
                case "Supernatural": return "Братья Винчестеры путешествуют по США и расследуют сверхъестественные явления.";
                case "The 100": return "Молодых обитателей космической станции отправляют на Землю, чтобы проверить, пригодна ли она для жизни.";
                case "Westworld": return "Посетители футуристического парка взаимодействуют с андроидами, которые начинают осознавать себя.";
                case "Severance": return "Сотрудники компании разделили память о работе и личной жизни, но загадки работодателя нарушают этот порядок.";
                case "Dark": return "Исчезновение ребёнка раскрывает семейные тайны и связи между несколькими поколениями жителей немецкого городка.";
                case "Mr. Robot": return "Замкнутый специалист по кибербезопасности присоединяется к группе хактивистов, планирующей атаковать корпорации.";
                case "The Expanse": return "В будущем напряжённые отношения Земли, Марса и Пояса астероидов перерастают в межпланетный конфликт.";
                case "Foundation": return "Изгнанные учёные пытаются сохранить знания и подготовить человечество к падению галактической империи.";
                case "For All Mankind": return "Альтернативная история космической гонки, в которой соперничество США и СССР продолжается на Луне и дальше.";
                case "Silo": return "Жители подземного убежища следуют строгим правилам, пока инженер Джульетта не начинает расследовать его прошлое.";
                case "Fallout": return "После ядерной катастрофы обитатели убежищ и жители пустоши встречаются в опасном постапокалиптическом мире.";
                case "Arcane": return "Сёстры Вай и Джинкс оказываются по разные стороны конфликта между богатым Пилтовером и подземным Зауном.";
                case "Invincible": return "Подросток Марк Грейсон обретает суперсилы и учится быть героем, сталкиваясь с угрозами планетарного масштаба.";
                case "Avatar: The Last Airbender": return "Юный Аанг должен освоить четыре стихии и остановить войну, развязанную Народом Огня.";
                case "Attack on Titan": return "Люди защищаются за стенами от титанов, а разведчики ищут правду о происхождении чудовищ.";
                case "Death Note": return "Старшеклассник получает тетрадь, позволяющую убивать людей, вписывая их имена, и вступает в противостояние с детективом.";
                case "Fullmetal Alchemist: Brotherhood": return "Братья-алхимики ищут философский камень, чтобы вернуть утраченные тела, и раскрывают государственный заговор.";
                case "Demon Slayer": return "Тандзиро вступает в отряд истребителей демонов, надеясь спасти сестру и отомстить за семью.";
                case "Naruto": return "Юный ниндзя стремится стать лидером своей деревни и заслужить признание окружающих.";
                case "Cowboy Bebop": return "Команда охотников за головами путешествует по Солнечной системе, берясь за опасные задания и сталкиваясь с прошлым.";
                case "Rick and Morty": return "Циничный учёный Рик втягивает в межпространственные приключения своего внука Морти.";
                case "BoJack Horseman": return "Забытая звезда ситкома пытается вернуться к славе и разобраться в собственных разрушительных привычках.";
                case "The Big Bang Theory": return "Друзья-физики и их соседка сталкиваются с бытовыми и романтическими ситуациями.";
                case "How I Met Your Mother": return "Тед рассказывает детям историю знакомства с их матерью, вспоминая жизнь компании друзей в Нью-Йорке.";
                case "Modern Family": return "Три ветви одной семьи переживают повседневные ситуации в формате псевдодокументальной комедии.";
                case "Brooklyn Nine-Nine": return "Детективы участка полиции Бруклина расследуют дела и соперничают с новым строгим капитаном.";
                case "Parks and Recreation": return "Оптимистичная чиновница Лесли Ноуп пытается улучшать жизнь своего города.";
                case "Community": return "Разнообразная группа студентов колледжа объединяется в учебное сообщество и попадает в комичные ситуации.";
                case "Ted Lasso": return "Американский тренер приезжает в Англию руководить футбольной командой, несмотря на недостаток опыта в этом спорте.";
                case "The Bear": return "Молодой шеф-повар возвращается в Чикаго и пытается преобразить семейную закусочную.";
                case "Yellowstone": return "Семья Даттонов защищает своё ранчо в Монтане от застройщиков, политиков и соседей.";
                case "The Mandalorian": return "Одинокий охотник за головами путешествует по галактике и защищает необычного ребёнка.";
                case "Andor": return "Кассиан Андор постепенно становится участником сопротивления Галактической империи.";
                case "Loki": return "Бог хитрости попадает в организацию, контролирующую временные линии, и сталкивается с угрозой для мультивселенной.";
                case "WandaVision": return "Ванда и Вижн живут в меняющихся декорациях телевизионных эпох, за которыми скрывается тревожная тайна.";
                case "Daredevil": return "Слепой адвокат Мэтт Мёрдок ночью борется с преступностью в районе Адской кухни.";
                case "Jessica Jones": return "Частный детектив Джессика Джонс расследует необычные дела и противостоит травмам прошлого.";
                case "Agents of S.H.I.E.L.D.": return "Команда агентов занимается угрозами, связанными с необычными технологиями и сверхлюдьми.";
                case "Doctor Who": return "Инопланетный путешественник Доктор исследует время и пространство вместе со спутниками.";
                case "Luther": return "Лондонский детектив Джон Лютер расследует тяжёлые преступления, борясь с собственными демонами.";
                case "Broadchurch": return "Детективы расследуют смерть мальчика в маленьком прибрежном городе, где каждый что-то скрывает.";
                case "Endeavour": return "Молодой детектив Морс раскрывает преступления в Оксфорде и строит карьеру в полиции.";
                case "The Night Manager": return "Бывший военный и сотрудник отеля внедряется в окружение международного торговца оружием.";
                case "Killing Eve": return "Сотрудница разведки и талантливая наёмная убийца оказываются вовлечены в опасную взаимную одержимость.";
                case "True Detective": return "Антология расследований, в которых детективы сталкиваются с запутанными преступлениями и личными последствиями.";
                case "Mare of Easttown": return "Детектив небольшого города расследует убийство и одновременно переживает семейный кризис.";
                case "The Queen's Gambit": return "Одарённая шахматистка прокладывает путь к вершинам шахматного мира, борясь с зависимостью и одиночеством.";
                case "Maid": return "Молодая мать уходит от жестоких отношений и пытается обеспечить себе и дочери стабильную жизнь.";
                case "Fleabag": return "Остроумная жительница Лондона переживает утрату, семейные конфликты и отношения.";
                case "Normal People": return "Двое молодых людей из Ирландии проходят через сложные отношения от школы до университетских лет.";
                case "Euphoria": return "Подростки сталкиваются с зависимостью, идентичностью, дружбой и взрослением.";
                case "Sex Education": return "Подросток и его одноклассница запускают неофициальные консультации по вопросам отношений и сексуального здоровья.";
                case "Bridgerton": return "Братья и сёстры семьи Бриджертонов ищут любовь и положение в высшем обществе Лондона эпохи Регентства.";
                case "Downton Abbey": return "Семья Кроули и прислуга поместья переживают перемены британского общества начала XX века.";
                case "Outlander": return "Медсестра из XX века неожиданно переносится в Шотландию XVIII века и оказывается втянута в исторические события.";
                case "Anne with an E": return "Находчивая сирота Энн находит дом и семью на острове Принца Эдуарда.";
                case "Call the Midwife": return "Акушерки и монахини помогают семьям в лондонском Ист-Энде середины XX века.";
                case "Grey's Anatomy": return "Врачи больницы Грей-Слоун справляются со сложными медицинскими случаями и личными отношениями.";
                case "ER": return "Врачи и медсёстры отделения неотложной помощи больницы Чикаго работают в напряжённых условиях.";
                case "Scrubs": return "Молодые врачи учатся профессии и дружбе в больнице Sacred Heart.";
                case "Bones": return "Судебный антрополог и агент ФБР раскрывают преступления по останкам жертв.";
                case "NCIS": return "Команда специальной службы расследует преступления, связанные с военно-морским флотом США.";
                case "Criminal Minds": return "Профайлеры ФБР анализируют поведение преступников и разыскивают серийных убийц.";
                case "Law & Order: SVU": return "Детективы специального отдела полиции Нью-Йорка расследуют преступления на сексуальной почве.";
                case "CSI: Crime Scene Investigation": return "Криминалисты Лас-Вегаса используют улики и научные методы для раскрытия преступлений.";
                case "The X-Files": return "Агенты Фокс Малдер и Дана Скалли расследуют необъяснимые явления и заговоры.";
                case "Buffy the Vampire Slayer": return "Старшеклассница Баффи совмещает обычную жизнь с предназначением охотницы на вампиров.";
                case "The Vampire Diaries": return "Братья-вампиры возвращаются в родной город и оказываются связаны с Еленой Гилберт.";
                case "The Haunting of Hill House": return "Семья Крейн сталкивается с последствиями детства в доме, полном сверхъестественных тайн.";
                case "American Horror Story": return "Антология самостоятельных историй ужасов, каждая из которых исследует новый мир и персонажей.";
                case "Schitt's Creek": return "Разорившаяся семья переезжает в маленький городок, который когда-то купила как шутку.";
                case "Derry Girls": return "Подростки учатся в католической школе в Северной Ирландии во времена политической нестабильности 1990-х.";
                case "Abbott Elementary": return "Учителя государственной школы Филадельфии пытаются поддерживать учеников при нехватке ресурсов.";
                case "Only Murders in the Building": return "Трое соседей, увлечённых криминальными подкастами, расследуют убийство в своём доме.";
                case "The White Lotus": return "Гости и сотрудники роскошного курорта оказываются втянуты в сатирическую драму с загадочным преступлением.";
                case "Slow Horses": return "Опальные сотрудники британской разведки получают опасные задания под руководством Джексона Лэмба.";
                case "Reacher": return "Бывший военный полицейский Джек Ричер путешествует по стране и распутывает преступные заговоры.";
                case "Jack Ryan": return "Аналитик ЦРУ Джек Райан оказывается в центре международных операций и угроз.";
                case "Bosch": return "Детектив полиции Лос-Анджелеса Гарри Босх расследует убийства и сталкивается с внутренними конфликтами.";
                case "Boardwalk Empire": return "Политик и бутлегер Энох Томпсон укрепляет власть в Атлантик-Сити во времена сухого закона.";
                case "Homeland": return "Офицер разведки Кэрри Мэтисон расследует угрозы национальной безопасности и последствия службы.";
                case "24": return "Агент Джек Бауэр пытается предотвратить крупные угрозы, пока события разворачиваются почти в реальном времени.";
                default: return String.Empty;
            }
        }

        private static string KnownPoster(string title)
        {
            switch (title)
            {
                case "Friends": return "https://irs.www.warnerbros.com/keyart-jpeg/tv/media/browser/friendscsr_keyart.jpg";
                case "The Crown": return "https://media-cldnry.s-nbcnews.com/image/upload/t_fit-760w,f_avif,q_auto:best/rockcms/2022-10/crown-season-5-posters-mc-221018-04-157c09.jpg";
                case "Breaking Bad": return "https://cdn-printerval.prtvstatic.com/unsafe/960x960/asset.prtvstatic.com/2023/11/05/20231105115943-P23872961-91-W8914-breaking-bad-tv-series-digital-download-modern-tv-series-premium-matte-vertical-poster.jpg";
                case "Squid Game": return "https://mir-s3-cdn-cf.behance.net/project_modules/1400_webp/7cd193216338523.677e6619777ce.jpg";
                case "The Boys": return "https://assets.aboutamazon.com/dims4/default/751afb6/2147483647/strip/true/crop/2548x1434+1+0/resize/2640x1486!/quality/90/?url=https://assets.aboutamazon.com/34/65/fb00aebc49a7985bc9571d042264/full-width-mobile-first-hero-2550x1434.jpg";
                case "Game of Thrones": return "https://ew.com/thmb/2tMmq2tew6sZhbU0JCLqyK-O28=/2000x0/filters:no_upscale():max_bytes(150000):strip_icc()/season-1.jpeg-2000-36b01850bc964b0f80abf60d1706663b.jpg";
                case "Stranger Things": return "https://mir-s3-cdn-cf.behance.net/project_modules/1400_webp/09548540664543.5bf4f783a7fbb.jpg";
                case "The Last of Us": return "https://bleedingcool.com/wp-content/uploads/2025/03/key-art_3.jpg";
                case "House": return "https://www.impawards.com/tv/posters/med_house_md_ver14.jpg";
                default: return String.Empty;
            }
        }

        private static Series Seed(string title, string genre, string country, string language,
            string status, int year, int seasons, double rating, string description)
        {
            return new Series
            {
                Title = title, Genre = genre, Genres = genre, Country = country, Language = language,
                Status = status, Type = genre == "Аниме" ? "Animation" : "Scripted", Year = year, Seasons = seasons, Rating = rating,
                Popularity = rating * 10, Description = description, Poster = KnownPoster(title),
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
