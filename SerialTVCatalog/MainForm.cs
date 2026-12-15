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

            var addButton = MakeButton("＋ Добавить", 0, 23, 120);
            addButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            addButton.Click += (s, e) => EditSeries(null);
            header.Controls.Add(addButton);
            Resize += (s, e) => addButton.Left = header.ClientSize.Width - 150;
            addButton.Left = header.ClientSize.Width - 150;

            var filterBar = new Panel { Dock = DockStyle.Top, Height = 82, Padding = new Padding(18, 10, 18, 8), BackColor = Color.FromArgb(24, 28, 45) };
            Controls.Add(filterBar);

            searchBox = new TextBox { Location = new Point(14, 12), Width = 230, Height = 29, Font = new Font("Segoe UI", 10) };
            searchBox.HandleCreated += (s, e) => SendMessage(searchBox.Handle, EmSetCueBanner, IntPtr.Zero, "Название сериала…");
            searchBox.TextChanged += (s, e) => RenderCards();
            filterBar.Controls.Add(searchBox);

            apiSearch = MakeButton("Искать в TVMaze", 252, 9, 142);
            apiSearch.Click += (s, e) => SearchTvMaze();
            filterBar.Controls.Add(apiSearch);

            genreFilter = new ComboBox { Location = new Point(410, 12), Width = 175, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9) };
            genreFilter.Items.Add("Все жанры");
            genreFilter.Items.AddRange(genres);
            genreFilter.SelectedIndex = 0;
            genreFilter.SelectedIndexChanged += (s, e) =>
            {
                UpdateBackdrop(genreFilter.SelectedIndex == 0 ? null : genreFilter.Text);
                RenderCards();
            };
            filterBar.Controls.Add(genreFilter);

            filterBar.Controls.Add(new Label { Text = "Год с", AutoSize = true, Location = new Point(600, 17), ForeColor = Color.Gainsboro });
            fromYear = YearControl(650, 12);
            fromYear.Value = 1900;
            filterBar.Controls.Add(fromYear);
            filterBar.Controls.Add(new Label { Text = "по", AutoSize = true, Location = new Point(745, 17), ForeColor = Color.Gainsboro });
            toYear = YearControl(772, 12);
            toYear.Value = DateTime.Now.Year;
            filterBar.Controls.Add(toYear);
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

            foreach (Series series in items)
            {
                if (query.Length > 0 && (series.Title ?? "").IndexOf(query, StringComparison.OrdinalIgnoreCase) < 0) continue;
                if (genre != "Все жанры" && series.Genre != genre) continue;
                if (series.Year > 0 && (series.Year < fromYear.Value || series.Year > toYear.Value)) continue;
                cards.Controls.Add(CreateCard(series));
                count++;
            }
            cards.ResumeLayout();
            status.Text = "Показано: " + count + " из " + items.Count + "  ·  фильтры можно комбинировать";
        }

        private Control CreateCard(Series series)
        {
            string[] palette = palettes.ContainsKey(series.Genre) ? palettes[series.Genre] : palettes["Драма"];
            var card = new Panel { Width = 224, Height = 310, Margin = new Padding(10), BackColor = Color.FromArgb(31, 34, 50), Cursor = Cursors.Hand };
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
            EventHandler enter = (s, e) => { card.Top -= 3; card.BackColor = Color.FromArgb(55, 52, 79); };
            EventHandler leave = (s, e) => { card.Top += 3; card.BackColor = Color.FromArgb(31, 34, 50); };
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
            backdrop.Palette = palette;
            backdrop.Invalidate();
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

        private void EditSeries(Series existing)
        {
            using (var dialog = new EditForm(existing, genres))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                if (existing == null) items.Add(dialog.Result);
                else
                {
                    existing.Title = dialog.Result.Title;
                    existing.Genre = dialog.Result.Genre;
                    existing.Year = dialog.Result.Year;
                    existing.Seasons = dialog.Result.Seasons;
                    existing.Description = dialog.Result.Description;
                    existing.Poster = dialog.Result.Poster;
                }
                CatalogStore.Save(items);
                RenderCards();
            }
        }

        private class GradientPanel : Panel
        {
            public string[] Palette { get; set; }
            protected override void OnPaintBackground(PaintEventArgs e)
            {
                if (ClientRectangle.Width == 0 || ClientRectangle.Height == 0) return;
                string[] colors = Palette ?? new[] { "#1a1a2e", "#16213e", "#0f3460" };
                using (var brush = new LinearGradientBrush(ClientRectangle,
                    ColorTranslator.FromHtml(colors[0]), ColorTranslator.FromHtml(colors[2]), 35f))
                {
                    brush.InterpolationColors = new ColorBlend
                    {
                        Colors = new[] { ColorTranslator.FromHtml(colors[0]), ColorTranslator.FromHtml(colors[1]), ColorTranslator.FromHtml(colors[2]) },
                        Positions = new[] { 0f, 0.5f, 1f }
                    };
                    e.Graphics.FillRectangle(brush, ClientRectangle);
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

        private class EditForm : Form
        {
            private readonly TextBox title, year, seasons, description, poster;
            private readonly ComboBox genre;
            public Series Result { get; private set; }

            public EditForm(Series source, string[] genres)
            {
                Text = "Карточка сериала";
                Size = new Size(470, 510);
                FormBorderStyle = FormBorderStyle.FixedDialog;
                StartPosition = FormStartPosition.CenterParent;
                MaximizeBox = false;
                BackColor = Color.FromArgb(27, 30, 45);
                ForeColor = Color.White;
                int y = 18;
                title = AddField("Название", source?.Title, ref y);
                AddLabel("Жанр", y);
                genre = new ComboBox { Left = 150, Top = y, Width = 270, DropDownStyle = ComboBoxStyle.DropDownList };
                genre.Items.AddRange(genres);
                genre.SelectedItem = source?.Genre ?? genres[0];
                Controls.Add(genre);
                y += 42;
                year = AddField("Год выхода", source?.Year.ToString() ?? DateTime.Now.Year.ToString(), ref y);
                seasons = AddField("Сезоны", source?.Seasons.ToString() ?? "1", ref y);
                poster = AddField("Постер (URL)", source?.Poster, ref y);
                description = AddField("Описание", source?.Description, ref y, 62);
                var save = new Button { Text = "Сохранить", Left = 150, Top = 420, Width = 120, Height = 34, DialogResult = DialogResult.OK };
                save.Click += (s, e) => ValidateAndBuild();
                Controls.Add(save);
            }

            private void ValidateAndBuild()
            {
                int parsedYear, parsedSeasons;
                if (String.IsNullOrWhiteSpace(title.Text) || !int.TryParse(year.Text, out parsedYear) || !int.TryParse(seasons.Text, out parsedSeasons))
                {
                    MessageBox.Show("Введите название и корректные значения года и числа сезонов.");
                    DialogResult = DialogResult.None;
                    return;
                }
                Result = new Series
                {
                    Title = title.Text.Trim(), Genre = genre.Text, Year = parsedYear, Seasons = parsedSeasons,
                    Description = description.Text.Trim(), Poster = poster.Text.Trim(),
                    TrailerUrl = YouTubeSearch(title.Text.Trim()), WikiUrl = Wikipedia(title.Text.Trim())
                };
            }

            private void AddLabel(string text, int top)
            {
                Controls.Add(new Label { Text = text, Left = 22, Top = top + 4, Width = 120, ForeColor = Color.Gainsboro });
            }

            private TextBox AddField(string label, string value, ref int top, int height = 28)
            {
                AddLabel(label, top);
                var field = new TextBox
                {
                    Left = 150, Top = top, Width = 270, Height = height, Text = value ?? "", Multiline = height > 28,
                    BackColor = Color.FromArgb(44, 48, 66), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle
                };
                Controls.Add(field);
                top += height + 14;
                return field;
            }
        }
    }
}
