using Org.BouncyCastle.Tls;

namespace SuiviJudiciaire
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void AfficherUC(UserControl uc, object sender)
        {
            uc.Dock = DockStyle.Fill;
            centre.Controls.Clear();
            centre.Controls.Add(uc);

            //Le petit panel qui defil
            Button btn = (Button)sender;
            Nav.Height = btn.Height;
            Nav.Top = btn.Top;

            //La couleur qui change
            foreach (Control c in panelSidebar.Controls)
            {
                if (c is Button)
                {
                    c.BackColor = Color.Transparent;
                    c.ForeColor = Color.Black;
                }
            }
            btn.BackColor = Color.DodgerBlue;
            btn.ForeColor = Color.White;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            AfficherUC(new UC_Utilisateur(), sender);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            AfficherUC(new UC_Dossier(), sender);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AfficherUC(new UC_TableauDeBord(), sender);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            AfficherUC(new UC_Piece(), sender);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            AfficherUC(new UC_Acte(), sender);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            AfficherUC(new UC_Historique(), sender);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            AfficherUC(new UC_Rapport(), sender);
        }
    }
}
