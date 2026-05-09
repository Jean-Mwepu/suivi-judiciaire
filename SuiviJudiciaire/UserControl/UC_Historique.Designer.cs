namespace SuiviJudiciaire
{
    partial class UC_Historique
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
            label2 = new Label();
            label1 = new Label();
            dataGridView1 = new DataGridView();
            ExporterHS = new Button();
            ActualiserHS = new Button();
            dateTimePickerFl = new DateTimePicker();
            label3 = new Label();
            label4 = new Label();
            comboBoxHS = new ComboBox();
            groupBox1 = new GroupBox();
            panel2 = new Panel();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.Control;
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1105, 88);
            panel1.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F);
            label2.Location = new Point(22, 41);
            label2.Name = "label2";
            label2.Size = new Size(325, 15);
            label2.TabIndex = 1;
            label2.Text = "Journal complet des modifications et consultations systeme.";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Montserrat", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(22, 16);
            label1.Name = "label1";
            label1.Size = new Size(178, 30);
            label1.TabIndex = 0;
            label1.Text = "Suivi des actions";
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(0, 88);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(1105, 360);
            dataGridView1.TabIndex = 1;
            // 
            // ExporterHS
            // 
            ExporterHS.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            ExporterHS.BackColor = SystemColors.Highlight;
            ExporterHS.FlatStyle = FlatStyle.Flat;
            ExporterHS.Font = new Font("Montserrat SemiBold", 8.999999F, FontStyle.Bold);
            ExporterHS.ForeColor = Color.White;
            ExporterHS.Location = new Point(219, 34);
            ExporterHS.Name = "ExporterHS";
            ExporterHS.Size = new Size(106, 28);
            ExporterHS.TabIndex = 2;
            ExporterHS.Text = "Exporter";
            ExporterHS.UseVisualStyleBackColor = false;
            // 
            // ActualiserHS
            // 
            ActualiserHS.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            ActualiserHS.FlatStyle = FlatStyle.Flat;
            ActualiserHS.Font = new Font("Montserrat SemiBold", 8.999999F, FontStyle.Bold);
            ActualiserHS.Location = new Point(97, 34);
            ActualiserHS.Name = "ActualiserHS";
            ActualiserHS.Size = new Size(106, 28);
            ActualiserHS.TabIndex = 3;
            ActualiserHS.Text = "Actualiser";
            ActualiserHS.UseVisualStyleBackColor = true;
            // 
            // dateTimePickerFl
            // 
            dateTimePickerFl.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            dateTimePickerFl.Location = new Point(873, 34);
            dateTimePickerFl.Name = "dateTimePickerFl";
            dateTimePickerFl.Size = new Size(200, 23);
            dateTimePickerFl.TabIndex = 4;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F);
            label3.Location = new Point(784, 40);
            label3.Name = "label3";
            label3.Size = new Size(83, 15);
            label3.TabIndex = 6;
            label3.Text = "Filtrer par date";
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F);
            label4.Location = new Point(430, 39);
            label4.Name = "label4";
            label4.Size = new Size(113, 15);
            label4.TabIndex = 7;
            label4.Text = "Filtrer par Utilisateur";
            // 
            // comboBoxHS
            // 
            comboBoxHS.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            comboBoxHS.FormattingEnabled = true;
            comboBoxHS.Location = new Point(549, 34);
            comboBoxHS.Name = "comboBoxHS";
            comboBoxHS.Size = new Size(200, 23);
            comboBoxHS.TabIndex = 8;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = SystemColors.Control;
            groupBox1.Controls.Add(comboBoxHS);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(dateTimePickerFl);
            groupBox1.Controls.Add(ActualiserHS);
            groupBox1.Controls.Add(ExporterHS);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.Location = new Point(8, 8);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1089, 84);
            groupBox1.TabIndex = 9;
            groupBox1.TabStop = false;
            groupBox1.Text = "Parametres";
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(groupBox1);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 448);
            panel2.Name = "panel2";
            panel2.Padding = new Padding(8);
            panel2.Size = new Size(1105, 100);
            panel2.TabIndex = 2;
            // 
            // UC_Historique
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dataGridView1);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "UC_Historique";
            Size = new Size(1105, 548);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            panel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label2;
        private Label label1;
        private DataGridView dataGridView1;
        private ComboBox comboBox1;
        private Button ExporterHS;
        private Button ActualiserHS;
        private DateTimePicker dateTimePickerFl;
        private Label label3;
        private Label label4;
        private ComboBox comboBoxHS;
        private GroupBox groupBox1;
        private Panel panel2;
    }
}
