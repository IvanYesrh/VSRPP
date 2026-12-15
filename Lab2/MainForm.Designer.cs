namespace Lab2
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.menuOpen = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSaveAs = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.menuExit = new System.Windows.Forms.ToolStripMenuItem();
            this.menuView = new System.Windows.Forms.ToolStripMenuItem();
            this.menuChangeBg = new System.Windows.Forms.ToolStripMenuItem();
            this.menuToggleText = new System.Windows.Forms.ToolStripMenuItem();
            this.menuText = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSetText = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSetFont = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSetTextColor = new System.Windows.Forms.ToolStripMenuItem();
            this.menuFilters = new System.Windows.Forms.ToolStripMenuItem();
            this.menuGrayFilter = new System.Windows.Forms.ToolStripMenuItem();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ctxOpen = new System.Windows.Forms.ToolStripMenuItem();
            this.ctxSave = new System.Windows.Forms.ToolStripMenuItem();
            this.ctxSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.ctxToggleText = new System.Windows.Forms.ToolStripMenuItem();
            this.ctxGrayFilter = new System.Windows.Forms.ToolStripMenuItem();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
            this.fontDialog1 = new System.Windows.Forms.FontDialog();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuFile,
            this.menuView,
            this.menuText,
            this.menuFilters});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 24);
            this.menuStrip1.TabIndex = 0;
            // 
            // menuFile
            // 
            this.menuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuOpen,
            this.menuSaveAs,
            this.menuSeparator1,
            this.menuExit});
            this.menuFile.Name = "menuFile";
            this.menuFile.Size = new System.Drawing.Size(48, 20);
            this.menuFile.Text = "Файл";
            // 
            // menuOpen
            // 
            this.menuOpen.Name = "menuOpen";
            this.menuOpen.Size = new System.Drawing.Size(160, 22);
            this.menuOpen.Text = "Открыть...";
            this.menuOpen.Click += new System.EventHandler(this.menuOpen_Click);
            // 
            // menuSaveAs
            // 
            this.menuSaveAs.Name = "menuSaveAs";
            this.menuSaveAs.Size = new System.Drawing.Size(160, 22);
            this.menuSaveAs.Text = "Сохранить как...";
            this.menuSaveAs.Click += new System.EventHandler(this.menuSaveAs_Click);
            // 
            // menuSeparator1
            // 
            this.menuSeparator1.Name = "menuSeparator1";
            this.menuSeparator1.Size = new System.Drawing.Size(157, 6);
            // 
            // menuExit
            // 
            this.menuExit.Name = "menuExit";
            this.menuExit.Size = new System.Drawing.Size(160, 22);
            this.menuExit.Text = "Выход";
            this.menuExit.Click += new System.EventHandler(this.menuExit_Click);
            // 
            // menuView
            // 
            this.menuView.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuChangeBg,
            this.menuToggleText});
            this.menuView.Name = "menuView";
            this.menuView.Size = new System.Drawing.Size(39, 20);
            this.menuView.Text = "Вид";
            // 
            // menuChangeBg
            // 
            this.menuChangeBg.Name = "menuChangeBg";
            this.menuChangeBg.Size = new System.Drawing.Size(220, 22);
            this.menuChangeBg.Text = "Изменить фон формы";
            this.menuChangeBg.Click += new System.EventHandler(this.menuChangeBg_Click);
            // 
            // menuToggleText
            // 
            this.menuToggleText.Checked = true;
            this.menuToggleText.CheckOnClick = true;
            this.menuToggleText.CheckState = System.Windows.Forms.CheckState.Checked;
            this.menuToggleText.Name = "menuToggleText";
            this.menuToggleText.Size = new System.Drawing.Size(220, 22);
            this.menuToggleText.Text = "Показать/скрыть надпись";
            this.menuToggleText.Click += new System.EventHandler(this.menuToggleText_Click);
            // 
            // menuText
            // 
            this.menuText.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuSetText,
            this.menuSetFont,
            this.menuSetTextColor});
            this.menuText.Name = "menuText";
            this.menuText.Size = new System.Drawing.Size(49, 20);
            this.menuText.Text = "Текст";
            // 
            // menuSetText
            // 
            this.menuSetText.Name = "menuSetText";
            this.menuSetText.Size = new System.Drawing.Size(180, 22);
            this.menuSetText.Text = "Задать текст...";
            this.menuSetText.Click += new System.EventHandler(this.menuSetText_Click);
            // 
            // menuSetFont
            // 
            this.menuSetFont.Name = "menuSetFont";
            this.menuSetFont.Size = new System.Drawing.Size(180, 22);
            this.menuSetFont.Text = "Шрифт...";
            this.menuSetFont.Click += new System.EventHandler(this.menuSetFont_Click);
            // 
            // menuSetTextColor
            // 
            this.menuSetTextColor.Name = "menuSetTextColor";
            this.menuSetTextColor.Size = new System.Drawing.Size(180, 22);
            this.menuSetTextColor.Text = "Цвет текста...";
            this.menuSetTextColor.Click += new System.EventHandler(this.menuSetTextColor_Click);
            // 
            // menuFilters
            // 
            this.menuFilters.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuGrayFilter});
            this.menuFilters.Name = "menuFilters";
            this.menuFilters.Size = new System.Drawing.Size(62, 20);
            this.menuFilters.Text = "Фильтры";
            // 
            // menuGrayFilter
            // 
            this.menuGrayFilter.Name = "menuGrayFilter";
            this.menuGrayFilter.Size = new System.Drawing.Size(200, 22);
            this.menuGrayFilter.Text = "Серый фильтр (Вариант 4)";
            this.menuGrayFilter.Click += new System.EventHandler(this.menuGrayFilter_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.LightGray;
            this.pictureBox1.ContextMenuStrip = this.contextMenuStrip1;
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Location = new System.Drawing.Point(0, 24);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(800, 576);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Paint += new System.Windows.Forms.PaintEventHandler(this.pictureBox1_Paint);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ctxOpen,
            this.ctxSave,
            this.ctxSeparator,
            this.ctxToggleText,
            this.ctxGrayFilter});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(221, 98);
            // 
            // ctxOpen
            // 
            this.ctxOpen.Name = "ctxOpen";
            this.ctxOpen.Size = new System.Drawing.Size(220, 22);
            this.ctxOpen.Text = "Открыть изображение...";
            this.ctxOpen.Click += new System.EventHandler(this.menuOpen_Click);
            // 
            // ctxSave
            // 
            this.ctxSave.Name = "ctxSave";
            this.ctxSave.Size = new System.Drawing.Size(220, 22);
            this.ctxSave.Text = "Сохранить как...";
            this.ctxSave.Click += new System.EventHandler(this.menuSaveAs_Click);
            // 
            // ctxSeparator
            // 
            this.ctxSeparator.Name = "ctxSeparator";
            this.ctxSeparator.Size = new System.Drawing.Size(217, 6);
            // 
            // ctxToggleText
            // 
            this.ctxToggleText.Name = "ctxToggleText";
            this.ctxToggleText.Size = new System.Drawing.Size(220, 22);
            this.ctxToggleText.Text = "Показать/скрыть надпись";
            this.ctxToggleText.Click += new System.EventHandler(this.menuToggleText_Click);
            // 
            // ctxGrayFilter
            // 
            this.ctxGrayFilter.Name = "ctxGrayFilter";
            this.ctxGrayFilter.Size = new System.Drawing.Size(220, 22);
            this.ctxGrayFilter.Text = "Серый фильтр";
            this.ctxGrayFilter.Click += new System.EventHandler(this.menuGrayFilter_Click);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp|Все файлы|*.*";
            // 
            // saveFileDialog1
            // 
            this.saveFileDialog1.Filter = "PNG|*.png|JPEG|*.jpg|BMP|*.bmp";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 600);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Графический редактор";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuFile;
        private System.Windows.Forms.ToolStripMenuItem menuOpen;
        private System.Windows.Forms.ToolStripMenuItem menuSaveAs;
        private System.Windows.Forms.ToolStripSeparator menuSeparator1;
        private System.Windows.Forms.ToolStripMenuItem menuExit;
        private System.Windows.Forms.ToolStripMenuItem menuView;
        private System.Windows.Forms.ToolStripMenuItem menuChangeBg;
        private System.Windows.Forms.ToolStripMenuItem menuToggleText;
        private System.Windows.Forms.ToolStripMenuItem menuText;
        private System.Windows.Forms.ToolStripMenuItem menuSetText;
        private System.Windows.Forms.ToolStripMenuItem menuSetFont;
        private System.Windows.Forms.ToolStripMenuItem menuSetTextColor;
        private System.Windows.Forms.ToolStripMenuItem menuFilters;
        private System.Windows.Forms.ToolStripMenuItem menuGrayFilter;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem ctxOpen;
        private System.Windows.Forms.ToolStripMenuItem ctxSave;
        private System.Windows.Forms.ToolStripSeparator ctxSeparator;
        private System.Windows.Forms.ToolStripMenuItem ctxToggleText;
        private System.Windows.Forms.ToolStripMenuItem ctxGrayFilter;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.ColorDialog colorDialog1;
        private System.Windows.Forms.FontDialog fontDialog1;
    }
}