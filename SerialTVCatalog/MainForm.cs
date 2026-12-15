using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Net;
using System.Runtime.InteropServices;
using System.Windows.Forms;
namespace SerialTVCatalog
{
    public partial class MainForm : Form
{
        readonly string[] genres={
            "Драма","Комедия","Триллер","Ужасы","Фантастика","Фэнтези","Детектив","Криминал","Мелодрама","Исторический","Постапокалипсис","Аниме","Документальный","Медицинский","Шпионский"
        };
        readonly Dictionary<string,string[]> colors=new Dictionary<string,string[]> {
            {
                "Драма",new[]{
                    "#1a1a2e","#16213e","#0f3460"
                }
            }
            ,{
                "Комедия",new[]{
                    "#ff9a3c","#ffd93d","#6bcb77"
                }
            }
            ,{
                "Триллер",new[]{
                    "#0d0d0d","#2b2b2b","#5c1a1a"
                }
            }
            ,{
                "Ужасы",new[]{
                    "#000000","#1a0000","#4a0000"
                }
            }
            ,{
                "Фантастика",new[]{
                    "#0f0c29","#302b63","#00d4ff"
                }
            }
            ,{
                "Фэнтези",new[]{
                    "#2e1a47","#6a2c70","#f9a826"
                }
            }
            ,{
                "Детектив",new[]{
                    "#2c3e50","#4b6584","#a5b1c2"
                }
            }
            ,{
                "Криминал",new[]{
                    "#1e1e1e","#3d3d3d","#8b0000"
                }
            }
            ,{
                "Мелодрама",new[]{
                    "#ff6b9d","#ffa5c3","#ffe0e9"
                }
            }
            ,{
                "Исторический",new[]{
                    "#3e2723","#795548","#d7ccc8"
                }
            }
            ,{
                "Постапокалипсис",new[]{
                    "#1a1a1a","#4a3f35","#c2a878"
                }
            }
            ,{
                "Аниме",new[]{
                    "#ff3c00","#ffcc00","#00c2ff"
                }
            }
            ,{
                "Документальный",new[]{
                    "#f5f5f5","#b0bec5","#37474f"
                }
            }
            ,{
                "Медицинский",new[]{
                    "#e3f2fd","#90caf9","#1565c0"
                }
            }
            ,{
                "Шпионский",new[]{
                    "#0b0b0b","#2f3e46","#84a98c"
                }
            }
        };
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int message, IntPtr wParam, string lParam);
        private const int EmSetCueBanner = 0x1501;
        List<Series> items=CatalogStore.Load();
        FlowLayoutPanel cards;
        TextBox search;
        bool dark=true;
        public MainForm(){
            InitializeComponent();
            if (System.ComponentModel.LicenseManager.UsageMode==System.ComponentModel.LicenseUsageMode.Designtime)return;
            MinimumSize=new Size(800,560);
            BackColor=Color.FromArgb(18,21,35);
            ForeColor=Color.White;
            Build();
            Render();
        }
        void Build(){
            var head=new Panel{
                Dock=DockStyle.Top,Height=106,Padding=new Padding(22,12,22,10),BackColor=Color.FromArgb(21,25,43)
            };
            Controls.Add(head);
            var title=new Label{
                Text="SERIAL  /  TV CATALOG",Font=new Font("Segoe UI",17,FontStyle.Bold),AutoSize=true,Location=new Point(20,12),ForeColor=Color.White
            };
            head.Controls.Add(title);
            var sub=new Label{
                Text="Твоя личная коллекция сериалов",Font=new Font("Segoe UI",9),AutoSize=true,Location=new Point(22,49),ForeColor=Color.LightGray
            };
            head.Controls.Add(sub);
            var add=Button("＋ Добавить сериал",new Point(760,25),150);
            add.Anchor=AnchorStyles.Top|AnchorStyles.Right;
            add.Click+=(s,e)=>Edit(null);
            head.Controls.Add(add);
            var theme=Button("◐",new Point(920,25),56);
            theme.Anchor=AnchorStyles.Top|AnchorStyles.Right;
            theme.Click+=(s,e)=>{
                dark=!dark;
                BackColor=dark?Color.FromArgb(18,21,35):Color.FromArgb(238,241,247);
                ForeColor=dark?Color.White:Color.FromArgb(35,42,55);
                Render();
            };
            head.Controls.Add(theme);
            search=new TextBox{
                Location=new Point(22,125),Width=320,Height=30,Font=new Font("Segoe UI",10)
            };
            search.HandleCreated+=(s,e)=>SendMessage(search.Handle,EmSetCueBanner,IntPtr.Zero,"Поиск по сериалам и жанрам…");
            search.TextChanged+=(s,e)=>Render();
            Controls.Add(search);
            var hint=new Label{
                Text="КОЛЛЕКЦИЯ",Location=new Point(365,132),AutoSize=true,Font=new Font("Segoe UI",9,FontStyle.Bold),ForeColor=Color.Silver
            };
            Controls.Add(hint);
            cards=new FlowLayoutPanel{
                Dock=DockStyle.Fill,Padding=new Padding(18,12,18,20),AutoScroll=true,WrapContents=true,FlowDirection=FlowDirection.LeftToRight,BackColor=BackColor
            };
            Controls.Add(cards);
            cards.BringToFront();
            search.BringToFront();
            head.BringToFront();
            hint.BringToFront();
        }
        Button Button(string t,Point p,int w){
            return new Button{
                Text=t,Location=p,Width=w,Height=38,FlatStyle=FlatStyle.Flat,BackColor=Color.FromArgb(93,73,211),ForeColor=Color.White,Font=new Font("Segoe UI",9,FontStyle.Bold),Cursor=Cursors.Hand
            };
        }
        Color C(string h)=>ColorTranslator.FromHtml(h);
        void Render(){
            if (cards==null)return;
            cards.Controls.Clear();
            cards.BackColor=dark?Color.FromArgb(18,21,35):Color.FromArgb(238,241,247);
            string q=search?.Text.Trim()??"";
            foreach (var x in items){
                if (q.Length>0&&!((x.Title??"").IndexOf(q,StringComparison.OrdinalIgnoreCase)>=0||(x.Genre??"").IndexOf(q,StringComparison.OrdinalIgnoreCase)>=0))continue;
                cards.Controls.Add(Card(x));
            }
        }
        Control Card(Series x){
            var p=new Panel{
                Width=226,Height=325,Margin=new Padding(10),BackColor=Color.FromArgb(37,41,59),Cursor=Cursors.Hand
            };
            var gradient=new GradientPanel{
                Dock=DockStyle.Top,Height=193,Colors=colors.ContainsKey(x.Genre)?colors[x.Genre]:colors["Драма"]
            };
            p.Controls.Add(gradient);
            var poster=new PictureBox{
                Dock=DockStyle.Fill,SizeMode=PictureBoxSizeMode.Zoom,BackColor=Color.Transparent
            };
            gradient.Controls.Add(poster);
            if (!String.IsNullOrWhiteSpace(x.Poster)){
                try{
                    if (Uri.IsWellFormedUriString(x.Poster,UriKind.Absolute)&&x.Poster.StartsWith("http")){
                        using(var wc=new WebClient()){
                            var b=wc.DownloadData(x.Poster);
                            using(var ms=new MemoryStream(b))poster.Image=Image.FromStream(ms);
                        }
                    }
                    else if (File.Exists(x.Poster))poster.Image=Image.FromFile(x.Poster);
                }
                catch{
                }
            }
            if (poster.Image==null){
                var mark=new Label{
                    Text="▶",Dock=DockStyle.Fill,TextAlign=ContentAlignment.MiddleCenter,Font=new Font("Segoe UI",42,FontStyle.Bold),ForeColor=Color.FromArgb(170,255,255,255),BackColor=Color.Transparent
                };
                gradient.Controls.Add(mark);
                mark.BringToFront();
            }
            var name=new Label{
                Text=x.Title,Location=new Point(14,204),Width=195,Height=27,Font=new Font("Segoe UI",12,FontStyle.Bold),ForeColor=Color.White,AutoEllipsis=true
            };
            p.Controls.Add(name);
            var meta=new Label{
                Text=$"{x.Genre}   •   {x.Year}   •   {x.Seasons} сез.",Location=new Point(14,235),Width=198,Height=24,Font=new Font("Segoe UI",8),ForeColor=Color.FromArgb(183,184,202),AutoEllipsis=true
            };
            p.Controls.Add(meta);
            var desc=new Label{
                Text=x.Description,Location=new Point(14,260),Width=198,Height=49,Font=new Font("Segoe UI",8),ForeColor=Color.Gainsboro,AutoEllipsis=true
            };
            p.Controls.Add(desc);
            p.MouseEnter+=(s,e)=>{
                p.Top-=4;
                p.BackColor=Color.FromArgb(55,52,79);
            };
            p.MouseLeave+=(s,e)=>{
                p.Top+=4;
                p.BackColor=Color.FromArgb(37,41,59);
            };
            foreach (Control c in p.Controls){
                c.MouseEnter+=(s,e)=>{
                    p.Top-=4;
                    p.BackColor=Color.FromArgb(55,52,79);
                };
                c.MouseLeave+=(s,e)=>{
                    p.Top+=4;
                    p.BackColor=Color.FromArgb(37,41,59);
                };
            }
            p.Click+=(s,e)=>Edit(x);
            foreach (Control c in p.Controls)c.Click+=(s,e)=>Edit(x);
            return p;
        }
        void Edit(Series existing){
            using(var f=new EditForm(existing,genres)){
                var result=f.ShowDialog(this);
                if (result==DialogResult.Abort&&existing!=null){
                    items.Remove(existing);
                    CatalogStore.Save(items);
                    Render();
                    return;
                }
                if (result!=DialogResult.OK)return;
                if (existing==null)items.Add(f.Result);
                else {
                    existing.Title=f.Result.Title;
                    existing.Genre=f.Result.Genre;
                    existing.Year=f.Result.Year;
                    existing.Seasons=f.Result.Seasons;
                    existing.Description=f.Result.Description;
                    existing.Poster=f.Result.Poster;
                }
                CatalogStore.Save(items);
                Render();
            }
        }
        class GradientPanel:Panel{
            public string[] Colors;
            protected override void OnPaintBackground(PaintEventArgs e){
                if (Colors==null)return;
                using(var b=new LinearGradientBrush(ClientRectangle,ColorTranslator.FromHtml(Colors[0]),ColorTranslator.FromHtml(Colors[2]),45f)){
                    var blend=new ColorBlend(3);
                    blend.Colors=new[]{
                        ColorTranslator.FromHtml(Colors[0]),ColorTranslator.FromHtml(Colors[1]),ColorTranslator.FromHtml(Colors[2])
                    };
                    blend.Positions=new[]{
                        0f,.5f,1f
                    };
                    b.InterpolationColors=blend;
                    e.Graphics.FillRectangle(b,ClientRectangle);
                }
            }
        }
        class EditForm:Form{
            public Series Result;
            TextBox title,year,seasons,description,poster;
            ComboBox genre;
            public EditForm(Series data,string[] genres){
                Text="Карточка сериала";
                Size=new Size(450,510);
                FormBorderStyle=FormBorderStyle.FixedDialog;
                StartPosition=FormStartPosition.CenterParent;
                MaximizeBox=false;
                BackColor=Color.FromArgb(27,30,45);
                ForeColor=Color.White;
                int y=18;
                title=Field("Название",data?.Title,ref y);
                genre=new ComboBox{
                    Left=145,Top=y,Width=260,DropDownStyle=ComboBoxStyle.DropDownList
                };
                genre.Items.AddRange(genres);
                genre.SelectedItem=data?.Genre??genres[0];
                AddLabel("Жанр",y);
                Controls.Add(genre);
                y+=42;
                year=Field("Год выпуска",data?.Year.ToString()??DateTime.Now.Year.ToString(),ref y);
                seasons=Field("Количество сезонов",data?.Seasons.ToString()??"1",ref y);
                poster=Field("Путь к постеру / URL",data?.Poster,ref y);
                description=Field("Описание",data?.Description,ref y,60);
                var ok=new Button{
                    Text="Сохранить",Left=145,Top=390,Width=120,Height=36,DialogResult=DialogResult.OK
                };
                ok.Click+=(s,e)=>{
                    int yr,ss;
                    if (String.IsNullOrWhiteSpace(title.Text)||!int.TryParse(year.Text,out yr)||!int.TryParse(seasons.Text,out ss)){
                        MessageBox.Show("Укажите название и корректные числовые год/сезоны.");
                        DialogResult=DialogResult.None;
                        return;
                    }
                    Result=new Series{
                        Title=title.Text.Trim(),Genre=genre.Text,Year=yr,Seasons=ss,Poster=poster.Text.Trim(),Description=description.Text.Trim()
                    };
                };
                Controls.Add(ok);
                if (data!=null){
                    var del=new Button{
                        Text="Удалить",Left=280,Top=390,Width=120,Height=36
                    };
                    del.Click+=(s,e)=>{
                        if (MessageBox.Show("Удалить сериал из каталога?","Подтверждение",MessageBoxButtons.YesNo)==DialogResult.Yes){
                            Result=null;
                            DialogResult=DialogResult.Abort;
                            Close();
                        }
                    };
                    Controls.Add(del);
                }
            }
            void AddLabel(string t,int y){
                Controls.Add(new Label{
                    Text=t,Left=22,Top=y+4,Width=115,ForeColor=Color.Gainsboro
                }
                );
            }
            TextBox Field(string label,string value,ref int y,int h=28){
                AddLabel(label,y);
                var t=new TextBox{
                    Left=145,Top=y,Width=260,Height=h,Text=value??"",Multiline=h>28,BackColor=Color.FromArgb(44,48,66),ForeColor=Color.White,BorderStyle=BorderStyle.FixedSingle
                };
                Controls.Add(t);
                y+=h+14;
                return t;
            }
        }
    }
}
