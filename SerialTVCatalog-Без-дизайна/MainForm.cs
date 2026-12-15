using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
namespace SerialTVCatalog
{
    public partial class MainForm : Form
{
        readonly string[] genres={
            "Драма","Комедия","Триллер","Ужасы","Фантастика","Фэнтези","Детектив","Криминал","Мелодрама","Исторический","Постапокалипсис","Аниме","Документальный","Медицинский","Шпионский"
        };
        List<Series> data=CatalogStore.Load();
        DataGridView grid;
        TextBox search;
        public MainForm(){
            InitializeComponent();
            if (System.ComponentModel.LicenseManager.UsageMode==System.ComponentModel.LicenseUsageMode.Designtime)return;
            Text="SerialTVCatalog — простой вариант";
            StartPosition=FormStartPosition.CenterScreen;
            var bar=new Panel{
                Dock=DockStyle.Top,Height=72
            };
            Controls.Add(bar);
            bar.Controls.Add(new Label{
                Text="SerialTVCatalog — каталог сериалов",AutoSize=true,Left=14,Top=12,Font=new Font("Segoe UI",14,FontStyle.Bold)
            }
            );
            search=new TextBox{
                Left=16,Top=42,Width=300
            };
            search.TextChanged+=(s,e)=>RefreshGrid();
            bar.Controls.Add(search);
            var add=new Button{
                Text="Добавить",Left=350,Top=38,Width=90
            };
            add.Click+=(s,e)=>Edit(null);
            bar.Controls.Add(add);
            var edit=new Button{
                Text="Изменить",Left=450,Top=38,Width=90
            };
            edit.Click+=(s,e)=>Edit(Selected());
            bar.Controls.Add(edit);
            var del=new Button{
                Text="Удалить",Left=550,Top=38,Width=90
            };
            del.Click+=(s,e)=>{
                var x=Selected();
                if (x!=null){
                    data.Remove(x);
                    Save();
                }
            };
            bar.Controls.Add(del);
            grid=new DataGridView{
                Dock=DockStyle.Fill,ReadOnly=true,AllowUserToAddRows=false,SelectionMode=DataGridViewSelectionMode.FullRowSelect,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill
            };
            grid.Columns.Add("Title","Название");
            grid.Columns.Add("Genre","Жанр");
            grid.Columns.Add("Year","Год");
            grid.Columns.Add("Seasons","Сезоны");
            grid.Columns.Add("Description","Описание");
            Controls.Add(grid);
            grid.BringToFront();
            bar.BringToFront();
            RefreshGrid();
        }
        Series Selected(){
            return grid.CurrentRow?.Tag as Series;
        }
        void RefreshGrid(){
            if (grid==null)return;
            grid.Rows.Clear();
            foreach (var x in data)if (String.IsNullOrWhiteSpace(search.Text)||x.Title.IndexOf(search.Text,StringComparison.OrdinalIgnoreCase)>=0||x.Genre.IndexOf(search.Text,StringComparison.OrdinalIgnoreCase)>=0){
                int i=grid.Rows.Add(x.Title,x.Genre,x.Year,x.Seasons,x.Description);
                grid.Rows[i].Tag=x;
            }
        }
        void Save(){
            CatalogStore.Save(data);
            RefreshGrid();
        }
        void Edit(Series current){
            using(var f=new Form{
                Text="Сериал",Width=420,Height=440,StartPosition=FormStartPosition.CenterParent,FormBorderStyle=FormBorderStyle.FixedDialog
            }
            ){
                string[] labels={
                    "Название","Жанр","Год","Сезоны","Постер: путь или URL","Описание"
                };
                var inputs=new List<Control>();
                for (int i=0;i<labels.Length;i++){
                    int y=15+i*55;
                    f.Controls.Add(new Label{
                        Text=labels[i],Left=12,Top=y+5,Width=130
                    }
                    );
                    Control c=i==1?(Control)new ComboBox{
                        DropDownStyle=ComboBoxStyle.DropDownList
                    }
                    :new TextBox{
                        Multiline=i==5
                    };
                    c.Left=145;
                    c.Top=y;
                    c.Width=240;
                    c.Height=i==5?70:27;
                    if (i==1){
                        ((ComboBox)c).Items.AddRange(genres);
                        ((ComboBox)c).SelectedItem=current?.Genre??genres[0];
                    }
                    else c.Text=i==0?current?.Title:i==2?(current?.Year.ToString()??DateTime.Now.Year.ToString()):i==3?(current?.Seasons.ToString()??"1"):i==4?current?.Poster:i==5?current?.Description:"";
                    f.Controls.Add(c);
                    inputs.Add(c);
                }
                var ok=new Button{
                    Text="Сохранить",Left=145,Top=350,Width=110,DialogResult=DialogResult.OK
                };
                f.Controls.Add(ok);
                if (f.ShowDialog(this)==DialogResult.OK){
                    int year,seasons;
                    if (String.IsNullOrWhiteSpace(inputs[0].Text)||!int.TryParse(inputs[2].Text,out year)||!int.TryParse(inputs[3].Text,out seasons)){
                        MessageBox.Show("Проверьте название, год и сезоны.");
                        return;
                    }
                    var x=current??new Series();
                    x.Title=inputs[0].Text;
                    x.Genre=((ComboBox)inputs[1]).Text;
                    x.Year=year;
                    x.Seasons=seasons;
                    x.Poster=inputs[4].Text;
                    x.Description=inputs[5].Text;
                    if (current==null)data.Add(x);
                    Save();
                }
            }
        }
    }
}
