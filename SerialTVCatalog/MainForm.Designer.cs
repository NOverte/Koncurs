namespace SerialTVCatalog
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.SuspendLayout();
            // Visual Studio Windows Forms Designer surface. Shared visual defaults are
            // set here; dynamic catalog controls and cards are assembled in MainForm.Build().
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 760);
            this.MinimumSize = new System.Drawing.Size(800, 560);
            this.BackColor = System.Drawing.Color.FromArgb(18, 21, 35);
            this.ForeColor = System.Drawing.Color.White;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SerialTVCatalog — каталог сериалов";
            this.ResumeLayout(false);
        }
    }
}
