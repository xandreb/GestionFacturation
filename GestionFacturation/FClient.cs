using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
namespace GestionFacturation
{
    public partial class FClient : Form
    {
        public FClient()
        {
            InitializeComponent();
        }
        private void LoadClients()
        {
            using (MySqlConnection connection = new MySqlConnection("server=localhost;database=gestionfacture;user=root;password=;"))
            {
                string query = "SELECT * FROM client";
                MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);

                // Assurez-vous de vider le DataGridView avant de le remplir
                gridClient.DataSource = null;
                gridClient.DataSource = dataTable;
            }

        }
        private void CountClients()
        {
            using (MySqlConnection connection = new MySqlConnection("server=localhost;database=gestionfacture;user=root;password=;"))
            {
                string query = "SELECT COUNT(*) FROM client";
                MySqlCommand command = new MySqlCommand(query, connection);

                connection.Open();
                int totalClients = Convert.ToInt32(command.ExecuteScalar()); // Récupérer le nombre total de clients

                lblTotClient.Text = $"{totalClients}"; // Mettre à jour le label
            }
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            FEclient mainFrom = new FEclient();
            mainFrom.DataSaved += LoadClients;
            mainFrom.DataSaved += CountClients;
            mainFrom.Show();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (gridClient.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(gridClient.SelectedRows[0].Cells["id_client"].Value);
                string nom = gridClient.SelectedRows[0].Cells["nom"].Value.ToString();
                string adresse = gridClient.SelectedRows[0].Cells["adresse"].Value.ToString();
                string telephone = gridClient.SelectedRows[0].Cells["telephone"].Value.ToString();
                string email = gridClient.SelectedRows[0].Cells["email"].Value.ToString();
                string statut = gridClient.SelectedRows[0].Cells["statut"].Value.ToString();

                FEclient form = new FEclient(id, nom, adresse, telephone, email, statut);
                form.ShowDialog();
                LoadClients(); // Rechargez les clients après la mise à jour
                CountClients();
            }
        }

        private void FClient_Load(object sender, EventArgs e)
        {
            LoadClients();
            CountClients();
        }

        private void btnSuppr_Click(object sender, EventArgs e)
        {
            // Vérifiez si une ligne est sélectionnée
            if (gridClient.SelectedRows.Count > 0)
            {
                // Récupérer l'ID du client sélectionné
                int selectedRowIndex = gridClient.SelectedRows[0].Index;
                int clientId = Convert.ToInt32(gridClient.Rows[selectedRowIndex].Cells["id_client"].Value); // Assurez-vous que "idCl" correspond au nom de la colonne

                // Demander une confirmation à l'utilisateur
                DialogResult dialogResult = MessageBox.Show("Êtes-vous sûr de vouloir supprimer ce client ?", "Confirmation de suppression", MessageBoxButtons.YesNo);
                if (dialogResult == DialogResult.Yes)
                {
                    using (MySqlConnection connection = new MySqlConnection("server=localhost;database=gestionfacture;user=root;password=;"))
                    {
                        string query = "DELETE FROM client WHERE id_client = @idClient";
                        MySqlCommand command = new MySqlCommand(query, connection);
                        command.Parameters.AddWithValue("@idClient", clientId);

                        connection.Open();
                        command.ExecuteNonQuery();
                        MessageBox.Show("Client supprimé avec succès.");

                        LoadClients(); // Rechargez les clients après la suppression
                        CountClients();
                    }
                }
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner un client à supprimer.");
            }
        }
    }
}
