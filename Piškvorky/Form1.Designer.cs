namespace Piškvorky
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            pnlHra = new Panel();
            pnlHraGrid = new Panel();
            tblGrid = new TableLayoutPanel();
            pnlHraTop = new Panel();
            btnZpet = new Button();
            pnlMenuBox = new Panel();
            lblHerniRezim = new Label();
            lblVelikost = new Label();
            nudVelikost = new NumericUpDown();
            cmbHerniRezim = new ComboBox();
            btnSpustitHru = new Button();
            pnlNastaveni = new Panel();
            pnlHra.SuspendLayout();
            pnlHraGrid.SuspendLayout();
            pnlHraTop.SuspendLayout();
            pnlMenuBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudVelikost).BeginInit();
            pnlNastaveni.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHra
            // 
            pnlHra.Controls.Add(pnlHraGrid);
            pnlHra.Controls.Add(pnlHraTop);
            pnlHra.Dock = DockStyle.Fill;
            pnlHra.Location = new Point(0, 0);
            pnlHra.Name = "pnlHra";
            pnlHra.Size = new Size(884, 861);
            pnlHra.TabIndex = 7;
            pnlHra.Visible = false;
            // 
            // pnlHraGrid
            // 
            pnlHraGrid.Controls.Add(tblGrid);
            pnlHraGrid.Dock = DockStyle.Fill;
            pnlHraGrid.Location = new Point(0, 50);
            pnlHraGrid.Name = "pnlHraGrid";
            pnlHraGrid.Size = new Size(884, 811);
            pnlHraGrid.TabIndex = 13;
            // 
            // tblGrid
            // 
            tblGrid.ColumnCount = 2;
            tblGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblGrid.Dock = DockStyle.Fill;
            tblGrid.Location = new Point(0, 0);
            tblGrid.Margin = new Padding(0);
            tblGrid.Name = "tblGrid";
            tblGrid.RowCount = 2;
            tblGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblGrid.Size = new Size(884, 811);
            tblGrid.TabIndex = 0;
            // 
            // pnlHraTop
            // 
            pnlHraTop.Controls.Add(btnZpet);
            pnlHraTop.Dock = DockStyle.Top;
            pnlHraTop.Location = new Point(0, 0);
            pnlHraTop.Name = "pnlHraTop";
            pnlHraTop.Size = new Size(884, 50);
            pnlHraTop.TabIndex = 13;
            // 
            // btnZpet
            // 
            btnZpet.Dock = DockStyle.Fill;
            btnZpet.Location = new Point(0, 0);
            btnZpet.Margin = new Padding(0);
            btnZpet.Name = "btnZpet";
            btnZpet.Size = new Size(884, 50);
            btnZpet.TabIndex = 11;
            btnZpet.Text = "Zpět do nastavení";
            btnZpet.UseVisualStyleBackColor = true;
            btnZpet.Click += btnZpet_Click;
            // 
            // pnlMenuBox
            // 
            pnlMenuBox.BackColor = Color.Moccasin;
            pnlMenuBox.BackgroundImageLayout = ImageLayout.None;
            pnlMenuBox.BorderStyle = BorderStyle.FixedSingle;
            pnlMenuBox.Controls.Add(lblHerniRezim);
            pnlMenuBox.Controls.Add(lblVelikost);
            pnlMenuBox.Controls.Add(nudVelikost);
            pnlMenuBox.Controls.Add(cmbHerniRezim);
            pnlMenuBox.Controls.Add(btnSpustitHru);
            pnlMenuBox.Location = new Point(364, 333);
            pnlMenuBox.Name = "pnlMenuBox";
            pnlMenuBox.Size = new Size(157, 194);
            pnlMenuBox.TabIndex = 12;
            // 
            // lblHerniRezim
            // 
            lblHerniRezim.AutoSize = true;
            lblHerniRezim.BackColor = Color.Moccasin;
            lblHerniRezim.FlatStyle = FlatStyle.Popup;
            lblHerniRezim.Location = new Point(18, 24);
            lblHerniRezim.Name = "lblHerniRezim";
            lblHerniRezim.Size = new Size(68, 15);
            lblHerniRezim.TabIndex = 10;
            lblHerniRezim.Text = "Herní režim";
            // 
            // lblVelikost
            // 
            lblVelikost.AutoSize = true;
            lblVelikost.BackColor = Color.Moccasin;
            lblVelikost.FlatStyle = FlatStyle.Popup;
            lblVelikost.Location = new Point(18, 79);
            lblVelikost.Name = "lblVelikost";
            lblVelikost.Size = new Size(118, 15);
            lblVelikost.TabIndex = 8;
            lblVelikost.Text = "Velikost hrací plochy:";
            // 
            // nudVelikost
            // 
            nudVelikost.BackColor = Color.White;
            nudVelikost.Location = new Point(18, 97);
            nudVelikost.Maximum = new decimal(new int[] { 25, 0, 0, 0 });
            nudVelikost.Minimum = new decimal(new int[] { 3, 0, 0, 0 });
            nudVelikost.Name = "nudVelikost";
            nudVelikost.Size = new Size(120, 23);
            nudVelikost.TabIndex = 9;
            nudVelikost.Value = new decimal(new int[] { 3, 0, 0, 0 });
            nudVelikost.ValueChanged += nudVelikost_ValueChanged;
            // 
            // cmbHerniRezim
            // 
            cmbHerniRezim.BackColor = Color.White;
            cmbHerniRezim.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHerniRezim.FormattingEnabled = true;
            cmbHerniRezim.ItemHeight = 15;
            cmbHerniRezim.Location = new Point(18, 42);
            cmbHerniRezim.Name = "cmbHerniRezim";
            cmbHerniRezim.Size = new Size(121, 23);
            cmbHerniRezim.TabIndex = 6;
            cmbHerniRezim.SelectedIndexChanged += cmbHerniRezim_SelectedIndexChanged;
            // 
            // btnSpustitHru
            // 
            btnSpustitHru.BackColor = Color.White;
            btnSpustitHru.Location = new Point(16, 135);
            btnSpustitHru.Name = "btnSpustitHru";
            btnSpustitHru.Size = new Size(120, 23);
            btnSpustitHru.TabIndex = 7;
            btnSpustitHru.Text = "Spustit Hru";
            btnSpustitHru.UseVisualStyleBackColor = false;
            btnSpustitHru.Click += btnSpustitHru_Click;
            // 
            // pnlNastaveni
            // 
            pnlNastaveni.BackgroundImage = (Image)resources.GetObject("pnlNastaveni.BackgroundImage");
            pnlNastaveni.Controls.Add(pnlMenuBox);
            pnlNastaveni.Dock = DockStyle.Fill;
            pnlNastaveni.Location = new Point(0, 0);
            pnlNastaveni.Name = "pnlNastaveni";
            pnlNastaveni.Size = new Size(884, 861);
            pnlNastaveni.TabIndex = 5;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 861);
            Controls.Add(pnlNastaveni);
            Controls.Add(pnlHra);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Piškvorky";
            Load += Form1_Load;
            pnlHra.ResumeLayout(false);
            pnlHraGrid.ResumeLayout(false);
            pnlHraTop.ResumeLayout(false);
            pnlMenuBox.ResumeLayout(false);
            pnlMenuBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudVelikost).EndInit();
            pnlNastaveni.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Panel pnlHra;
        private TableLayoutPanel tblGrid;
        private Button btnZpet;
        private Panel pnlMenuBox;
        private Label lblHerniRezim;
        private Label lblVelikost;
        private NumericUpDown nudVelikost;
        private ComboBox cmbHerniRezim;
        private Button btnSpustitHru;
        private Panel pnlNastaveni;
        private Panel pnlHraTop;
        private Panel pnlHraGrid;
    }
}
