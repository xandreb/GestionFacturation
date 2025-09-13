using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;

namespace GestionFacturation
{
    public partial class FEprestation : Form
    {
        public event Action DataSavedPresta;
        private bool isEditMode = false; // Indique si nous sommes en mode édition
        private int prestationId; // ID de la prestation à modifier
        private decimal _;

        // Constructeur pour le mode ajout
        public FEprestation()
        {
            InitializeComponent();
        }

        // Constructeur pour le mode édition
        public FEprestation(int id, string description, decimal prix)
        {
            InitializeComponent();
            isEditMode = true; // Passer en mode édition
            prestationId = id; // Stocker l'ID de la prestation

            // Remplir les champs avec les données de la prestation
            txtDescription.Text = description;
            txtPrixUnitaire.Text = prix.ToString("F2"); // Format pour les décimales
        }

        private void ClearFields()
        {
            txtPrixUnitaire.Clear();
            txtDescription.Clear();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (ValidateInputs())
            {
                if (isEditMode)
                {
                    UpdatePrestation();
                }
                else
                {
                    AddPrestation();
                }
            }
            else
            {
                MessageBox.Show("Veuillez remplir tous les champs correctement.", "Erreur de saisie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private bool ValidateInputs()
        {
            // Vérifie que les champs ne sont pas vides et que le prix est un nombre valide
            return !string.IsNullOrWhiteSpace(txtDescription.Text) &&
                   decimal.TryParse(txtPrixUnitaire.Text, out _);
        }

        private void AddPrestation()
        {
            using (MySqlConnection connection = new MySqlConnection("server=localhost;database=gestionfacture;user=root;password=;"))
            {
                string query = "INSERT INTO prestation (description, prix_unitaire) VALUES (@description, @prix_unitaire)";
                MySqlCommand command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@description", txtDescription.Text);
                command.Parameters.AddWithValue("@prix_unitaire", Convert.ToDecimal(txtPrixUnitaire.Text));

                connection.Open();
                command.ExecuteNonQuery();
                MessageBox.Show("Prestation ajoutée avec succès.");
                ClearFields();
                DataSavedPresta?.Invoke();
            }
        }

        private void UpdatePrestation()
        {
            using (MySqlConnection connection = new MySqlConnection("server=localhost;database=gestionfacture;user=root;password=;"))
            {
                string query = "UPDATE prestation SET description = @description, prix_unitaire = @prix_unitaire WHERE id_prestation = @id";
                MySqlCommand command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@id", prestationId);
                command.Parameters.AddWithValue("@description", txtDescription.Text);
                command.Parameters.AddWithValue("@prix_unitaire", Convert.ToDecimal(txtPrixUnitaire.Text));

                connection.Open();
                command.ExecuteNonQuery();
                MessageBox.Show("Prestation mise à jour avec succès.");
                DataSavedPresta?.Invoke();
                this.Close(); // Fermer le formulaire après mise à jour
            }
        }
    }
}
