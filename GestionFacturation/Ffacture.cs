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
    public partial class Ffacture : Form
    {
        private DataTable dtFactures;
        public Ffacture()
        {
            InitializeComponent();
        }
        private void InitListView()
        {
            listDesQte.View = View.Details;
            listDesQte.Columns.Add("Prestation", 200);
            listDesQte.Columns.Add("Quantité", 80);
            listDesQte.Columns.Add("Prix Unitaire", 100);
            listDesQte.Columns.Add("Montant", 100);
        }
        private void CountPrestations()
        {
            using (MySqlConnection connection = new MySqlConnection("server=localhost;database=gestionfacture;user=root;password=;"))
            {
                string query = "SELECT COUNT(*) FROM facture";
                MySqlCommand command = new MySqlCommand(query, connection);

                connection.Open();
                int totalFactures = Convert.ToInt32(command.ExecuteScalar()); // Récupérer le nombre total de prestations

                lblTotFacture.Text = $"{totalFactures}"; // Mettre à jour le label
            }
        }
        public void LoadFactures()
        {
            dtFactures = new DataTable(); // Initialisation de dtFactures
            using (MySqlConnection connection = new MySqlConnection("server=localhost;database=gestionfacture;user=root;password=;"))
            {
                string query = @"
                 SELECT f.id_facture, f.numero_facture, f.date_facture, c.nom, f.montant_total, f.etat
                     FROM facture f
                JOIN client c ON f.id_client = c.id_client
                WHERE f.etat IN ('en attente', 'payée');
            ";

                MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection);

                connection.Open();
                adapter.Fill(dtFactures); // Remplir dtFactures

                gridFacture.DataSource = dtFactures; // Lier les données au DataGridView
            }
        }

        private void ChargerDetailsFacture(int idFacture)
        {
            listDesQte.Items.Clear(); // Vider avant d’ajouter

            decimal totalHT = 0;

            string query = @"
        SELECT p.description, d.quantite, p.prix_unitaire, (d.quantite * p.prix_unitaire) AS montant
        FROM details_facture d
        INNER JOIN prestation p ON p.id_prestation = d.id_prestation
        WHERE d.id_facture = @idFacture";

            using (MySqlConnection connection = new MySqlConnection("server=localhost;database=gestionfacture;user=root;password=;"))
            {
                connection.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@idFacture", idFacture);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string prestation = reader["description"].ToString();
                            int quantite = Convert.ToInt32(reader["quantite"]);
                            decimal prixUnitaire = Convert.ToDecimal(reader["prix_unitaire"]);
                            decimal montant = Convert.ToDecimal(reader["montant"]);

                            totalHT += montant;

                            ListViewItem item = new ListViewItem(prestation);
                            item.SubItems.Add(quantite.ToString());
                            item.SubItems.Add(prixUnitaire.ToString("N0"));
                            item.SubItems.Add(montant.ToString("N0"));

                            listDesQte.Items.Add(item);
                        }
                    }
                }
            }

            // Afficher les totaux
            lblMontant.Text = totalHT.ToString("N0") + " F CFA"; // Total HT
            label15.Text = totalHT.ToString("N0") + " F CFA"; // Total HT
            decimal montantTTC = totalHT * 1.18m; // TVA 18%
            lblMontanTTC.Text = montantTTC.ToString("N0") + " F CFA";
            label16.Text = montantTTC.ToString("N0") + " F CFA";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            FEfacture mainForm = new FEfacture();
            mainForm.Show();
        }

        private void Ffacture_Load(object sender, EventArgs e)
        {
            CountPrestations();
            LoadFactures();
            InitListView();
        }

        private void btnDetail_Click(object sender, EventArgs e)
        {
            if (gridFacture.SelectedRows.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner une facture !");
                return;
            }

            int idFacture = Convert.ToInt32(gridFacture.SelectedRows[0].Cells[0].Value);

            ChargerDetailsFacture(idFacture);
        }

        private void gridFacture_SelectionChanged(object sender, EventArgs e)
        {
            listDesQte.Items.Clear();
            lblMontant.Text = "0";
            lblMontanTTC.Text = "0";
            label15.Text = "0";
            label16.Text = "0";
            if (gridFacture.SelectedRows.Count > 0)
            {
                // On suppose que la colonne "etat" est dans le DataGridView
                string statut = gridFacture.SelectedRows[0].Cells["etat"].Value.ToString();

                if (statut == "en attente" || statut == "partiellement payée")
                {
                    btnPaie.Visible = true;   // Affiche le bouton
                }
                else
                {
                    btnPaie.Visible = false;  // Cache le bouton
                }
            }
        }

        private void triAttente_Click(object sender, EventArgs e)
        {

            if (dtFactures != null)
            {
                DataView dv = new DataView(dtFactures);
                dv.RowFilter = "etat = 'en attente'";
                gridFacture.DataSource = dv;
            }
        }

        private void btnPaie_Click(object sender, EventArgs e)
        {
            if (gridFacture.SelectedRows.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner une facture !");
                return;
            }

            int idFacture = Convert.ToInt32(gridFacture.SelectedRows[0].Cells[0].Value);
            FEpaiement mainForm = new FEpaiement(idFacture); // Passez l'ID ici
            mainForm.ShowDialog();
            if (mainForm.IsPaymentSuccessful)
            {
                LoadFactures(); // Recharge les factures
                CountPrestations(); // Met à jour le total des prestations si nécessaire
            }
        }

        private void triPaye_Click(object sender, EventArgs e)
        {
            if (dtFactures != null)
            {
                DataView dv = new DataView(dtFactures);
                dv.RowFilter = "etat = 'payée'";
                gridFacture.DataSource = dv;
            }
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            if (dtFactures != null)
            {
                // On crée une vue basée sur la table dtFactures
                DataView dv = new DataView(dtFactures);

                // On trie par le champ "nom_client" en ordre croissant
                dv.Sort = "nom ASC";

                // On met à jour le DataGridView
                gridFacture.DataSource = dv;
            }
        }
        private void btnSuppr_Click(object sender, EventArgs e)
        {
            if (gridFacture.SelectedRows.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner une facture !");
                return;
            }

            // Récupérer l'état de la facture sélectionnée
            string statut = gridFacture.SelectedRows[0].Cells["etat"].Value.ToString();
            int idFacture = Convert.ToInt32(gridFacture.SelectedRows[0].Cells[0].Value);

            // Vérifier si l'état est "payée"
            if (statut == "payée")
            {
                MessageBox.Show("Vous ne pouvez pas effectuer cette action.");
                return;
            }

            // Mettre à jour l'état à "annulé" dans la base de données
            using (MySqlConnection connection = new MySqlConnection("server=localhost;database=gestionfacture;user=root;password=;"))
            {
                string query = "UPDATE facture SET etat = 'annulée' WHERE id_facture = @idFacture";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@idFacture", idFacture);

                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery(); // Exécuter la mise à jour

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Facture supprimée avec succès.");
                        LoadFactures(); // Recharger les factures
                    }
                    else
                    {
                        MessageBox.Show("Erreur lors de la suppression de la facture.");
                    }
                }
            }
        }

    }
}
