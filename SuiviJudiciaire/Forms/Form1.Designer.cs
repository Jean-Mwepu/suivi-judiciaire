namespace SuiviJudiciaire
{
    partial class MainForm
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
            panelHeader = new Panel();
            brsearch = new TextBox();
            txtsuivi = new Label();
            panelSidebar = new Panel();
            Nav = new Panel();
            button8 = new Button();
            button7 = new Button();
            button6 = new Button();
            button5 = new Button();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            flowLayoutPanel1 = new FlowLayoutPanel();
            label9 = new Label();
            Perso = new Panel();
            label11 = new Label();
            label10 = new Label();
            centre = new Panel();
            panelMain = new Panel();
            dataGridView1 = new DataGridView();
            button9 = new Button();
            button10 = new Button();
            button11 = new Button();
            button12 = new Button();
            panelHeader.SuspendLayout();
            panelSidebar.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            Perso.SuspendLayout();
            centre.SuspendLayout();
            panelMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = SystemColors.Control;
            panelHeader.BorderStyle = BorderStyle.FixedSingle;
            panelHeader.Controls.Add(brsearch);
            panelHeader.Controls.Add(txtsuivi);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(917, 57);
            panelHeader.TabIndex = 0;
            // 
            // brsearch
            // 
            brsearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            brsearch.BorderStyle = BorderStyle.FixedSingle;
            brsearch.Location = new Point(722, 14);
            brsearch.Name = "brsearch";
            brsearch.PlaceholderText = "  Recherche...";
            brsearch.Size = new Size(182, 23);
            brsearch.TabIndex = 1;
            // 
            // txtsuivi
            // 
            txtsuivi.AutoSize = true;
            txtsuivi.Font = new Font("Montserrat", 9.749999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtsuivi.Location = new Point(9, 17);
            txtsuivi.Name = "txtsuivi";
            txtsuivi.Size = new Size(264, 20);
            txtsuivi.TabIndex = 0;
            txtsuivi.Text = "Systeme de suivi des dossiers judiciaires";
            // 
            // panelSidebar
            // 
            panelSidebar.BackColor = SystemColors.Control;
            panelSidebar.BorderStyle = BorderStyle.FixedSingle;
            panelSidebar.Controls.Add(Nav);
            panelSidebar.Controls.Add(button8);
            panelSidebar.Controls.Add(button7);
            panelSidebar.Controls.Add(button6);
            panelSidebar.Controls.Add(button5);
            panelSidebar.Controls.Add(button4);
            panelSidebar.Controls.Add(button3);
            panelSidebar.Controls.Add(button2);
            panelSidebar.Controls.Add(button1);
            panelSidebar.Controls.Add(flowLayoutPanel1);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.ForeColor = Color.FromArgb(0, 0, 64);
            panelSidebar.Location = new Point(0, 57);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(220, 434);
            panelSidebar.TabIndex = 1;
            // 
            // Nav
            // 
            Nav.BackColor = Color.FromArgb(0, 0, 64);
            Nav.Location = new Point(213, 58);
            Nav.Name = "Nav";
            Nav.Size = new Size(5, 40);
            Nav.TabIndex = 2;
            // 
            // button8
            // 
            button8.Dock = DockStyle.Bottom;
            button8.FlatAppearance.BorderSize = 0;
            button8.FlatAppearance.CheckedBackColor = Color.FromArgb(0, 0, 64);
            button8.FlatAppearance.MouseDownBackColor = Color.FromArgb(64, 64, 64);
            button8.FlatAppearance.MouseOverBackColor = SystemColors.GradientActiveCaption;
            button8.FlatStyle = FlatStyle.Flat;
            button8.Font = new Font("Montserrat Medium", 9.749999F, FontStyle.Bold);
            button8.ForeColor = Color.Black;
            button8.ImageAlign = ContentAlignment.MiddleLeft;
            button8.Location = new Point(0, 392);
            button8.Name = "button8";
            button8.Padding = new Padding(8, 0, 0, 0);
            button8.Size = new Size(218, 40);
            button8.TabIndex = 8;
            button8.Text = "Deconnexion";
            button8.TextAlign = ContentAlignment.MiddleLeft;
            button8.UseVisualStyleBackColor = true;
            // 
            // button7
            // 
            button7.Dock = DockStyle.Top;
            button7.FlatAppearance.BorderSize = 0;
            button7.FlatAppearance.CheckedBackColor = Color.FromArgb(0, 0, 64);
            button7.FlatAppearance.MouseDownBackColor = Color.FromArgb(64, 64, 64);
            button7.FlatAppearance.MouseOverBackColor = SystemColors.GradientActiveCaption;
            button7.FlatStyle = FlatStyle.Flat;
            button7.Font = new Font("Montserrat Medium", 9.749999F, FontStyle.Bold);
            button7.ForeColor = Color.Black;
            button7.ImageAlign = ContentAlignment.MiddleLeft;
            button7.Location = new Point(0, 298);
            button7.Name = "button7";
            button7.Padding = new Padding(8, 0, 0, 0);
            button7.Size = new Size(218, 40);
            button7.TabIndex = 7;
            button7.Text = "Rapports";
            button7.TextAlign = ContentAlignment.MiddleLeft;
            button7.UseVisualStyleBackColor = true;
            button7.Click += button7_Click;
            // 
            // button6
            // 
            button6.Dock = DockStyle.Top;
            button6.FlatAppearance.BorderSize = 0;
            button6.FlatAppearance.CheckedBackColor = Color.FromArgb(0, 0, 64);
            button6.FlatAppearance.MouseDownBackColor = Color.FromArgb(64, 64, 64);
            button6.FlatAppearance.MouseOverBackColor = SystemColors.GradientActiveCaption;
            button6.FlatStyle = FlatStyle.Flat;
            button6.Font = new Font("Montserrat Medium", 9.749999F, FontStyle.Bold);
            button6.ForeColor = Color.Black;
            button6.ImageAlign = ContentAlignment.MiddleLeft;
            button6.Location = new Point(0, 258);
            button6.Name = "button6";
            button6.Padding = new Padding(8, 0, 0, 0);
            button6.Size = new Size(218, 40);
            button6.TabIndex = 6;
            button6.Text = "Historique";
            button6.TextAlign = ContentAlignment.MiddleLeft;
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // button5
            // 
            button5.Dock = DockStyle.Top;
            button5.FlatAppearance.BorderSize = 0;
            button5.FlatAppearance.CheckedBackColor = Color.FromArgb(0, 0, 64);
            button5.FlatAppearance.MouseDownBackColor = Color.FromArgb(64, 64, 64);
            button5.FlatAppearance.MouseOverBackColor = SystemColors.GradientActiveCaption;
            button5.FlatStyle = FlatStyle.Flat;
            button5.Font = new Font("Montserrat Medium", 9.749999F, FontStyle.Bold);
            button5.ForeColor = Color.Black;
            button5.ImageAlign = ContentAlignment.MiddleLeft;
            button5.Location = new Point(0, 218);
            button5.Name = "button5";
            button5.Padding = new Padding(8, 0, 0, 0);
            button5.Size = new Size(218, 40);
            button5.TabIndex = 5;
            button5.Text = "Actes";
            button5.TextAlign = ContentAlignment.MiddleLeft;
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button4
            // 
            button4.Dock = DockStyle.Top;
            button4.FlatAppearance.BorderSize = 0;
            button4.FlatAppearance.CheckedBackColor = Color.FromArgb(0, 0, 64);
            button4.FlatAppearance.MouseDownBackColor = Color.FromArgb(64, 64, 64);
            button4.FlatAppearance.MouseOverBackColor = SystemColors.GradientActiveCaption;
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("Montserrat Medium", 9.749999F, FontStyle.Bold);
            button4.ForeColor = Color.Black;
            button4.ImageAlign = ContentAlignment.MiddleLeft;
            button4.Location = new Point(0, 178);
            button4.Name = "button4";
            button4.Padding = new Padding(8, 0, 0, 0);
            button4.Size = new Size(218, 40);
            button4.TabIndex = 4;
            button4.Text = "Pièces jointes";
            button4.TextAlign = ContentAlignment.MiddleLeft;
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button3
            // 
            button3.Dock = DockStyle.Top;
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatAppearance.CheckedBackColor = Color.FromArgb(0, 0, 64);
            button3.FlatAppearance.MouseDownBackColor = Color.FromArgb(64, 64, 64);
            button3.FlatAppearance.MouseOverBackColor = SystemColors.GradientActiveCaption;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Montserrat Medium", 9.749999F, FontStyle.Bold);
            button3.ForeColor = Color.Black;
            button3.ImageAlign = ContentAlignment.MiddleLeft;
            button3.Location = new Point(0, 138);
            button3.Name = "button3";
            button3.Padding = new Padding(8, 0, 0, 0);
            button3.Size = new Size(218, 40);
            button3.TabIndex = 3;
            button3.Text = "Dossiers";
            button3.TextAlign = ContentAlignment.MiddleLeft;
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.Dock = DockStyle.Top;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatAppearance.CheckedBackColor = Color.FromArgb(0, 0, 64);
            button2.FlatAppearance.MouseDownBackColor = Color.FromArgb(64, 64, 64);
            button2.FlatAppearance.MouseOverBackColor = SystemColors.GradientActiveCaption;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Montserrat Medium", 9.749999F, FontStyle.Bold);
            button2.ForeColor = Color.Black;
            button2.ImageAlign = ContentAlignment.MiddleLeft;
            button2.Location = new Point(0, 98);
            button2.Name = "button2";
            button2.Padding = new Padding(8, 0, 0, 0);
            button2.Size = new Size(218, 40);
            button2.TabIndex = 2;
            button2.Text = "Utilisateurs";
            button2.TextAlign = ContentAlignment.MiddleLeft;
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.Dock = DockStyle.Top;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatAppearance.CheckedBackColor = Color.FromArgb(0, 0, 64);
            button1.FlatAppearance.MouseDownBackColor = Color.FromArgb(64, 64, 64);
            button1.FlatAppearance.MouseOverBackColor = SystemColors.GradientActiveCaption;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Montserrat Medium", 9.749999F, FontStyle.Bold);
            button1.ForeColor = Color.Black;
            button1.ImageAlign = ContentAlignment.MiddleLeft;
            button1.Location = new Point(0, 58);
            button1.Name = "button1";
            button1.Padding = new Padding(8, 0, 0, 0);
            button1.Size = new Size(218, 40);
            button1.TabIndex = 1;
            button1.Text = "Tableau de bord";
            button1.TextAlign = ContentAlignment.MiddleLeft;
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = Color.FromArgb(224, 224, 224);
            flowLayoutPanel1.Controls.Add(label9);
            flowLayoutPanel1.Controls.Add(Perso);
            flowLayoutPanel1.Dock = DockStyle.Top;
            flowLayoutPanel1.Location = new Point(0, 0);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(218, 58);
            flowLayoutPanel1.TabIndex = 0;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(3, 0);
            label9.Name = "label9";
            label9.Size = new Size(0, 15);
            label9.TabIndex = 0;
            // 
            // Perso
            // 
            Perso.BackColor = Color.FromArgb(224, 224, 224);
            Perso.BorderStyle = BorderStyle.FixedSingle;
            Perso.Controls.Add(label11);
            Perso.Controls.Add(label10);
            Perso.Dock = DockStyle.Top;
            Perso.Location = new Point(9, 3);
            Perso.Name = "Perso";
            Perso.Size = new Size(200, 100);
            Perso.TabIndex = 1;
            // 
            // label11
            // 
            label11.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 9F);
            label11.ForeColor = Color.FromArgb(64, 64, 64);
            label11.Location = new Point(28, 25);
            label11.Name = "label11";
            label11.Size = new Size(115, 15);
            label11.TabIndex = 1;
            label11.Text = "Ministre de la justice";
            // 
            // label10
            // 
            label10.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            label10.AutoSize = true;
            label10.Font = new Font("Montserrat", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = SystemColors.HotTrack;
            label10.Location = new Point(28, 2);
            label10.Name = "label10";
            label10.Size = new Size(140, 25);
            label10.TabIndex = 0;
            label10.Text = "Suivi Judiciaire";
            // 
            // centre
            // 
            centre.Controls.Add(panelMain);
            centre.Dock = DockStyle.Fill;
            centre.Location = new Point(220, 57);
            centre.Name = "centre";
            centre.Size = new Size(697, 434);
            centre.TabIndex = 2;
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.White;
            panelMain.Controls.Add(dataGridView1);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(0, 0);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(697, 434);
            panelMain.TabIndex = 1;
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(697, 434);
            dataGridView1.TabIndex = 3;
            // 
            // button9
            // 
            button9.BackColor = SystemColors.Highlight;
            button9.FlatAppearance.BorderSize = 0;
            button9.FlatStyle = FlatStyle.Flat;
            button9.ForeColor = Color.White;
            button9.Location = new Point(16, 12);
            button9.Name = "button9";
            button9.Size = new Size(128, 29);
            button9.TabIndex = 0;
            button9.Text = "Ajouter un dossier";
            button9.UseVisualStyleBackColor = false;
            // 
            // button10
            // 
            button10.BackColor = SystemColors.Highlight;
            button10.FlatAppearance.BorderSize = 0;
            button10.FlatStyle = FlatStyle.Flat;
            button10.ForeColor = Color.White;
            button10.Location = new Point(152, 12);
            button10.Name = "button10";
            button10.Size = new Size(76, 29);
            button10.TabIndex = 1;
            button10.Text = "Modifier";
            button10.UseVisualStyleBackColor = false;
            // 
            // button11
            // 
            button11.BackColor = SystemColors.Highlight;
            button11.FlatAppearance.BorderSize = 0;
            button11.FlatStyle = FlatStyle.Flat;
            button11.ForeColor = Color.White;
            button11.Location = new Point(234, 12);
            button11.Name = "button11";
            button11.Size = new Size(77, 29);
            button11.TabIndex = 2;
            button11.Text = "Supprimer";
            button11.UseVisualStyleBackColor = false;
            // 
            // button12
            // 
            button12.BackColor = SystemColors.Highlight;
            button12.FlatAppearance.BorderSize = 0;
            button12.FlatStyle = FlatStyle.Flat;
            button12.ForeColor = Color.White;
            button12.Location = new Point(317, 12);
            button12.Name = "button12";
            button12.Size = new Size(77, 29);
            button12.TabIndex = 3;
            button12.Text = "Consulter";
            button12.UseVisualStyleBackColor = false;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(917, 491);
            Controls.Add(centre);
            Controls.Add(panelSidebar);
            Controls.Add(panelHeader);
            Name = "MainForm";
            Text = "Système de suivi des dossiers judiciaires";
            WindowState = FormWindowState.Maximized;
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelSidebar.ResumeLayout(false);
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            Perso.ResumeLayout(false);
            Perso.PerformLayout();
            centre.ResumeLayout(false);
            panelMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Panel panelSidebar;
        private Panel centre;
        private Panel panelMain;
        private Label txtsuivi;
        private TextBox brsearch;
        private Button button4;
        private Button button3;
        private Button button2;
        private Button button1;
        private Button button8;
        private Button button7;
        private Button button6;
        private Button button5;
        private Button button9;
        private Button button12;
        private Button button11;
        private Button button10;
        private DataGridView dataGridView1;
        private Panel panel5;
        private ComboBox comboBox1;
        private FlowLayoutPanel flowLayoutPanel1;
        private Label label9;
        private Panel Perso;
        private Label label11;
        private Label label10;
        private Panel Nav;
    }
}
