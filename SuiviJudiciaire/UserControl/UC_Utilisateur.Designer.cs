namespace SuiviJudiciaire
{
    partial class UC_Utilisateur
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
            barsearchUT = new TextBox();
            ModifierUT = new Button();
            brsearch = new TextBox();
            SupprimerUT = new Button();
            AjouterUT = new Button();
            dataGridViewUT = new DataGridView();
            panelRight = new Panel();
            groupBox1 = new GroupBox();
            NomUT = new TextBox();
            PNUT = new TextBox();
            comboBoxRLUT = new ComboBox();
            label7 = new Label();
            StatutUT = new ComboBox();
            MotDePasseUT = new TextBox();
            label3 = new Label();
            EmailUT = new TextBox();
            label2 = new Label();
            label4 = new Label();
            b = new Label();
            a = new Label();
            porbuttonGD = new Panel();
            button1 = new Button();
            button2 = new Button();
            button15 = new Button();
            button14 = new Button();
            panel6 = new Panel();
            label6 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewUT).BeginInit();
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
            panel1.Size = new Size(922, 50);
            panel1.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Montserrat SemiBold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(24, 11);
            label1.Name = "label1";
            label1.Size = new Size(252, 30);
            label1.TabIndex = 0;
            label1.Text = "Gestions des utilisateurs";
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.Control;
            panel2.Controls.Add(barsearchUT);
            panel2.Controls.Add(ModifierUT);
            panel2.Controls.Add(brsearch);
            panel2.Controls.Add(SupprimerUT);
            panel2.Controls.Add(AjouterUT);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 50);
            panel2.Name = "panel2";
            panel2.Size = new Size(922, 49);
            panel2.TabIndex = 2;
            // 
            // barsearchUT
            // 
            barsearchUT.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            barsearchUT.BorderStyle = BorderStyle.FixedSingle;
            barsearchUT.Location = new Point(719, 12);
            barsearchUT.Name = "barsearchUT";
            barsearchUT.PlaceholderText = "  Recherche...";
            barsearchUT.Size = new Size(182, 23);
            barsearchUT.TabIndex = 8;
            // 
            // ModifierUT
            // 
            ModifierUT.BackColor = SystemColors.Highlight;
            ModifierUT.FlatAppearance.BorderSize = 0;
            ModifierUT.FlatStyle = FlatStyle.Flat;
            ModifierUT.Font = new Font("Montserrat SemiBold", 8.999999F, FontStyle.Bold);
            ModifierUT.ForeColor = Color.White;
            ModifierUT.Location = new Point(161, 10);
            ModifierUT.Name = "ModifierUT";
            ModifierUT.Size = new Size(120, 25);
            ModifierUT.TabIndex = 7;
            ModifierUT.Text = "Modifier";
            ModifierUT.UseVisualStyleBackColor = false;
            // 
            // brsearch
            // 
            brsearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            brsearch.BorderStyle = BorderStyle.FixedSingle;
            brsearch.Location = new Point(1443, 13);
            brsearch.Name = "brsearch";
            brsearch.PlaceholderText = "  Recherche...";
            brsearch.Size = new Size(182, 23);
            brsearch.TabIndex = 6;
            // 
            // SupprimerUT
            // 
            SupprimerUT.BackColor = Color.FromArgb(224, 224, 224);
            SupprimerUT.FlatAppearance.BorderSize = 0;
            SupprimerUT.FlatStyle = FlatStyle.Popup;
            SupprimerUT.Font = new Font("Montserrat SemiBold", 8.999999F, FontStyle.Bold);
            SupprimerUT.ForeColor = Color.Black;
            SupprimerUT.Location = new Point(296, 10);
            SupprimerUT.Name = "SupprimerUT";
            SupprimerUT.Size = new Size(120, 25);
            SupprimerUT.TabIndex = 5;
            SupprimerUT.Text = "Supprimer";
            SupprimerUT.UseVisualStyleBackColor = false;
            // 
            // AjouterUT
            // 
            AjouterUT.BackColor = SystemColors.Highlight;
            AjouterUT.FlatAppearance.BorderSize = 0;
            AjouterUT.FlatStyle = FlatStyle.Flat;
            AjouterUT.Font = new Font("Montserrat SemiBold", 8.999999F, FontStyle.Bold);
            AjouterUT.ForeColor = Color.White;
            AjouterUT.Location = new Point(24, 10);
            AjouterUT.Name = "AjouterUT";
            AjouterUT.Size = new Size(120, 25);
            AjouterUT.TabIndex = 3;
            AjouterUT.Text = "Ajouter";
            AjouterUT.UseVisualStyleBackColor = false;
            // 
            // dataGridViewUT
            // 
            dataGridViewUT.BackgroundColor = Color.White;
            dataGridViewUT.BorderStyle = BorderStyle.None;
            dataGridViewUT.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewUT.Dock = DockStyle.Fill;
            dataGridViewUT.Location = new Point(0, 99);
            dataGridViewUT.Name = "dataGridViewUT";
            dataGridViewUT.Size = new Size(419, 468);
            dataGridViewUT.TabIndex = 3;
            // 
            // panelRight
            // 
            panelRight.BackColor = SystemColors.Control;
            panelRight.Controls.Add(groupBox1);
            panelRight.Controls.Add(porbuttonGD);
            panelRight.Controls.Add(panel6);
            panelRight.Dock = DockStyle.Right;
            panelRight.Location = new Point(419, 99);
            panelRight.Name = "panelRight";
            panelRight.Size = new Size(503, 468);
            panelRight.TabIndex = 4;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(NomUT);
            groupBox1.Controls.Add(PNUT);
            groupBox1.Controls.Add(comboBoxRLUT);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(StatutUT);
            groupBox1.Controls.Add(MotDePasseUT);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(EmailUT);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(b);
            groupBox1.Controls.Add(a);
            groupBox1.Location = new Point(17, 59);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(469, 320);
            groupBox1.TabIndex = 21;
            groupBox1.TabStop = false;
            groupBox1.Text = "Formulaire";
            // 
            // NomUT
            // 
            NomUT.Anchor = AnchorStyles.Top;
            NomUT.BorderStyle = BorderStyle.FixedSingle;
            NomUT.Location = new Point(9, 87);
            NomUT.Name = "NomUT";
            NomUT.PlaceholderText = "   Ex: MWEPU";
            NomUT.Size = new Size(217, 23);
            NomUT.TabIndex = 20;
            // 
            // PNUT
            // 
            PNUT.Anchor = AnchorStyles.Top;
            PNUT.BorderStyle = BorderStyle.FixedSingle;
            PNUT.Location = new Point(9, 149);
            PNUT.Name = "PNUT";
            PNUT.PlaceholderText = "    Ex: Jean";
            PNUT.Size = new Size(217, 23);
            PNUT.TabIndex = 19;
            // 
            // comboBoxRLUT
            // 
            comboBoxRLUT.Anchor = AnchorStyles.Top;
            comboBoxRLUT.FormattingEnabled = true;
            comboBoxRLUT.Location = new Point(246, 149);
            comboBoxRLUT.Name = "comboBoxRLUT";
            comboBoxRLUT.Size = new Size(217, 23);
            comboBoxRLUT.TabIndex = 18;
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Top;
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F);
            label7.ForeColor = Color.Black;
            label7.Location = new Point(246, 190);
            label7.Name = "label7";
            label7.Size = new Size(50, 21);
            label7.TabIndex = 17;
            label7.Text = "Statut";
            // 
            // StatutUT
            // 
            StatutUT.Anchor = AnchorStyles.Top;
            StatutUT.FormattingEnabled = true;
            StatutUT.Location = new Point(246, 214);
            StatutUT.Name = "StatutUT";
            StatutUT.Size = new Size(217, 23);
            StatutUT.TabIndex = 16;
            // 
            // MotDePasseUT
            // 
            MotDePasseUT.Anchor = AnchorStyles.Top;
            MotDePasseUT.BorderStyle = BorderStyle.FixedSingle;
            MotDePasseUT.Location = new Point(246, 87);
            MotDePasseUT.Name = "MotDePasseUT";
            MotDePasseUT.PlaceholderText = "    ******";
            MotDePasseUT.Size = new Size(217, 23);
            MotDePasseUT.TabIndex = 15;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top;
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(246, 63);
            label3.Name = "label3";
            label3.Size = new Size(102, 21);
            label3.TabIndex = 14;
            label3.Text = "Mot de passe";
            // 
            // EmailUT
            // 
            EmailUT.Anchor = AnchorStyles.Top;
            EmailUT.BorderStyle = BorderStyle.FixedSingle;
            EmailUT.Location = new Point(9, 214);
            EmailUT.Name = "EmailUT";
            EmailUT.PlaceholderText = "  jeanmwepu765@gmail.com";
            EmailUT.Size = new Size(217, 23);
            EmailUT.TabIndex = 12;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(246, 125);
            label2.Name = "label2";
            label2.Size = new Size(41, 21);
            label2.TabIndex = 11;
            label2.Text = "Role";
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top;
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.ForeColor = Color.Black;
            label4.Location = new Point(9, 190);
            label4.Name = "label4";
            label4.Size = new Size(48, 21);
            label4.TabIndex = 5;
            label4.Text = "Email";
            // 
            // b
            // 
            b.Anchor = AnchorStyles.Top;
            b.AutoSize = true;
            b.Font = new Font("Segoe UI", 12F);
            b.ForeColor = Color.Black;
            b.Location = new Point(9, 125);
            b.Name = "b";
            b.Size = new Size(69, 21);
            b.TabIndex = 3;
            b.Text = "Prenom ";
            // 
            // a
            // 
            a.Anchor = AnchorStyles.Top;
            a.AutoSize = true;
            a.Font = new Font("Segoe UI", 12F);
            a.ForeColor = Color.Black;
            a.Location = new Point(9, 63);
            a.Name = "a";
            a.Size = new Size(45, 21);
            a.TabIndex = 1;
            a.Text = "Nom";
            // 
            // porbuttonGD
            // 
            porbuttonGD.BackColor = Color.FromArgb(224, 224, 224);
            porbuttonGD.Controls.Add(button1);
            porbuttonGD.Controls.Add(button2);
            porbuttonGD.Controls.Add(button15);
            porbuttonGD.Controls.Add(button14);
            porbuttonGD.Dock = DockStyle.Bottom;
            porbuttonGD.Location = new Point(0, 416);
            porbuttonGD.Name = "porbuttonGD";
            porbuttonGD.Size = new Size(503, 52);
            porbuttonGD.TabIndex = 9;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button1.BackColor = SystemColors.Highlight;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.ForeColor = Color.White;
            button1.Location = new Point(455, -39);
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
            button2.Location = new Point(328, -38);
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
            button15.Location = new Point(535, -86);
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
            button14.Location = new Point(408, -85);
            button14.Name = "button14";
            button14.Size = new Size(106, 33);
            button14.TabIndex = 1;
            button14.Text = "Annuler";
            button14.UseVisualStyleBackColor = false;
            // 
            // panel6
            // 
            panel6.BackColor = Color.FromArgb(224, 224, 224);
            panel6.Controls.Add(label6);
            panel6.Dock = DockStyle.Top;
            panel6.Location = new Point(0, 0);
            panel6.Name = "panel6";
            panel6.Size = new Size(503, 45);
            panel6.TabIndex = 0;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Montserrat SemiBold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(17, 11);
            label6.Name = "label6";
            label6.Size = new Size(108, 25);
            label6.TabIndex = 0;
            label6.Text = "Utilisateurs";
            // 
            // UC_Utilisateur
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dataGridViewUT);
            Controls.Add(panelRight);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "UC_Utilisateur";
            Size = new Size(922, 567);
            Load += UC_Utilisateur_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewUT).EndInit();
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
        private TextBox brsearch;
        private Button SupprimerUT;
        private Button AjouterUT;
        private Button ModifierUT;
        private TextBox barsearchUT;
        private DataGridView dataGridViewUT;
        private Panel panelRight;
        private ComboBox comboBoxDS;
        private Panel porbuttonGD;
        private Button button1;
        private Button button2;
        private Button button15;
        private Button button14;
        private Label label4;
        private TextBox DateOuverture;
        private Label PrenomUT;
        private TextBox NumDossier;
        private Label a;
        private Panel panel6;
        private Label label6;
        private Label label7;
        private ComboBox StatutUT;
        private TextBox MotDePasseUT;
        private Label label3;
        private TextBox EmailUT;
        private Label label2;
        private Label b;
        private TextBox NomUT;
        private TextBox PNUT;
        private ComboBox comboBoxRLUT;
        private GroupBox groupBox1;
    }
}
