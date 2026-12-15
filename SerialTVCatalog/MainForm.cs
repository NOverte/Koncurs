using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Net;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace SerialTVCatalog
{
    public partial class MainForm : Form
    {
        private readonly string[] genres = {
            "Драма", "Комедия", "Триллер", "Ужасы", "Фантастика", "Фэнтези", "Детектив", "Криминал",
            "Мелодрама", "Исторический", "Постапокалипсис", "Аниме", "Документальный", "Медицинский", "Шпионский"
        };

        private readonly Dictionary<string, string[]> palettes = new Dictionary<string, string[]>
        {
            { "Драма", new[] { "#1a1a2e", "#16213e", "#0f3460" } },
            { "Комедия", new[] { "#ff9a3c", "#ffd93d", "#6bcb77" } },
            { "Триллер", new[] { "#0d0d0d", "#2b2b2b", "#5c1a1a" } },
            { "Ужасы", new[] { "#000000", "#1a0000", "#4a0000" } },
            { "Фантастика", new[] { "#0f0c29", "#302b63", "#00d4ff" } },
            { "Фэнтези", new[] { "#2e1a47", "#6a2c70", "#f9a826" } },
            { "Детектив", new[] { "#2c3e50", "#4b6584", "#a5b1c2" } },
            { "Криминал", new[] { "#1e1e1e", "#3d3d3d", "#8b0000" } },
            { "Мелодрама", new[] { "#ff6b9d", "#ffa5c3", "#ffe0e9" } },
            { "Исторический", new[] { "#3e2723", "#795548", "#d7ccc8" } },
            { "Постапокалипсис", new[] { "#1a1a1a", "#4a3f35", "#c2a878" } },
            { "Аниме", new[] { "#ff3c00", "#ffcc00", "#00c2ff" } },
            { "Документальный", new[] { "#f5f5f5", "#b0bec5", "#37474f" } },
            { "Медицинский", new[] { "#e3f2fd", "#90caf9", "#1565c0" } },
            { "Шпионский", new[] { "#0b0b0b", "#2f3e46", "#84a98c" } }
        };

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr handle, int message, IntPtr wParam, string text);
        private const int EmSetCueBanner = 0x1501;

        private readonly List<Series> items = CatalogStore.Load();
        private readonly Dictionary<Series, PictureBox> posterControls = new Dictionary<Series, PictureBox>();
        private readonly ConcurrentDictionary<string, byte[]> posterCache = new ConcurrentDictionary<string, byte[]>();
        private readonly SemaphoreSlim posterDownloads = new SemaphoreSlim(4);
        private FlowLayoutPanel cards;
        private TextBox searchBox;
        private ComboBox genreFilter;
        private ComboBox countryFilter;
        private ComboBox languageFilter;
        private ComboBox statusFilter;
        private ComboBox typeFilter;
        private ComboBox ratingFilter;
        private ComboBox sortFilter;
        private ComboBox apiLanguageFilter;
        private NumericUpDown fromYear;
        private NumericUpDown toYear;
        private Label status;
        private GradientPanel backdrop;
        private Button apiSearch;
        private Button filterButton;
        private Form filterPopup;
        private string tmdbToken;
        private Point? lastFilterLocation;
        private bool searching;
        private int searchPage = 1;
        private const int MaxAutomaticPages = 5;
        private string activeSearchQuery;
        private string activeSearchLanguage;
        private int popularPage;
        private bool lastRequestWasPopular;
        private bool hasMorePages;
        private bool scrollLoadPending;

        public MainForm()
        {
            InitializeComponent();
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            MinimumSize = new Size(900, 620);
            tmdbToken = TMDbService.LoadToken();
            BuildInterface();
            RenderCards();
            if (!String.IsNullOrWhiteSpace(tmdbToken)) LoadPopular(1, false);
            else status.Text = "Стартовый каталог: " + items.Count + " карточек. Для автоматической загрузки каталога TMDB подключите API-токен.";
        }

        private void BuildInterface()
        {
            Text = "SerialTVCatalog — каталог сериалов";
            BackColor = Color.FromArgb(18, 21, 35);
            ForeColor = Color.White;

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4,
                BackColor = Color.FromArgb(18, 21, 35), Margin = Padding.Empty
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 88));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
            Controls.Add(layout);

            var toolbar = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(24, 28, 45), Padding = new Padding(18, 8, 12, 6) };
            layout.Controls.Add(toolbar, 0, 0);
            searchBox = new TextBox { Location = new Point(4, 9), Width = 280, Height = 30, Font = new Font("Segoe UI", 10) };
            searchBox.HandleCreated += (s, e) => SendMessage(searchBox.Handle, EmSetCueBanner, IntPtr.Zero, "Название сериала…");
            searchBox.TextChanged += (s, e) => RenderCards();
            searchBox.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) SearchCatalog(); };
            toolbar.Controls.Add(searchBox);

            apiSearch = MakeButton("Найти", 294, 7, 82);
            apiSearch.Click += (s, e) => SearchCatalog();
            toolbar.Controls.Add(apiSearch);
            filterButton = MakeButton("Фильтры ▾", 388, 7, 112);
            filterButton.Click += (s, e) => ToggleFilters();
            toolbar.Controls.Add(filterButton);
            var tokenButton = MakeButton("TMDB API", 512, 7, 110);
            tokenButton.Click += (s, e) => ConfigureTmdb();
            toolbar.Controls.Add(tokenButton);

            var header = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(18, 21, 35), Padding = new Padding(22, 10, 20, 6) };
            layout.Controls.Add(header, 0, 1);
            header.Controls.Add(new Label
            {
                Text = "SERIAL  /  TV CATALOG", AutoSize = true, Location = new Point(4, 8),
                Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = Color.White
            });
            header.Controls.Add(new Label
            {
                Text = "Каталог сериалов  ·  готовые карточки  ·  TMDB", AutoSize = true, Location = new Point(6, 47),
                Font = new Font("Segoe UI", 9), ForeColor = Color.LightGray
            });

            status = new Label
            {
                Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(14, 0, 0, 0),
                ForeColor = Color.Silver, BackColor = Color.FromArgb(18, 21, 35)
            };
            layout.Controls.Add(status, 0, 3);

            backdrop = new GradientPanel { Dock = DockStyle.Fill, Palette = palettes["Драма"] };
            layout.Controls.Add(backdrop, 0, 2);
            cards = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, AutoScroll = true, WrapContents = true, Padding = new Padding(20),
                BackColor = Color.Transparent, FlowDirection = FlowDirection.LeftToRight
            };
            backdrop.Controls.Add(cards);
            cards.Scroll += (s, e) => ScheduleScrollCheck();
            cards.MouseWheel += (s, e) => ScheduleScrollCheck();
            BuildFilterPopup();
        }

        private void BuildFilterPopup()
        {
            filterPopup = new Form
            {
                Text = "Фильтры — перетащите окно за заголовок", FormBorderStyle = FormBorderStyle.SizableToolWindow,
                StartPosition = FormStartPosition.Manual, Size = new Size(560, 400), MinimumSize = new Size(500, 360),
                BackColor = Color.FromArgb(29, 33, 51), ForeColor = Color.White, ShowInTaskbar = false
            };
            filterPopup.FormClosing += (s, e) => { lastFilterLocation = filterPopup.Location; e.Cancel = true; filterPopup.Hide(); };
            filterPopup.Move += (s, e) => lastFilterLocation = filterPopup.Location;

            var grid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, Padding = new Padding(16), ColumnCount = 2, RowCount = 9,
                BackColor = Color.FromArgb(29, 33, 51)
            };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (int i = 0; i < 9; i++) grid.RowStyles.Add(new RowStyle(SizeType.Percent, 11.11f));
            filterPopup.Controls.Add(grid);

            genreFilter = AddFilter(grid, 0, "Жанр", "Все жанры", genres);
            countryFilter = AddFilter(grid, 1, "Страна", "Все страны", new[] { "United States", "United Kingdom", "Canada", "Australia", "Japan", "South Korea", "France", "Germany", "Не указана" });
            languageFilter = AddFilter(grid, 2, "Язык", "Все языки", new[] { "English", "Japanese", "Korean", "French", "German", "Spanish", "Russian" });
            typeFilter = AddFilter(grid, 3, "Тип", "Все типы", new[] { "Scripted", "Animation", "Documentary", "Reality", "Talk Show", "News", "Sports" });
            statusFilter = AddFilter(grid, 4, "Статус", "Любой статус", new[] { "Running", "Ended", "To Be Determined", "In Development" });
            ratingFilter = AddFilter(grid, 5, "Рейтинг",  "Любой рейтинг", new[] { "7+", "8+", "9+" });

            var years = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, FlowDirection = FlowDirection.LeftToRight, BackColor = Color.Transparent, Padding = new Padding(0, 4, 0, 0) };
            years.Controls.Add(new Label { Text = "Год с", AutoSize = true, ForeColor = Color.Gainsboro, Padding = new Padding(0, 6, 4, 0) });
            fromYear = YearControl(0, 0);
            fromYear.Value = 1900;
            years.Controls.Add(fromYear);
            years.Controls.Add(new Label { Text = "по", AutoSize = true, ForeColor = Color.Gainsboro, Padding = new Padding(5, 6, 4, 0) });
            toYear = YearControl(0, 0);
            toYear.Value = DateTime.Now.Year;
            years.Controls.Add(toYear);
            grid.Controls.Add(new Label { Text = "Год выпуска", AutoSize = true, ForeColor = Color.Gainsboro, TextAlign = ContentAlignment.MiddleLeft }, 0, 6);
            grid.Controls.Add(years, 1, 6);

            sortFilter = AddFilter(grid, 7, "Сортировка", "Сначала популярные", new[] { "По названию", "Сначала новые", "По рейтингу" });
            apiLanguageFilter = AddFilter(grid, 8, "Язык поиска / описаний", "Русский", new[] { "English", "Español", "Français", "Deutsch", "日本語", "한국어", "Português", "Italiano", "中文", "Suomi", "Svenska", "Polski" });
            apiLanguageFilter.SelectedIndex = DefaultApiLanguageIndex();
            genreFilter.SelectedIndexChanged += (s, e) =>
            {
                UpdateBackdrop(genreFilter.SelectedIndex == 0 ? null : genreFilter.Text);
                RenderCards();
            };
            foreach (ComboBox combo in new[] { countryFilter, languageFilter, typeFilter, statusFilter, ratingFilter, sortFilter })
                combo.SelectedIndexChanged += (s, e) => RenderCards();
            fromYear.ValueChanged += (s, e) => RenderCards();
            toYear.ValueChanged += (s, e) => RenderCards();
        }

        private void ScheduleScrollCheck()
        {
            if (cards == null || cards.IsDisposed || !cards.IsHandleCreated) return;
            cards.BeginInvoke((Action)LoadNextPageWhenNeeded);
        }

        private void LoadNextPageWhenNeeded()
        {
            if (cards == null || searching || !hasMorePages || scrollLoadPending || !cards.VerticalScroll.Visible) return;
            int lastScrollValue = Math.Max(0, cards.VerticalScroll.Maximum - cards.VerticalScroll.LargeChange + 1);
            int remaining = lastScrollValue - cards.VerticalScroll.Value;
            if (remaining > 240) return;

            scrollLoadPending = true;
            hasMorePages = false;
            if (lastRequestWasPopular) LoadPopular(popularPage + 1, false);
            else SearchCatalog(searchPage + 1);
        }

        private ComboBox AddFilter(TableLayoutPanel grid, int row, string label, string allText, string[] values)
        {
            grid.RowCount = Math.Max(grid.RowCount, row + 1);
            var caption = new Label { Text = label, AutoSize = true, ForeColor = Color.Gainsboro, TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill };
            var combo = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9) };
            combo.Items.Add(allText);
            combo.Items.AddRange(values);
            combo.SelectedIndex = 0;
            grid.Controls.Add(caption, 0, row);
            grid.Controls.Add(combo, 1, row);
            return combo;
        }

        private void ToggleFilters()
        {
            if (filterPopup.Visible) { filterPopup.Hide(); return; }
            if (lastFilterLocation.HasValue) filterPopup.Location = lastFilterLocation.Value;
            else
            {
                Point screen = filterButton.PointToScreen(new Point(0, filterButton.Height));
                filterPopup.Location = new Point(Math.Max(0, Math.Min(screen.X, Screen.FromControl(this).WorkingArea.Right - filterPopup.Width)), screen.Y + 8);
            }
            filterPopup.Show(this);
            filterPopup.BringToFront();
        }

        private void ConfigureTmdb()
        {
            using (var dialog = new TokenDialog(tmdbToken))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                tmdbToken = dialog.Token.Trim();
                TMDbService.SaveToken(tmdbToken);
                if (tmdbToken.Length > 0) LoadPopular(1, true);
                status.Text = tmdbToken.Length > 0 ? "TMDB подключен: токен сохранён зашифрованным для этого пользователя." : "Токен TMDB удалён. Доступен только стартовый каталог.";
            }
        }

        private int DefaultApiLanguageIndex()
        {
            switch (CultureInfo.CurrentUICulture.TwoLetterISOLanguageName)
            {
                case "en": return 1;
                case "es": return 2;
                case "fr": return 3;
                case "de": return 4;
                case "ja": return 5;
                case "ko": return 6;
                case "pt": return 7;
                case "it": return 8;
                case "zh": return 9;
                case "fi": return 10;
                case "sv": return 11;
                case "pl": return 12;
                default: return 0;
            }
        }

        private string ApiLanguage()
        {
            switch (apiLanguageFilter == null ? DefaultApiLanguageIndex() : apiLanguageFilter.SelectedIndex)
            {
                case 1: return "en-US";
                case 2: return "es-ES";
                case 3: return "fr-FR";
                case 4: return "de-DE";
                case 5: return "ja-JP";
                case 6: return "ko-KR";
                case 7: return "pt-BR";
                case 8: return "it-IT";
                case 9: return "zh-CN";
                case 10: return "fi-FI";
                case 11: return "sv-SE";
                case 12: return "pl-PL";
                default: return "ru-RU";
            }
        }

        private void SearchCatalog(int page = 1)
        {
            if (searching) return;
            if (String.IsNullOrWhiteSpace(tmdbToken))
            {
                MessageBox.Show("Для поиска TMDB добавьте API-токен через кнопку «TMDB API».", "Требуется TMDB", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (page == 1)
            {
                if (String.IsNullOrWhiteSpace(searchBox.Text))
                {
                    MessageBox.Show("Введите название сериала для поиска.", "Поиск", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                activeSearchQuery = searchBox.Text.Trim();
                activeSearchLanguage = ApiLanguage();
                hasMorePages = false;
                scrollLoadPending = false;
                lastRequestWasPopular = false;
            }

            searching = true;
            apiSearch.Enabled = false;
            searchBox.Enabled = false;
            searchPage = page;
            string query = activeSearchQuery;
            string token = tmdbToken;
            string language = activeSearchLanguage;
            status.Text = "Поиск TMDB · загружаю страницу " + page + " из " + MaxAutomaticPages + "…";

            ThreadPool.QueueUserWorkItem(_ =>
            {
                List<Series> found = null;
                Exception error = null;
                try { found = TMDbService.Search(query, token, language, page); }
                catch (Exception ex) { error = ex; }
                if (IsDisposed) return;
                BeginInvoke((Action)(() =>
                {
                    searching = false;
                    if (error != null)
                    {
                        apiSearch.Enabled = true;
                        searchBox.Enabled = true;
                        searchPage = Math.Max(0, page - 1);
                        scrollLoadPending = false;
                        hasMorePages = false;
                        status.Text = "Не удалось выполнить поиск. Проверьте ключ TMDB или интернет.";
                        MessageBox.Show("Ошибка поиска:\r\n" + error.Message, "Поиск TMDB", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        CatalogStore.Save(items);
                        RenderCards();
                        return;
                    }

                    if (page == 1 && found.Count > 0) UpdateBackdrop(found[0].Genre);
                    AddResults(found);
                    if (found.Count >= 20 && page < MaxAutomaticPages)
                    {
                        status.Text = "Найдено " + items.Count + " сериалов, автоматически загружаю следующую страницу…";
                        SearchCatalog(page + 1);
                        return;
                    }

                    apiSearch.Enabled = true;
                    searchBox.Enabled = true;
                    hasMorePages = found.Count >= 20;
                    scrollLoadPending = false;
                    lastRequestWasPopular = false;
                    CatalogStore.Save(items);
                    RenderCards();
                    status.Text = "Поиск завершён: до " + (page * 20) + " результатов · всего в каталоге: " + items.Count +
                        (hasMorePages ? " · прокрутите вниз для автозагрузки ещё" : "") + " · язык: " + language;
                }));
            });
        }

        private void LoadPopular(int page, bool showMissingKeyMessage)
        {
            if (String.IsNullOrWhiteSpace(tmdbToken))
            {
                if (showMissingKeyMessage)
                    MessageBox.Show("Для автоматической загрузки каталога TMDB добавьте API-токен кнопкой «TMDB API». Без токена доступны только сохранённые карточки.", "Нужен токен TMDB", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (searching) return;
            if (page == 1)
            {
                hasMorePages = false;
                scrollLoadPending = false;
                if (searchBox != null) searchBox.Clear();
            }
            searching = true;
            apiSearch.Enabled = false;
            searchBox.Enabled = false;
            string token = tmdbToken;
            string language = ApiLanguage();
            popularPage = page;
            lastRequestWasPopular = true;
            if (page == 1)
            {
                hasMorePages = false;
                scrollLoadPending = false;
            }
            status.Text = "Автозагрузка популярных сериалов TMDB · страница " + page + " из " + MaxAutomaticPages + "…";

            ThreadPool.QueueUserWorkItem(_ =>
            {
                List<Series> found = null;
                Exception error = null;
                try { found = TMDbService.Popular(token, language, page); }
                catch (Exception ex) { error = ex; }
                if (IsDisposed) return;
                BeginInvoke((Action)(() =>
                {
                    searching = false;
                    if (error != null)
                    {
                        apiSearch.Enabled = true;
                        searchBox.Enabled = true;
                        popularPage = Math.Max(0, page - 1);
                        scrollLoadPending = false;
                        hasMorePages = false;
                        lastRequestWasPopular = true;
                        status.Text = "TMDB не ответил. Проверьте токен и соединение.";
                        MessageBox.Show("Ошибка TMDB:\r\n" + error.Message, "TMDB", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        CatalogStore.Save(items);
                        RenderCards();
                        return;
                    }

                    AddResults(found);
                    if (found.Count >= 20 && page < MaxAutomaticPages)
                    {
                        status.Text = "В каталоге " + items.Count + " сериалов — автоматически загружаю ещё…";
                        LoadPopular(page + 1, false);
                        return;
                    }

                    apiSearch.Enabled = true;
                    searchBox.Enabled = true;
                    hasMorePages = found.Count >= 20;
                    scrollLoadPending = false;
                    lastRequestWasPopular = true;
                    CatalogStore.Save(items);
                    RenderCards();
                    status.Text = "Загружено: " + items.Count + " сериалов · прокрутите вниз для автозагрузки следующей страницы · язык: " + language;
                }));
            });
        }

        private void AddResults(List<Series> found)
        {
            foreach (Series result in found)
            {
                int index = items.FindIndex(x => (result.TmdbId > 0 && x.TmdbId == result.TmdbId) ||
                    String.Equals(x.Title, result.Title, StringComparison.OrdinalIgnoreCase) ||
                    (x.TmdbId == 0 && !String.IsNullOrWhiteSpace(result.OriginalTitle) &&
                     String.Equals(x.Title, result.OriginalTitle, StringComparison.OrdinalIgnoreCase)));
                if (index >= 0) items[index] = result;
                else items.Insert(0, result);
            }
        }

        private NumericUpDown YearControl(int left, int top)
        {
            return new NumericUpDown { Location = new Point(left, top), Width = 82, Minimum = 1900, Maximum = 2100, Value = DateTime.Now.Year };
        }

        private Button MakeButton(string text, int left, int top, int width)
        {
            return new Button
            {
                Text = text, Location = new Point(left, top), Width = width, Height = 36,
                FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(93, 73, 211), ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold), Cursor = Cursors.Hand
            };
        }

        private void RenderCards()
        {
            if (cards == null) return;
            int previousScroll = cards.VerticalScroll.Value;
            cards.SuspendLayout();
            posterControls.Clear();
            cards.Controls.Clear();
            string query = searchBox == null ? "" : searchBox.Text.Trim();
            string genre = genreFilter == null || genreFilter.SelectedIndex <= 0 ? "Все жанры" : genreFilter.Text;
            int count = 0;

            var visible = new List<Series>();
            foreach (Series series in items)
            {
                if (query.Length > 0 && (series.Title ?? "").IndexOf(query, StringComparison.OrdinalIgnoreCase) < 0) continue;
                if (genre != "Все жанры" && series.Genre != genre && !(series.Genres ?? "").Contains(genre)) continue;
                if (series.Year > 0 && (series.Year < fromYear.Value || series.Year > toYear.Value)) continue;
                if (countryFilter.SelectedIndex > 0 && !String.Equals(series.Country, countryFilter.Text, StringComparison.OrdinalIgnoreCase)) continue;
                if (languageFilter.SelectedIndex > 0 && !String.Equals(series.Language, languageFilter.Text, StringComparison.OrdinalIgnoreCase)) continue;
                if (typeFilter.SelectedIndex > 0 && !String.Equals(series.Type, typeFilter.Text, StringComparison.OrdinalIgnoreCase)) continue;
                if (statusFilter.SelectedIndex > 0 && !String.IsNullOrWhiteSpace(series.Status) && !String.Equals(series.Status, statusFilter.Text, StringComparison.OrdinalIgnoreCase)) continue;
                if (ratingFilter.SelectedIndex > 0 && series.Rating < (ratingFilter.SelectedIndex + 6)) continue;
                visible.Add(series);
            }

            if (sortFilter.SelectedIndex == 1) visible.Sort((a, b) => String.Compare(a.Title, b.Title, StringComparison.OrdinalIgnoreCase));
            else if (sortFilter.SelectedIndex == 2) visible.Sort((a, b) => b.Year.CompareTo(a.Year));
            else if (sortFilter.SelectedIndex == 3) visible.Sort((a, b) => b.Rating.CompareTo(a.Rating));
            else visible.Sort((a, b) => b.Popularity.CompareTo(a.Popularity));

            foreach (Series series in visible)
            {
                cards.Controls.Add(CreateCard(series));
                count++;
            }
            cards.ResumeLayout();
            if (previousScroll > 0 && cards.VerticalScroll.Visible)
            {
                int maxScroll = Math.Max(0, cards.VerticalScroll.Maximum - cards.VerticalScroll.LargeChange + 1);
                cards.VerticalScroll.Value = Math.Min(previousScroll, maxScroll);
            }
            status.Text = "Показано: " + count + " из " + items.Count + "  ·  фильтры можно комбинировать";
        }

        private Control CreateCard(Series series)
        {
            string[] palette = palettes.ContainsKey(series.Genre) ? palettes[series.Genre] : palettes["Драма"];
            var card = new SeriesCardPanel { Width = 224, Height = 310, Margin = new Padding(10), BackColor = Color.FromArgb(31, 34, 50), Cursor = Cursors.Hand };
            var art = new GradientPanel { Dock = DockStyle.Top, Height = 175, Palette = palette, Cursor = Cursors.Hand };
            var poster = new PictureBox { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.Transparent, Cursor = Cursors.Hand };
            art.Controls.Add(poster);
            posterControls[series] = poster;
            if (!String.IsNullOrWhiteSpace(series.Poster)) LoadPosterAsync(series.Poster, poster);
            else art.Controls.Add(new Label { Text = "▶", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 42, FontStyle.Bold), ForeColor = Color.FromArgb(165, Color.White), BackColor = Color.Transparent, Cursor = Cursors.Hand });

            card.Controls.Add(art);
            card.Controls.Add(new Label { Text = series.Title, Location = new Point(13, 185), Width = 198, Height = 27, Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = Color.White, AutoEllipsis = true, Cursor = Cursors.Hand });
            card.Controls.Add(new Label { Text = series.Genre + "  ·  " + (series.Year == 0 ? "год неизвестен" : series.Year.ToString()), Location = new Point(13, 215), Width = 198, Height = 22, Font = new Font("Segoe UI", 8), ForeColor = Color.LightGray, Cursor = Cursors.Hand });
            card.Controls.Add(new Label { Text = series.Description, Location = new Point(13, 240), Width = 198, Height = 58, Font = new Font("Segoe UI", 8), ForeColor = Color.Gainsboro, AutoEllipsis = true, Cursor = Cursors.Hand });

            EventHandler open = (s, e) => OpenDetails(series);
            EventHandler enter = (s, e) => { card.IsHovered = true; card.BackColor = Color.FromArgb(55, 52, 79); card.Invalidate(); };
            EventHandler leave = (s, e) => { card.IsHovered = false; card.BackColor = Color.FromArgb(31, 34, 50); card.Invalidate(); };
            WireCardControls(card, open, enter, leave);
            return card;
        }

        private void WireCardControls(Control control, EventHandler open, EventHandler enter, EventHandler leave)
        {
            control.Click += open;
            control.MouseEnter += enter;
            control.MouseLeave += leave;
            control.MouseWheel += (s, e) => ScheduleScrollCheck();
            foreach (Control child in control.Controls) WireCardControls(child, open, enter, leave);
        }

        private void LoadPosterAsync(string url, PictureBox picture)
        {
            ThreadPool.QueueUserWorkItem(_ =>
            {
                try
                {
                    byte[] bytes = posterCache.GetOrAdd(url, key =>
                    {
                        posterDownloads.Wait();
                        try
                        {
                            using (var client = new WebClient()) return client.DownloadData(key);
                        }
                        finally { posterDownloads.Release(); }
                    });
                    using (var stream = new MemoryStream(bytes))
                    using (var image = Image.FromStream(stream))
                    {
                        var copy = new Bitmap(image);
                        if (picture.IsDisposed || !picture.IsHandleCreated) { copy.Dispose(); return; }
                        picture.BeginInvoke((Action)(() => { if (picture.IsDisposed) copy.Dispose(); else picture.Image = copy; }));
                    }
                }
                catch { /* Постер необязателен: остается градиентная обложка. */ }
            });
        }

        private void UpdateBackdrop(string genre)
        {
            if (backdrop == null) return;
            string[] palette = genre != null && palettes.ContainsKey(genre) ? palettes[genre] : palettes["Драма"];
            backdrop.AnimateTo(palette);
            backdrop.Invalidate(true);
        }

        private void OpenDetails(Series series)
        {
            UpdateBackdrop(series.Genre);
            if (String.IsNullOrWhiteSpace(tmdbToken))
            {
                using (var dialog = new DetailsForm(series, new InvalidOperationException("Сначала добавьте TMDB API-токен кнопкой в верхней панели.")))
                    dialog.ShowDialog(this);
                return;
            }
            status.Text = "Загружаем описание и актерский состав из TMDB…";
            string token = tmdbToken;
            string language = ApiLanguage();
            ThreadPool.QueueUserWorkItem(_ =>
            {
                Series detailed = series;
                Exception error = null;
                try
                {
                    detailed = TMDbService.Enrich(series, token, language);
                }
                catch (Exception ex) { error = ex; }
                if (IsDisposed) return;
                BeginInvoke((Action)(() =>
                {
                    status.Text = "Открыта карточка: " + series.Title;
                    if (error == null)
                    {
                        CatalogStore.Save(items);
                        RenderCards();
                    }
                    using (var dialog = new DetailsForm(detailed, error)) dialog.ShowDialog(this);
                }));
            });
        }

        private class GradientPanel : Panel
        {
            private readonly System.Windows.Forms.Timer animation = new System.Windows.Forms.Timer { Interval = 25 };
            private Color[] startColors;
            private Color[] endColors;
            private int animationFrame;

            public string[] Palette { get; set; }

            public GradientPanel()
            {
                animation.Tick += (s, e) =>
                {
                    animationFrame++;
                    if (animationFrame >= 16)
                    {
                        animationFrame = 16;
                        Palette = new[] { ColorTranslator.ToHtml(endColors[0]), ColorTranslator.ToHtml(endColors[1]), ColorTranslator.ToHtml(endColors[2]) };
                        animation.Stop();
                    }
                    Invalidate();
                };
            }

            public void AnimateTo(string[] palette)
            {
                startColors = CurrentColors();
                endColors = new[]
                {
                    ColorTranslator.FromHtml(palette[0]),
                    ColorTranslator.FromHtml(palette[1]),
                    ColorTranslator.FromHtml(palette[2])
                };
                animationFrame = 0;
                animation.Start();
            }

            private Color[] CurrentColors()
            {
                if (startColors == null || endColors == null || !animation.Enabled)
                {
                    string[] palette = Palette ?? new[] { "#1a1a2e", "#16213e", "#0f3460" };
                    return new[] { ColorTranslator.FromHtml(palette[0]), ColorTranslator.FromHtml(palette[1]), ColorTranslator.FromHtml(palette[2]) };
                }
                return BlendColors();
            }

            private Color[] BlendColors()
            {
                float progress = Math.Min(1f, animationFrame / 16f);
                var blended = new Color[3];
                for (int i = 0; i < blended.Length; i++)
                {
                    blended[i] = Color.FromArgb(
                        (int)(startColors[i].R + (endColors[i].R - startColors[i].R) * progress),
                        (int)(startColors[i].G + (endColors[i].G - startColors[i].G) * progress),
                        (int)(startColors[i].B + (endColors[i].B - startColors[i].B) * progress));
                }
                return blended;
            }

            protected override void OnPaintBackground(PaintEventArgs e)
            {
                if (ClientRectangle.Width == 0 || ClientRectangle.Height == 0) return;
                Color[] colors = animation.Enabled ? BlendColors() : CurrentColors();
                using (var brush = new LinearGradientBrush(ClientRectangle, colors[0], colors[2], 35f))
                {
                    brush.InterpolationColors = new ColorBlend
                    {
                        Colors = colors,
                        Positions = new[] { 0f, 0.5f, 1f }
                    };
                    e.Graphics.FillRectangle(brush, ClientRectangle);
                }
            }

            protected override void Dispose(bool disposing)
            {
                if (disposing) animation.Dispose();
                base.Dispose(disposing);
            }
        }

        private class SeriesCardPanel : Panel
        {
            public bool IsHovered { get; set; }

            public SeriesCardPanel()
            {
                DoubleBuffered = true;
                ResizeRedraw = true;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                if (!IsHovered) return;
                using (var pen = new Pen(Color.FromArgb(190, 161, 255), 3))
                {
                    e.Graphics.DrawRectangle(pen, 1, 1, Width - 3, Height - 3);
                }
            }
        }

        private class DetailsForm : Form
        {
            public DetailsForm(Series series, Exception error)
            {
                Text = "О сериале — " + series.Title;
                Size = new Size(760, 620);
                MinimumSize = new Size(640, 520);
                StartPosition = FormStartPosition.CenterParent;
                BackColor = Color.FromArgb(25, 28, 43);
                ForeColor = Color.White;
                Controls.Add(new Label { Text = series.Title, Dock = DockStyle.Top, Height = 55, Padding = new Padding(22, 12, 12, 0), Font = new Font("Segoe UI", 18, FontStyle.Bold) });
                Controls.Add(new Label
                {
                    Text = series.Genre + "  ·  " + (series.Year == 0 ? "год неизвестен" : series.Year.ToString()) +
                           (series.Seasons > 0 ? "  ·  " + series.Seasons + " сезонов" : ""),
                    Dock = DockStyle.Top, Height = 32, Padding = new Padding(24, 0, 0, 0), ForeColor = Color.LightGray
                });
                Controls.Add(new TextBox
                {
                    Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Top, Height = 220,
                    BorderStyle = BorderStyle.None, BackColor = Color.FromArgb(25, 28, 43), ForeColor = Color.White,
                    Font = new Font("Segoe UI", 10), Text = String.IsNullOrWhiteSpace(series.Description) ? "Описание пока не добавлено." : series.Description
                });
                Controls.Add(new Label
                {
                    Text = "АКТЁРСКИЙ СОСТАВ\r\n" + (String.IsNullOrWhiteSpace(series.Cast) ? "Состав появится после получения данных TMDB." : series.Cast),
                    Dock = DockStyle.Top, Height = 115, Padding = new Padding(24, 10, 24, 5), ForeColor = Color.Gainsboro, AutoEllipsis = true
                });
                var links = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 60, Padding = new Padding(16, 8, 8, 8), BackColor = Color.FromArgb(20, 23, 37) };
                Controls.Add(links);
                AddLink(links, "▶ Трейлер", String.IsNullOrWhiteSpace(series.TrailerUrl) ? YouTubeSearch(series.Title) : series.TrailerUrl);
                AddLink(links, "Wikipedia", String.IsNullOrWhiteSpace(series.WikiUrl) ? Wikipedia(series.Title) : series.WikiUrl);
                if (!String.IsNullOrWhiteSpace(series.OfficialUrl)) AddLink(links, "Официальный сайт", series.OfficialUrl);
                if (error != null) links.Controls.Add(new Label { Text = "Для полного описания и актёрского состава нужен TMDB API-токен и доступ к интернету.", AutoSize = true, ForeColor = Color.Silver, Padding = new Padding(5, 10, 0, 0) });
                links.BringToFront();
            }

            private static void AddLink(Control parent, string caption, string url)
            {
                var link = new LinkLabel { Text = caption, AutoSize = true, LinkColor = Color.FromArgb(170, 155, 255), Padding = new Padding(8, 10, 8, 0), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
                link.Click += (s, e) => { try { System.Diagnostics.Process.Start(url); } catch { MessageBox.Show("Не удалось открыть ссылку."); } };
                parent.Controls.Add(link);
            }
        }

        private class TokenDialog : Form
        {
            private readonly TextBox tokenBox;
            public string Token => tokenBox.Text;

            public TokenDialog(string existingToken)
            {
                Text = "Подключить TMDB";
                Size = new Size(570, 290);
                MinimumSize = new Size(520, 270);
                StartPosition = FormStartPosition.CenterParent;
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MaximizeBox = false;
                BackColor = Color.FromArgb(27, 30, 45);
                ForeColor = Color.White;

                Controls.Add(new Label
                {
                    Text = "Вставьте TMDB API Read Access Token (Bearer) или API Key v3.\r\nТокен хранится локально в зашифрованном виде для вашей учётной записи Windows.",
                    Left = 20, Top = 20, Width = 510, Height = 58, ForeColor = Color.Gainsboro
                });
                tokenBox = new TextBox
                {
                    Left = 20, Top = 92, Width = 510, Height = 30, Text = existingToken ?? "",
                    UseSystemPasswordChar = true, BackColor = Color.FromArgb(44, 48, 66), ForeColor = Color.White
                };
                Controls.Add(tokenBox);
                var show = new CheckBox { Text = "Показать токен", Left = 20, Top = 132, Width = 150, ForeColor = Color.Gainsboro };
                show.CheckedChanged += (s, e) => tokenBox.UseSystemPasswordChar = !show.Checked;
                Controls.Add(show);
                var save = new Button { Text = "Сохранить", Left = 310, Top = 190, Width = 100, Height = 34, DialogResult = DialogResult.OK };
                var cancel = new Button { Text = "Отмена", Left = 420, Top = 190, Width = 100, Height = 34, DialogResult = DialogResult.Cancel };
                Controls.Add(save);
                Controls.Add(cancel);
                AcceptButton = save;
                CancelButton = cancel;
            }
        }

        private static string YouTubeSearch(string title) => "https://www.youtube.com/results?search_query=" + Uri.EscapeDataString(title + " official trailer");
        private static string Wikipedia(string title) => "https://en.wikipedia.org/wiki/" + Uri.EscapeDataString(title.Replace(' ', '_'));

    }
}
