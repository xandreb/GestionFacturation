using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionFacturation
{
    public partial class FEpaiement : Form
    {
        public bool IsPaymentSuccessful { get; private set; }
        private int idFacture;
        public FEpaiement(int id)
        {
            InitializeComponent();
            this.idFacture = id;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            using (MySqlConnection connection = new MySqlConnection("server=localhost;database=gestionfacture;user=root;password=;"))
            {
                connection.Open();

                // Préparer la mise à jour de la facture
                string updateQuery = @"
            UPDATE facture 
            SET date_paiement = @datePaiement, 
                mode_paiement = @modePaiement, 
                etat = 'payée' 
            WHERE id_facture = @idFacture";

                using (MySqlCommand command = new MySqlCommand(updateQuery, connection))
                {
                    command.Parameters.AddWithValue("@datePaiement", datePaiement.Value);
                    command.Parameters.AddWithValue("@modePaiement", comboMoyen.SelectedItem.ToString());
                    command.Parameters.AddWithValue("@idFacture", idFacture);
                    command.ExecuteNonQuery();
                }

                MessageBox.Show("Paiement enregistré avec succès !");
                IsPaymentSuccessful = true;
                this.Close(); // Fermer le formulaire après l'enregistrement
            }
        }

        private decimal GetMontantTTC(MySqlConnection connection, int idFacture)
        {
            string query = "SELECT montant_total FROM facture WHERE id_facture = @idFacture";
            using (MySqlCommand command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@idFacture", idFacture);
                return Convert.ToDecimal(command.ExecuteScalar());
            }
        }

    }
}
