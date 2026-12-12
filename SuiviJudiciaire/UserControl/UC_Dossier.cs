
using MySql.Data.MySqlClient;
using SuiviJudiciaire.Data;
using System.Data;

namespace SuiviJudiciaire
{
    public partial class UC_Dossier : UserControl
    {
        private int? selectedDossierId;

        public UC_Dossier()
        {
            InitializeComponent();

            comboBoxDS.Items.Clear();
            comboBoxDS.Items.AddRange(new object[]
            {
                "En cours",
                "Clôturé",
                "Suspendu"
            });

            dataGridViewDS.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewDS.MultiSelect = false;
            dataGridViewDS.ReadOnly = true;
            dataGridViewDS.AllowUserToAddRows = false;
            dataGridViewDS.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            button1.Click += button1_Click;
            button2.Click += button2_Click;
            ModifierDS.Click += ModifierDS_Click;
            SupprimerDS.Click += SupprimerDS_Click;
            dataGridViewDS.CellClick += dataGridViewDS_CellClick;

            ChargerDossiers();
        }

        private void ChargerDossiers()
        {
            try
            {
                using MySqlConnection connection = DatabaseConnection.OpenConnection();

                string requete = @"
                    SELECT id, numero_dossier, objet, date_ouverture, statut, description
                    FROM dossiers
                    ORDER BY date_creation DESC";

                using MySqlDataAdapter adapter = new MySqlDataAdapter(requete, connection);
                DataTable table = new DataTable();
                adapter.Fill(table);

                dataGridViewDS.DataSource = table;

                dataGridViewDS.Columns["id"].Visible = false;
                dataGridViewDS.Columns["numero_dossier"].HeaderText = "Numéro de dossier";
                dataGridViewDS.Columns["objet"].HeaderText = "Objet";
                dataGridViewDS.Columns["date_ouverture"].HeaderText = "Date d'ouverture";
                dataGridViewDS.Columns["statut"].HeaderText = "Statut";
                dataGridViewDS.Columns["description"].HeaderText = "Description";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Impossible de charger les dossiers.\n" + ex.Message,
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private bool ValiderFormulaire()
        {
            if (string.IsNullOrWhiteSpace(NumDossier.Text))
            {
                MessageBox.Show("Veuillez saisir le numéro du dossier.");
                NumDossier.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Veuillez saisir l'objet du dossier.");
                textBox1.Focus();
                return false;
            }

            if (comboBoxDS.SelectedIndex == -1)
            {
                MessageBox.Show("Veuillez sélectionner le statut du dossier.");
                comboBoxDS.Focus();
                return false;
            }

            return true;
        }

        private void button1_Click(object? sender, EventArgs e)
        {
            if (!ValiderFormulaire())
                return;

            try
            {
                using MySqlConnection connection = DatabaseConnection.OpenConnection();

                string requete = @"
                    INSERT INTO dossiers
                    (numero_dossier, objet, date_ouverture, statut, description)
                    VALUES
                    (@numero, @objet, @date, @statut, @description)";

                using MySqlCommand commande = new MySqlCommand(requete, connection);

                commande.Parameters.AddWithValue("@numero", NumDossier.Text.Trim());
                commande.Parameters.AddWithValue("@objet", textBox1.Text.Trim());
                commande.Parameters.AddWithValue("@date", dateTimePicker1.Value.Date);
                commande.Parameters.AddWithValue("@statut", comboBoxDS.Text);
                commande.Parameters.AddWithValue("@description", richTextBox1.Text.Trim());

                commande.ExecuteNonQuery();

                MessageBox.Show("Dossier enregistré avec succès.");

                ViderFormulaire();
                ChargerDossiers();
            }
            catch (MySqlException ex)
            {
                string message = ex.Number == 1062
                    ? "Ce numéro de dossier existe déjà."
                    : "Erreur lors de l'enregistrement : " + ex.Message;

                MessageBox.Show(message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        private void dataGridViewDS_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow ligne = dataGridViewDS.Rows[e.RowIndex];

            selectedDossierId = Convert.ToInt32(ligne.Cells["id"].Value);

            NumDossier.Text = ligne.Cells["numero_dossier"].Value?.ToString();
            textBox1.Text = ligne.Cells["objet"].Value?.ToString();

            dateTimePicker1.Value = Convert.ToDateTime(
                ligne.Cells["date_ouverture"].Value);

            comboBoxDS.Text = ligne.Cells["statut"].Value?.ToString();
            richTextBox1.Text = ligne.Cells["description"].Value?.ToString() ?? "";
        }

        private void ModifierDS_Click(object? sender, EventArgs e)
        {
            if (selectedDossierId == null)
            {
                MessageBox.Show("Veuillez sélectionner un dossier à modifier.");
                return;
            }

            if (!ValiderFormulaire())
                return;

            try
            {
                using MySqlConnection connection = DatabaseConnection.OpenConnection();

                string requete = @"
                    UPDATE dossiers
                    SET numero_dossier = @numero,
                        objet = @objet,
                        date_ouverture = @date,
                        statut = @statut,
                        description = @description
                    WHERE id = @id";

                using MySqlCommand commande = new MySqlCommand(requete, connection);

                commande.Parameters.AddWithValue("@numero", NumDossier.Text.Trim());
                commande.Parameters.AddWithValue("@objet", textBox1.Text.Trim());
                commande.Parameters.AddWithValue("@date", dateTimePicker1.Value.Date);
                commande.Parameters.AddWithValue("@statut", comboBoxDS.Text);
                commande.Parameters.AddWithValue("@description", richTextBox1.Text.Trim());
                commande.Parameters.AddWithValue("@id", selectedDossierId.Value);

                commande.ExecuteNonQuery();

                MessageBox.Show("Dossier modifié avec succès.");

                ViderFormulaire();
                ChargerDossiers();
            }
            catch (MySqlException ex)
            {
                string message = ex.Number == 1062
                    ? "Ce numéro de dossier est déjà utilisé."
                    : "Erreur lors de la modification : " + ex.Message;

                MessageBox.Show(message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        private void SupprimerDS_Click(object? sender, EventArgs e)
        {
            if (selectedDossierId == null)
            {
                MessageBox.Show("Veuillez sélectionner un dossier à supprimer.");
                return;
            }

            DialogResult resultat = MessageBox.Show(
                "Voulez-vous vraiment supprimer ce dossier ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (resultat != DialogResult.Yes)
                return;

            try
            {
                using MySqlConnection connection = DatabaseConnection.OpenConnection();

                string requete = "DELETE FROM dossiers WHERE id = @id";

                using MySqlCommand commande = new MySqlCommand(requete, connection);
                commande.Parameters.AddWithValue("@id", selectedDossierId.Value);

                commande.ExecuteNonQuery();

                MessageBox.Show("Dossier supprimé avec succès.");

                ViderFormulaire();
                ChargerDossiers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la suppression : " + ex.Message);
            }
        }

        private void button2_Click(object? sender, EventArgs e)
        {
            ViderFormulaire();
        }

        private void ViderFormulaire()
        {
            selectedDossierId = null;

            NumDossier.Clear();
            textBox1.Clear();
            richTextBox1.Clear();

            dateTimePicker1.Value = DateTime.Today;
            comboBoxDS.SelectedIndex = -1;

            dataGridViewDS.ClearSelection();
        }
    }
}
