namespace SuiviJudiciaire
{
    partial class UC_Piece
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            label1 = new Label();
            panel2 = new Panel();
            brsearch = new TextBox();
            SupprimerPJ = new Button();
            TelechargerPJ = new Button();
            AjouterPS = new Button();
            dataGridViewPJ = new DataGridView();
            panelRight = new Panel();
            groupBox1 = new GroupBox();
            CheminPC = new TextBox();
            label3 = new Label();
            button3 = new Button();
            comboBoxSTPC = new ComboBox();
            txtChemin = new Label();
            label2 = new Label();
            porbuttonGD = new Panel();
            button1 = new Button();
            button2 = new Button();
            button15 = new Button();
            button14 = new Button();
            panel6 = new Panel();
            label7 = new Label();
            openFileDialog1 = new OpenFileDialog();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewPJ).BeginInit();
            panelRight.SuspendLayout();
            groupBox1.SuspendLayout();
            porbuttonGD.SuspendLayout();
            panel6.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(929, 50);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Montserrat SemiBold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(24, 11);
            label1.Name = "label1";
            label1.Size = new Size(277, 30);
            label1.TabIndex = 0;
            label1.Text = "Gestions des pieces jointes";
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.Control;
            panel2.Controls.Add(brsearch);
            panel2.Controls.Add(SupprimerPJ);
            panel2.Controls.Add(TelechargerPJ);
            panel2.Controls.Add(AjouterPS);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 50);
            panel2.Name = "panel2";
            panel2.Size = new Size(929, 49);
            panel2.TabIndex = 1;
            // 
            // brsearch
            // 
            brsearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            brsearch.BorderStyle = BorderStyle.FixedSingle;
            brsearch.Location = new Point(721, 13);
            brsearch.Name = "brsearch";
            brsearch.PlaceholderText = "  Recherche...";
            brsearch.Size = new Size(182, 23);
            brsearch.TabIndex = 6;
            // 
            // SupprimerPJ
            // 
            SupprimerPJ.BackColor = Color.FromArgb(224, 224, 224);
            SupprimerPJ.FlatAppearance.BorderSize = 0;
            SupprimerPJ.FlatStyle = FlatStyle.Popup;
            SupprimerPJ.Font = new Font("Montserrat SemiBold", 8.999999F, FontStyle.Bold);
            SupprimerPJ.ForeColor = Color.Black;
            SupprimerPJ.Location = new Point(296, 10);
            SupprimerPJ.Name = "SupprimerPJ";
            SupprimerPJ.Size = new Size(120, 25);
            SupprimerPJ.TabIndex = 5;
            SupprimerPJ.Text = "Supprimer";
            SupprimerPJ.UseVisualStyleBackColor = false;
            // 
            // TelechargerPJ
            // 
            TelechargerPJ.BackColor = Color.FromArgb(224, 224, 224);
            TelechargerPJ.FlatAppearance.BorderSize = 0;
            TelechargerPJ.FlatStyle = FlatStyle.Popup;
            TelechargerPJ.Font = new Font("Montserrat SemiBold", 8.999999F, FontStyle.Bold);
            TelechargerPJ.ForeColor = Color.Black;
            TelechargerPJ.Location = new Point(160, 10);
            TelechargerPJ.Name = "TelechargerPJ";
            TelechargerPJ.Size = new Size(120, 25);
            TelechargerPJ.TabIndex = 4;
            TelechargerPJ.Text = "Telecharger";
            TelechargerPJ.UseVisualStyleBackColor = false;
            // 
            // AjouterPS
            // 
            AjouterPS.BackColor = SystemColors.Highlight;
            AjouterPS.FlatAppearance.BorderSize = 0;
            AjouterPS.FlatStyle = FlatStyle.Flat;
            AjouterPS.Font = new Font("Montserrat SemiBold", 8.999999F, FontStyle.Bold);
            AjouterPS.ForeColor = Color.White;
            AjouterPS.Location = new Point(24, 10);
            AjouterPS.Name = "AjouterPS";
            AjouterPS.Size = new Size(120, 25);
            AjouterPS.TabIndex = 3;
            AjouterPS.Text = "Ajouter";
            AjouterPS.UseVisualStyleBackColor = false;
            // 
            // dataGridViewPJ
            // 
            dataGridViewPJ.BackgroundColor = Color.White;
            dataGridViewPJ.BorderStyle = BorderStyle.None;
            dataGridViewPJ.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewPJ.Dock = DockStyle.Fill;
            dataGridViewPJ.Location = new Point(0, 99);
            dataGridViewPJ.Name = "dataGridViewPJ";
            dataGridViewPJ.Size = new Size(574, 448);
            dataGridViewPJ.TabIndex = 2;
            // 
            // panelRight
            // 
            panelRight.BackColor = Color.WhiteSmoke;
            panelRight.Controls.Add(groupBox1);
            panelRight.Controls.Add(porbuttonGD);
            panelRight.Controls.Add(panel6);
            panelRight.Dock = DockStyle.Right;
            panelRight.Location = new Point(574, 99);
            panelRight.Name = "panelRight";
            panelRight.Size = new Size(355, 448);
            panelRight.TabIndex = 3;
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            groupBox1.Controls.Add(CheminPC);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(button3);
            groupBox1.Controls.Add(comboBoxSTPC);
            groupBox1.Controls.Add(txtChemin);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(18, 63);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(311, 327);
            groupBox1.TabIndex = 15;
            groupBox1.TabStop = false;
            groupBox1.Text = "Formulaire";
            // 
            // CheminPC
            // 
            CheminPC.Location = new Point(49, 246);
            CheminPC.Name = "CheminPC";
            CheminPC.PlaceholderText = "   Nom du fichier";
            CheminPC.Size = new Size(215, 23);
            CheminPC.TabIndex = 17;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top;
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(49, 140);
            label3.Name = "label3";
            label3.Size = new Size(151, 21);
            label3.TabIndex = 16;
            label3.Text = "Choisissez un fichier";
            // 
            // button3
            // 
            button3.Location = new Point(49, 164);
            button3.Name = "button3";
            button3.Size = new Size(215, 25);
            button3.TabIndex = 15;
            button3.Text = "Parcourir";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // comboBoxSTPC
            // 
            comboBoxSTPC.FormattingEnabled = true;
            comboBoxSTPC.Location = new Point(49, 72);
            comboBoxSTPC.Name = "comboBoxSTPC";
            comboBoxSTPC.Size = new Size(217, 23);
            comboBoxSTPC.TabIndex = 14;
            // 
            // txtChemin
            // 
            txtChemin.Anchor = AnchorStyles.Top;
            txtChemin.AutoSize = true;
            txtChemin.Font = new Font("Segoe UI", 12F);
            txtChemin.ForeColor = Color.Black;
            txtChemin.Location = new Point(49, 222);
            txtChemin.Name = "txtChemin";
            txtChemin.Size = new Size(64, 21);
            txtChemin.TabIndex = 5;
            txtChemin.Text = "Chemin";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(49, 48);
            label2.Name = "label2";
            label2.Size = new Size(149, 21);
            label2.TabIndex = 1;
            label2.Text = "Selection du dossier";
            // 
            // porbuttonGD
            // 
            porbuttonGD.BackColor = Color.FromArgb(224, 224, 224);
            porbuttonGD.Controls.Add(button1);
            porbuttonGD.Controls.Add(button2);
            porbuttonGD.Controls.Add(button15);
            porbuttonGD.Controls.Add(button14);
            porbuttonGD.Dock = DockStyle.Bottom;
            porbuttonGD.Location = new Point(0, 396);
            porbuttonGD.Name = "porbuttonGD";
            porbuttonGD.Size = new Size(355, 52);
            porbuttonGD.TabIndex = 9;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button1.BackColor = SystemColors.Highlight;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.ForeColor = Color.White;
            button1.Location = new Point(381, -39);
            button1.Name = "button1";
            button1.Size = new Size(102, 33);
            button1.TabIndex = 4;
            button1.Text = "Enregistrer";
            button1.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button2.BackColor = Color.Transparent;
            button2.FlatAppearance.BorderSize = 0;
            button2.ForeColor = Color.Black;
            button2.Location = new Point(254, -38);
            button2.Name = "button2";
            button2.Size = new Size(106, 33);
            button2.TabIndex = 3;
            button2.Text = "Annuler";
            button2.UseVisualStyleBackColor = false;
            // 
            // button15
            // 
            button15.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button15.BackColor = SystemColors.Highlight;
            button15.FlatAppearance.BorderSize = 0;
            button15.FlatStyle = FlatStyle.Flat;
            button15.ForeColor = Color.White;
            button15.Location = new Point(461, -86);
            button15.Name = "button15";
            button15.Size = new Size(102, 33);
            button15.TabIndex = 2;
            button15.Text = "Enregistrer";
            button15.UseVisualStyleBackColor = false;
            // 
            // button14
            // 
            button14.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button14.BackColor = Color.Transparent;
            button14.FlatAppearance.BorderSize = 0;
            button14.ForeColor = Color.Black;
            button14.Location = new Point(334, -85);
            button14.Name = "button14";
            button14.Size = new Size(106, 33);
            button14.TabIndex = 1;
            button14.Text = "Annuler";
            button14.UseVisualStyleBackColor = false;
            // 
            // panel6
            // 
            panel6.BackColor = Color.FromArgb(224, 224, 224);
            panel6.Controls.Add(label7);
            panel6.Dock = DockStyle.Top;
            panel6.Location = new Point(0, 0);
            panel6.Name = "panel6";
            panel6.Size = new Size(355, 45);
            panel6.TabIndex = 0;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Montserrat SemiBold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(17, 11);
            label7.Name = "label7";
            label7.Size = new Size(66, 25);
            label7.TabIndex = 0;
            label7.Text = "Pieces";
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            openFileDialog1.Filter = "Document PDF | *.pdf | Images |*.jpg;*.png | Tous les fichiers | *.*";
            openFileDialog1.Title = "Selectionner une piece";
            // 
            // UC_Piece
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(dataGridViewPJ);
            Controls.Add(panelRight);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "UC_Piece";
            Size = new Size(929, 547);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewPJ).EndInit();
            panelRight.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            porbuttonGD.ResumeLayout(false);
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Panel panel2;
        private DataGridView dataGridViewPJ;
        private Button SupprimerPJ;
        private Button TelechargerPJ;
        private Button AjouterPS;
        private TextBox brsearch;
        private Panel panelRight;
        private GroupBox groupBox1;
        private DateTimePicker dateTimePicker1;
        private Label txtChemin;
        private TextBox NumDossier;
        private Label label2;
        private Panel porbuttonGD;
        private Button button1;
        private Button button2;
        private Button button15;
        private Button button14;
        private Panel panel6;
        private Label label7;
        private ComboBox comboBoxSTPC;
        private TextBox CheminPC;
        private Label label3;
        private Button button3;
        private OpenFileDialog openFileDialog1;
    }
}
