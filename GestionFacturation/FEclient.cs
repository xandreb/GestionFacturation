using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;
namespace GestionFacturation

{
    public partial class FEclient : Form
    {
        public event Action DataSaved;
        private bool isEditMode = false; // Indique si nous sommes en mode édition
        private int clientId; // ID du client à modifier
        public FEclient()
        {
            InitializeComponent();

        }
        public FEclient(int id, string nom, string adresse, string telephone, string email, string statut)
        {
            InitializeComponent();
            isEditMode = true; // Passer en mode édition
            clientId = id; // Stocker l'ID du client

            // Remplir les champs avec les données du client
            txtnom.Text = nom;
            txtadresse.Text = adresse;
            txttel.Text = telephone;
            txtemail.Text = email;
            combobxStatut.SelectedItem = statut;
        }
        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (ValidateFields())
            {
                if (isEditMode)
                {
                    UpdateClient();
                }
                else
                {
                    AddClient();
                }
            }
        }

        private bool ValidateFields()
        {
            // Vérification du nom
            if (string.IsNullOrWhiteSpace(txtnom.Text))
            {
                MessageBox.Show("Le nom est requis.");
                txtnom.Focus();
                return false;
            }

            // Vérification de l'adresse
            if (string.IsNullOrWhiteSpace(txtadresse.Text))
            {
                MessageBox.Show("L'adresse est requise.");
                txtadresse.Focus();
                return false;
            }

            // Vérification du téléphone
            if (string.IsNullOrWhiteSpace(txttel.Text))
            {
                MessageBox.Show("Le numéro de téléphone est requis.");
                txttel.Focus();
                return false;
            }

            // Vérification de l'email
            if (string.IsNullOrWhiteSpace(txtemail.Text) || !IsValidEmail(txtemail.Text))
            {
                MessageBox.Show("Veuillez entrer un email valide.");
                txtemail.Focus();
                return false;
            }

            // Vérification du statut
            if (combobxStatut.SelectedIndex == -1)
            {
                MessageBox.Show("Veuillez sélectionner un statut.");
                combobxStatut.Focus();
                return false;
            }

            return true; // Tous les champs sont valides
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private void ClearFields()
        {
            txtnom.Clear();
            txtadresse.Clear();
            txttel.Clear();
            txtemail.Clear();
            combobxStatut.SelectedIndex = -1; // Réinitialiser le ComboBox
        }
        private void AddClient()
        {
            using (MySqlConnection connection = new MySqlConnection("server=localhost;database=gestionfacture;user=root;password=;"))
            {
                string query = "INSERT INTO client (nom, adresse, telephone, email, statut) VALUES (@nom, @adresse, @telephone, @email, @statut)";
                MySqlCommand command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@nom", txtnom.Text);
                command.Parameters.AddWithValue("@adresse", txtadresse.Text);
                command.Parameters.AddWithValue("@telephone", txttel.Text);
                command.Parameters.AddWithValue("@email", txtemail.Text);
                command.Parameters.AddWithValue("@statut", combobxStatut.SelectedItem.ToString());

                connection.Open();
                command.ExecuteNonQuery();
                MessageBox.Show("Client ajouté avec succès.");
                ClearFields();
                DataSaved?.Invoke();
            }
        }

        private void UpdateClient()
        {
            using (MySqlConnection connection = new MySqlConnection("server=localhost;database=gestionfacture;user=root;password=;"))
            {
                string query = "UPDATE client SET nom = @nom, adresse = @adresse, telephone = @telephone, email = @email, statut = @statut WHERE id_client = @id";
                MySqlCommand command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@id", clientId);
                command.Parameters.AddWithValue("@nom", txtnom.Text);
                command.Parameters.AddWithValue("@adresse", txtadresse.Text);
                command.Parameters.AddWithValue("@telephone", txttel.Text);
                command.Parameters.AddWithValue("@email", txtemail.Text);
                command.Parameters.AddWithValue("@statut", combobxStatut.SelectedItem.ToString());

                connection.Open();
                command.ExecuteNonQuery();
                MessageBox.Show("Client mis à jour avec succès.");
            }
        }
    }
}
