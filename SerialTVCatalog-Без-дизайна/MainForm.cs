using System;
using System.Drawing;
using System.Windows.Forms;
namespace SerialTVCatalog
{
    public partial class MainForm : Form
{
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
    }
}
