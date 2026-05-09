namespace SuiviJudiciaire
{
    partial class UC_Acte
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
            ActualiserAC = new Button();
            label1 = new Label();
            panel2 = new Panel();
            comboBoxPS = new ComboBox();
            label3 = new Label();
            dateAC = new TextBox();
            label2 = new Label();
            panel3 = new Panel();
            ValiderAC = new Button();
            AnnulerAC = new Button();
            panelRight = new Panel();
            StatutAC = new ComboBox();
            ContenuAC = new TextBox();
            label5 = new Label();
            label4 = new Label();
            DateOuverture = new TextBox();
            label6 = new Label();
            NumDossier = new TextBox();
            label7 = new Label();
            panel6 = new Panel();
            label8 = new Label();
            dataGridViewAC = new DataGridView();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panelRight.SuspendLayout();
            panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAC).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(ActualiserAC);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(929, 49);
            panel1.TabIndex = 0;
            // 
            // ActualiserAC
            // 
            ActualiserAC.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            ActualiserAC.Location = new Point(763, 11);
            ActualiserAC.Name = "ActualiserAC";
            ActualiserAC.Size = new Size(138, 30);
            ActualiserAC.TabIndex = 1;
            ActualiserAC.Text = "Actualiser";
            ActualiserAC.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Montserrat SemiBold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(28, 11);
            label1.Name = "label1";
            label1.Size = new Size(196, 30);
            label1.TabIndex = 0;
            label1.Text = "Gestions des actes";
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.Control;
            panel2.Controls.Add(comboBoxPS);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(dateAC);
            panel2.Controls.Add(label2);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 49);
            panel2.Name = "panel2";
            panel2.Size = new Size(929, 55);
            panel2.TabIndex = 1;
            // 
            // comboBoxPS
            // 
            comboBoxPS.FormattingEnabled = true;
            comboBoxPS.Location = new Point(145, 18);
            comboBoxPS.Name = "comboBoxPS";
            comboBoxPS.Size = new Size(191, 23);
            comboBoxPS.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Montserrat Medium", 11.25F, FontStyle.Bold);
            label3.Location = new Point(357, 17);
            label3.Name = "label3";
            label3.Size = new Size(118, 24);
            label3.TabIndex = 3;
            label3.Text = "Date de debut";
            // 
            // dateAC
            // 
            dateAC.Location = new Point(481, 17);
            dateAC.Name = "dateAC";
            dateAC.PlaceholderText = "   jj/mm/aaaa";
            dateAC.Size = new Size(191, 23);
            dateAC.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Montserrat Medium", 11.25F, FontStyle.Bold);
            label2.Location = new Point(28, 17);
            label2.Name = "label2";
            label2.Size = new Size(121, 24);
            label2.TabIndex = 0;
            label2.Text = "Filtrer par type";
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.Controls.Add(ValiderAC);
            panel3.Controls.Add(AnnulerAC);
            panel3.Dock = DockStyle.Bottom;
            panel3.Location = new Point(0, 612);
            panel3.Name = "panel3";
            panel3.Size = new Size(929, 62);
            panel3.TabIndex = 2;
            // 
            // ValiderAC
            // 
            ValiderAC.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            ValiderAC.BackColor = SystemColors.Highlight;
            ValiderAC.FlatStyle = FlatStyle.Flat;
            ValiderAC.Font = new Font("Montserrat SemiBold", 9.749999F, FontStyle.Bold);
            ValiderAC.ForeColor = Color.White;
            ValiderAC.Location = new Point(786, 17);
            ValiderAC.Name = "ValiderAC";
            ValiderAC.Size = new Size(130, 31);
            ValiderAC.TabIndex = 1;
            ValiderAC.Text = "Valider";
            ValiderAC.UseVisualStyleBackColor = false;
            // 
            // AnnulerAC
            // 
            AnnulerAC.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            AnnulerAC.Font = new Font("Montserrat SemiBold", 9.749999F, FontStyle.Bold);
            AnnulerAC.Location = new Point(650, 17);
            AnnulerAC.Name = "AnnulerAC";
            AnnulerAC.Size = new Size(130, 31);
            AnnulerAC.TabIndex = 0;
            AnnulerAC.Text = "Annuler";
            AnnulerAC.UseVisualStyleBackColor = true;
            // 
            // panelRight
            // 
            panelRight.BackColor = Color.WhiteSmoke;
            panelRight.Controls.Add(StatutAC);
            panelRight.Controls.Add(ContenuAC);
            panelRight.Controls.Add(label5);
            panelRight.Controls.Add(label4);
            panelRight.Controls.Add(DateOuverture);
            panelRight.Controls.Add(label6);
            panelRight.Controls.Add(NumDossier);
            panelRight.Controls.Add(label7);
            panelRight.Controls.Add(panel6);
            panelRight.Dock = DockStyle.Right;
            panelRight.Location = new Point(648, 104);
            panelRight.Name = "panelRight";
            panelRight.Size = new Size(281, 508);
            panelRight.TabIndex = 3;
            // 
            // StatutAC
            // 
            StatutAC.FormattingEnabled = true;
            StatutAC.Location = new Point(38, 233);
            StatutAC.Name = "StatutAC";
            StatutAC.Size = new Size(217, 23);
            StatutAC.TabIndex = 10;
            // 
            // ContenuAC
            // 
            ContenuAC.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            ContenuAC.Location = new Point(39, 303);
            ContenuAC.Multiline = true;
            ContenuAC.Name = "ContenuAC";
            ContenuAC.PlaceholderText = "  Entrez une description complete du dossier";
            ContenuAC.Size = new Size(217, 199);
            ContenuAC.TabIndex = 8;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Top;
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F);
            label5.ForeColor = Color.Black;
            label5.Location = new Point(39, 279);
            label5.Name = "label5";
            label5.Size = new Size(69, 21);
            label5.TabIndex = 7;
            label5.Text = "Contenu";
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top;
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.ForeColor = Color.Black;
            label4.Location = new Point(39, 209);
            label4.Name = "label4";
            label4.Size = new Size(50, 21);
            label4.TabIndex = 5;
            label4.Text = "Statut";
            // 
            // DateOuverture
            // 
            DateOuverture.Anchor = AnchorStyles.Top;
            DateOuverture.BorderStyle = BorderStyle.FixedSingle;
            DateOuverture.Location = new Point(39, 168);
            DateOuverture.Name = "DateOuverture";
            DateOuverture.PlaceholderText = "     10/05/2026";
            DateOuverture.Size = new Size(217, 23);
            DateOuverture.TabIndex = 4;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top;
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F);
            label6.ForeColor = Color.Black;
            label6.Location = new Point(39, 144);
            label6.Name = "label6";
            label6.Size = new Size(127, 21);
            label6.TabIndex = 3;
            label6.Text = "Date d'ouverture";
            // 
            // NumDossier
            // 
            NumDossier.Anchor = AnchorStyles.Top;
            NumDossier.BorderStyle = BorderStyle.FixedSingle;
            NumDossier.Location = new Point(39, 106);
            NumDossier.Name = "NumDossier";
            NumDossier.PlaceholderText = "   Ex: Ordonnance...";
            NumDossier.Size = new Size(217, 23);
            NumDossier.TabIndex = 2;
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Top;
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F);
            label7.ForeColor = Color.Black;
            label7.Location = new Point(39, 82);
            label7.Name = "label7";
            label7.Size = new Size(42, 21);
            label7.TabIndex = 1;
            label7.Text = "Type";
            // 
            // panel6
            // 
            panel6.BackColor = Color.FromArgb(224, 224, 224);
            panel6.Controls.Add(label8);
            panel6.Dock = DockStyle.Top;
            panel6.Location = new Point(0, 0);
            panel6.Name = "panel6";
            panel6.Size = new Size(281, 58);
            panel6.TabIndex = 0;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Montserrat SemiBold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(17, 18);
            label8.Name = "label8";
            label8.Size = new Size(58, 25);
            label8.TabIndex = 0;
            label8.Text = "Actes";
            // 
            // dataGridViewAC
            // 
            dataGridViewAC.BackgroundColor = Color.White;
            dataGridViewAC.BorderStyle = BorderStyle.None;
            dataGridViewAC.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewAC.Dock = DockStyle.Fill;
            dataGridViewAC.Location = new Point(0, 104);
            dataGridViewAC.Name = "dataGridViewAC";
            dataGridViewAC.Size = new Size(648, 508);
            dataGridViewAC.TabIndex = 4;
            // 
            // UC_Acte
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dataGridViewAC);
            Controls.Add(panelRight);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "UC_Acte";
            Size = new Size(929, 674);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panelRight.ResumeLayout(false);
            panelRight.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAC).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button ActualiserAC;
        private Label label1;
        private Panel panel2;
        private Panel panel3;
        private Label label3;
        private ComboBox comboBox1;
        private TextBox dateAC;
        private Label label2;
        private Button ValiderAC;
        private Button AnnulerAC;
        private ComboBox comboBoxPS;
        private Panel panelRight;
        private TextBox ContenuAC;
        private Label label5;
        private Label label4;
        private TextBox DateOuverture;
        private Label label6;
        private TextBox NumDossier;
        private Label label7;
        private Panel panel6;
        private Label label8;
        private ComboBox StatutAC;
        private DataGridView dataGridViewAC;
    }
}
