using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace SuiviJudiciaire
{
    public partial class UC_Piece : UserControl
    {
        public UC_Piece()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            txtChemin.Text = openFileDialog1.FileName;
            CheminPC.Text = Path.GetFileName(openFileDialog1.FileName);
        }
    }
}
