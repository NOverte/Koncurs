using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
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
        private FlowLayoutPanel cards;
        private TextBox searchBox;
        private ComboBox genreFilter;
        private ComboBox countryFilter;
        private ComboBox languageFilter;
        private ComboBox statusFilter;
        private ComboBox typeFilter;
        private ComboBox ratingFilter;
        private ComboBox sortFilter;
        private NumericUpDown fromYear;
        private NumericUpDown toYear;
        private Label status;
        private GradientPanel backdrop;
        private Button apiSearch;
        private bool searching;

        public MainForm()
        {
            InitializeComponent();
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            MinimumSize = new Size(900, 620);
            BuildInterface();
            RenderCards();
        }

        private void BuildInterface()
        {
            Text = "SerialTVCatalog — каталог сериалов";
            BackColor = Color.FromArgb(18, 21, 35);
            ForeColor = Color.White;

            var header = new Panel { Dock = DockStyle.Top, Height = 88, BackColor = Color.FromArgb(18, 21, 35) };
            Controls.Add(header);
            header.Controls.Add(new Label
            {
                Text = "SERIAL  /  TV CATALOG", AutoSize = true, Location = new Point(22, 13),
                Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = Color.White
            });
            header.Controls.Add(new Label
            {
                Text = "Каталог сериалов  ·  данные TVMaze", AutoSize = true, Location = new Point(24, 51),
                Font = new Font("Segoe UI", 9), ForeColor = Color.LightGray
            });

            var filterBar = new Panel { Dock = DockStyle.Top, Height = 112, Padding = new Padding(18, 8, 18, 8), BackColor = Color.FromArgb(24, 28, 45) };
            Controls.Add(filterBar);

            searchBox = new TextBox { Location = new Point(14, 10), Width = 210, Height = 29, Font = new Font("Segoe UI", 10) };
            searchBox.HandleCreated += (s, e) => SendMessage(searchBox.Handle, EmSetCueBanner, IntPtr.Zero, "Название сериала…");
            searchBox.TextChanged += (s, e) => RenderCards();
            filterBar.Controls.Add(searchBox);
            apiSearch = MakeButton("Найти", 230, 8, 82);
            apiSearch.Click += (s, e) => SearchTvMaze();
            filterBar.Controls.Add(apiSearch);

            genreFilter = FilterCombo(filterBar, 320, 10, 145, "Все жанры", genres);
            genreFilter.SelectedIndexChanged += (s, e) =>
            {
                UpdateBackdrop(genreFilter.SelectedIndex == 0 ? null : genreFilter.Text);
                RenderCards();
            };
            countryFilter = FilterCombo(filterBar, 473, 10, 130, "Все страны", new[] { "United States", "United Kingdom", "Canada", "Australia", "Japan", "South Korea", "France", "Germany", "Не указана" });
            languageFilter = FilterCombo(filterBar, 611, 10, 120, "Все языки", new[] { "English", "Japanese", "Korean", "French", "German", "Spanish", "Russian" });
            typeFilter = FilterCombo(filterBar, 739, 10, 115, "Все типы", new[] { "Scripted", "Animation", "Documentary", "Reality", "Talk Show", "News", "Sports" });
            statusFilter = FilterCombo(filterBar, 862, 10, 112, "Любой статус", new[] { "Running", "Ended", "To Be Determined", "In Development" });

            filterBar.Controls.Add(new Label { Text = "Год выпуска", AutoSize = true, Location = new Point(15, 64), ForeColor = Color.Gainsboro });
            fromYear = YearControl(95, 57);
            fromYear.Value = 1900;
            filterBar.Controls.Add(fromYear);
            filterBar.Controls.Add(new Label { Text = "—", AutoSize = true, Location = new Point(182, 63), ForeColor = Color.Gainsboro });
            toYear = YearControl(201, 57);
            toYear.Value = DateTime.Now.Year;
            filterBar.Controls.Add(toYear);

            ratingFilter = FilterCombo(filterBar, 300, 57, 125, "Любой рейтинг", new[] { "7+", "8+", "9+" });
            sortFilter = FilterCombo(filterBar, 438, 57, 174, "Сначала популярные", new[] { "По названию", "Сначала новые", "По рейтингу" });
            foreach (ComboBox filter in new[] { countryFilter, languageFilter, typeFilter, statusFilter, ratingFilter, sortFilter })
                filter.SelectedIndexChanged += (s, e) => RenderCards();
            fromYear.ValueChanged += (s, e) => RenderCards();
            toYear.ValueChanged += (s, e) => RenderCards();

            status = new Label { Dock = DockStyle.Bottom, Height = 26, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(14, 0, 0, 0), ForeColor = Color.Silver, BackColor = Color.FromArgb(18, 21, 35) };
            Controls.Add(status);
            backdrop = new GradientPanel { Dock = DockStyle.Fill, Palette = palettes["Драма"] };
            Controls.Add(backdrop);
            cards = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, AutoScroll = true, WrapContents = true, Padding = new Padding(20),
                BackColor = Color.Transparent, FlowDirection = FlowDirection.LeftToRight
            };
            backdrop.Controls.Add(cards);

            status.BringToFront();
            filterBar.BringToFront();
            header.BringToFront();
        }

        private NumericUpDown YearControl(int left, int top)
        {
            return new NumericUpDown { Location = new Point(left, top), Width = 82, Minimum = 1900, Maximum = 2100, Value = DateTime.Now.Year };
        }

        private ComboBox FilterCombo(Panel parent, int left, int top, int width, string allText, string[] values)
        {
            var combo = new ComboBox
            {
                Location = new Point(left, top), Width = width, DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 8.5f)
            };
            combo.Items.Add(allText);
            combo.Items.AddRange(values);
            combo.SelectedIndex = 0;
            parent.Controls.Add(combo);
            return combo;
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

        private void SearchTvMaze()
        {
            string query = searchBox.Text.Trim();
            if (query.Length == 0)
            {
                MessageBox.Show("Введите название сериала для поиска в TVMaze.", "Поиск", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (searching) return;
            searching = true;
            apiSearch.Enabled = false;
            status.Text = "Ищем сериалы через TVMaze…";

            ThreadPool.QueueUserWorkItem(_ =>
            {
                List<Series> found = null;
                Exception error = null;
                try { found = TVMazeService.Search(query); }
                catch (Exception ex) { error = ex; }

                if (IsDisposed) return;
                BeginInvoke((Action)(() =>
                {
                    searching = false;
                    apiSearch.Enabled = true;
                    if (error != null)
                    {
                        status.Text = "Не удалось связаться с TVMaze. Проверьте интернет-соединение.";
                        MessageBox.Show("Ошибка запроса к TVMaze:\n" + error.Message, "Сетевая ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    if (found.Count > 0) UpdateBackdrop(found[0].Genre);
                    int added = 0;
                    foreach (Series result in found)
                    {
                        int existingIndex = items.FindIndex(x =>
                            (result.TvMazeId > 0 && x.TvMazeId == result.TvMazeId) ||
                            (x.TvMazeId == 0 && String.Equals(x.Title, result.Title, StringComparison.OrdinalIgnoreCase)));
                        if (existingIndex >= 0) items[existingIndex] = result;
                        else { items.Insert(0, result); added++; }
                    }
                    CatalogStore.Save(items);
                    RenderCards();
                    status.Text = "TVMaze: найдено " + found.Count + ", добавлено новых: " + added + ". API-ключ не требуется.";
                }));
            });
        }

        private void RenderCards()
        {
            if (cards == null) return;
            cards.SuspendLayout();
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
                if (statusFilter.SelectedIndex > 0 && !String.Equals(series.Status, statusFilter.Text, StringComparison.OrdinalIgnoreCase)) continue;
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
            status.Text = "Показано: " + count + " из " + items.Count + "  ·  фильтры можно комбинировать";
        }

        private Control CreateCard(Series series)
        {
            string[] palette = palettes.ContainsKey(series.Genre) ? palettes[series.Genre] : palettes["Драма"];
            var card = new SeriesCardPanel { Width = 224, Height = 310, Margin = new Padding(10), BackColor = Color.FromArgb(31, 34, 50), Cursor = Cursors.Hand };
            var art = new GradientPanel { Dock = DockStyle.Top, Height = 175, Palette = palette, Cursor = Cursors.Hand };
            var poster = new PictureBox { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.Transparent, Cursor = Cursors.Hand };
            art.Controls.Add(poster);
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
            foreach (Control child in control.Controls) WireCardControls(child, open, enter, leave);
        }

        private void LoadPosterAsync(string url, PictureBox picture)
        {
            ThreadPool.QueueUserWorkItem(_ =>
            {
                try
                {
                    byte[] bytes;
                    using (var client = new WebClient()) bytes = client.DownloadData(url);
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
        }

        private void OpenDetails(Series series)
        {
            UpdateBackdrop(series.Genre);
            status.Text = "Загружаем описание и актерский состав…";
            ThreadPool.QueueUserWorkItem(_ =>
            {
                Series detailed = series;
                Exception error = null;
                try { detailed = TVMazeService.GetDetails(series); }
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
                Size = new Size(620, 510);
                MinimumSize = new Size(520, 420);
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
                    Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Top, Height = 150,
                    BorderStyle = BorderStyle.None, BackColor = Color.FromArgb(25, 28, 43), ForeColor = Color.White,
                    Font = new Font("Segoe UI", 10), Text = String.IsNullOrWhiteSpace(series.Description) ? "Описание пока не добавлено." : series.Description
                });
                Controls.Add(new Label
                {
                    Text = "АКТЁРСКИЙ СОСТАВ\r\n" + (String.IsNullOrWhiteSpace(series.Cast) ? "Состав доступен после получения данных TVMaze." : series.Cast),
                    Dock = DockStyle.Top, Height = 115, Padding = new Padding(24, 10, 24, 5), ForeColor = Color.Gainsboro, AutoEllipsis = true
                });
                var links = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 60, Padding = new Padding(16, 8, 8, 8), BackColor = Color.FromArgb(20, 23, 37) };
                Controls.Add(links);
                AddLink(links, "▶ Трейлер", String.IsNullOrWhiteSpace(series.TrailerUrl) ? YouTubeSearch(series.Title) : series.TrailerUrl);
                AddLink(links, "Wikipedia", String.IsNullOrWhiteSpace(series.WikiUrl) ? Wikipedia(series.Title) : series.WikiUrl);
                if (!String.IsNullOrWhiteSpace(series.OfficialUrl)) AddLink(links, "Официальный сайт", series.OfficialUrl);
                if (error != null) links.Controls.Add(new Label { Text = "Не удалось загрузить актерский состав — проверьте интернет.", AutoSize = true, ForeColor = Color.Silver, Padding = new Padding(5, 10, 0, 0) });
                links.BringToFront();
            }

            private static void AddLink(Control parent, string caption, string url)
            {
                var link = new LinkLabel { Text = caption, AutoSize = true, LinkColor = Color.FromArgb(170, 155, 255), Padding = new Padding(8, 10, 8, 0), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
                link.Click += (s, e) => { try { System.Diagnostics.Process.Start(url); } catch { MessageBox.Show("Не удалось открыть ссылку."); } };
                parent.Controls.Add(link);
            }
        }

        private static string YouTubeSearch(string title) => "https://www.youtube.com/results?search_query=" + Uri.EscapeDataString(title + " official trailer");
        private static string Wikipedia(string title) => "https://en.wikipedia.org/wiki/" + Uri.EscapeDataString(title.Replace(' ', '_'));

    }
}
