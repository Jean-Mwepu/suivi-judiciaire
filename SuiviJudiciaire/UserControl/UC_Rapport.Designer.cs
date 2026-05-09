namespace SuiviJudiciaire
{
    partial class UC_Rapport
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
            label3 = new Label();
            groupBox1 = new GroupBox();
            button1 = new Button();
            label2 = new Label();
            textBox1 = new TextBox();
            label1 = new Label();
            TypeRapportRP = new ComboBox();
            DateDebutRP = new TextBox();
            label7 = new Label();
            dataGridView1 = new DataGridView();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(label3);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(10, 10);
            panel1.Name = "panel1";
            panel1.Size = new Size(911, 56);
            panel1.TabIndex = 0;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Montserrat SemiBold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(20, 12);
            label3.Name = "label3";
            label3.Size = new Size(240, 30);
            label3.TabIndex = 0;
            label3.Text = "Generation de rapports";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(textBox1);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(TypeRapportRP);
            groupBox1.Controls.Add(DateDebutRP);
            groupBox1.Controls.Add(label7);
            groupBox1.Dock = DockStyle.Top;
            groupBox1.Location = new Point(10, 66);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(911, 100);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Parametres du rapport";
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button1.BackColor = SystemColors.Highlight;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Location = new Point(769, 51);
            button1.Name = "button1";
            button1.Size = new Size(124, 28);
            button1.TabIndex = 9;
            button1.Text = "Generer le rapport";
            button1.UseVisualStyleBackColor = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(510, 31);
            label2.Name = "label2";
            label2.Size = new Size(130, 21);
            label2.TabIndex = 8;
            label2.Text = "Periode (Date fin)";
            // 
            // textBox1
            // 
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Location = new Point(510, 56);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "  17/09/2026";
            textBox1.Size = new Size(217, 23);
            textBox1.TabIndex = 7;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(278, 31);
            label1.Name = "label1";
            label1.Size = new Size(152, 21);
            label1.TabIndex = 6;
            label1.Text = "Periode (Date debut)";
            // 
            // TypeRapportRP
            // 
            TypeRapportRP.FormattingEnabled = true;
            TypeRapportRP.Location = new Point(44, 55);
            TypeRapportRP.Name = "TypeRapportRP";
            TypeRapportRP.Size = new Size(217, 23);
            TypeRapportRP.TabIndex = 5;
            // 
            // DateDebutRP
            // 
            DateDebutRP.BorderStyle = BorderStyle.FixedSingle;
            DateDebutRP.Location = new Point(278, 56);
            DateDebutRP.Name = "DateDebutRP";
            DateDebutRP.PlaceholderText = "  10/01/2026";
            DateDebutRP.Size = new Size(217, 23);
            DateDebutRP.TabIndex = 4;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F);
            label7.ForeColor = Color.Black;
            label7.Location = new Point(44, 31);
            label7.Name = "label7";
            label7.Size = new Size(119, 21);
            label7.TabIndex = 3;
            label7.Text = "Type de rapport";
            label7.Click += label7_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(10, 166);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(911, 396);
            dataGridView1.TabIndex = 2;
            // 
            // UC_Rapport
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dataGridView1);
            Controls.Add(groupBox1);
            Controls.Add(panel1);
            Name = "UC_Rapport";
            Padding = new Padding(10);
            Size = new Size(931, 572);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private GroupBox groupBox1;
        private TextBox DateDebutRP;
        private Label label7;
        private Label label2;
        private TextBox textBox1;
        private Label label1;
        private ComboBox TypeRapportRP;
        private Label label3;
        private DataGridView dataGridView1;
        private Button button1;
    }
}
