using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace GestionFacturation
{
    public partial class FPrestation : Form
    {
        public FPrestation()
        {
            InitializeComponent();
            LoadPrestations();
            CountPrestations();
        }

        public void LoadPrestations()
        {
            using (MySqlConnection connection = new MySqlConnection("server=localhost;database=gestionfacture;user=root;password=;"))
            {
                string query = "SELECT id_prestation, description, prix_unitaire FROM prestation";
                MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);

                gridPrestation.DataSource = dataTable; // Lier les données au DataGridView
            }
        }

        private void CountPrestations()
        {
            using (MySqlConnection connection = new MySqlConnection("server=localhost;database=gestionfacture;user=root;password=;"))
            {
                string query = "SELECT COUNT(*) FROM prestation";
                MySqlCommand command = new MySqlCommand(query, connection);

                connection.Open();
                int totalPrestations = Convert.ToInt32(command.ExecuteScalar()); // Récupérer le nombre total de prestations

                lblTotPrestations.Text = $"{totalPrestations}"; // Mettre à jour le label
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            FEprestation mainForm = new FEprestation();
            mainForm.DataSavedPresta += LoadPrestations;
            mainForm.DataSavedPresta += CountPrestations;
            mainForm.Show();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (gridPrestation.SelectedRows.Count > 0)
            {
                var selectedRow = gridPrestation.SelectedRows[0];
                int id = Convert.ToInt32(selectedRow.Cells["id_prestation"].Value);
                string description = selectedRow.Cells["description"].Value.ToString();
                decimal prix = Convert.ToDecimal(selectedRow.Cells["prix_unitaire"].Value);

                FEprestation editForm = new FEprestation(id, description, prix);
                editForm.DataSavedPresta += LoadPrestations;
                editForm.DataSavedPresta += CountPrestations;
                editForm.Show();
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner une prestation à modifier.", "Avertissement", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (gridPrestation.SelectedRows.Count > 0)
            {
                var selectedRow = gridPrestation.SelectedRows[0];
                int id = Convert.ToInt32(selectedRow.Cells["id_prestation"].Value);

                if (MessageBox.Show("Êtes-vous sûr de vouloir supprimer cette prestation ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    DeletePrestation(id);
                }
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner une prestation à supprimer.", "Avertissement", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void DeletePrestation(int id)
        {
            using (MySqlConnection connection = new MySqlConnection("server=localhost;database=gestionfacture;user=root;password=;"))
            {
                string query = "DELETE FROM prestation WHERE id_prestation = @id";
                MySqlCommand command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@id", id);

                connection.Open();
                command.ExecuteNonQuery();
                MessageBox.Show("Prestation supprimée avec succès.");
                LoadPrestations();
                CountPrestations();
            }
        }
    }
}
