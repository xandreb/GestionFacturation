using MySql.Data.MySqlClient;
using MySqlX.XDevAPI;
using System;
using System.Data;
using System.Windows.Forms;

namespace GestionFacturation
{
    public partial class FEfacture : Form
    {
        public FEfacture()
        {
            InitializeComponent();
        }

        // Charger la liste des clients
        private void ChargerClients()
        {
            using (MySqlConnection connection = new MySqlConnection("server=localhost;database=gestionfacture;user=root;password=;"))
            {
                connection.Open(); // Ouvrir la connexion
                string query = "SELECT id_client, nom FROM client ORDER BY nom";
                MySqlCommand command = new MySqlCommand(query, connection);
                MySqlDataAdapter da = new MySqlDataAdapter(command); // Créer un DataAdapter
                DataTable dt = new DataTable();
                da.Fill(dt);

                comboClient.DataSource = dt;
                comboClient.DisplayMember = "nom";  // Ce qu’on affiche
                comboClient.ValueMember = "id_client";     // La valeur réelle
            }
        }
        private bool VerifierChamps()
        {
            // Vérifier si le champ du numéro de facture est vide
            if (string.IsNullOrWhiteSpace(txtNumeroFacture.Text))
            {
                MessageBox.Show("Le numéro de facture est requis.");
                txtNumeroFacture.Focus(); // Mettre le focus sur le champ
                return false; // Indiquer que la validation a échoué
            }

            // Vérifier si un client est sélectionné
            if (comboClient.SelectedIndex == -1)
            {
                MessageBox.Show("Veuillez sélectionner un client.");
                comboClient.Focus(); // Mettre le focus sur le ComboBox
                return false; // Indiquer que la validation a échoué
            }

            // Vérifier si une prestation est sélectionnée
            if (comboboxPrestation.SelectedIndex == -1)
            {
                MessageBox.Show("Veuillez sélectionner une prestation.");
                comboboxPrestation.Focus(); // Mettre le focus sur le ComboBox
                return false; // Indiquer que la validation a échoué
            }

            // Tous les champs sont valides
            return true;
        }


        // Charger la liste des prestations
        private void ChargerPrestations()
        {
            using (MySqlConnection connection = new MySqlConnection("server=localhost;database=gestionfacture;user=root;password=;"))
            {
                string query = "SELECT id_prestation, description, prix_unitaire FROM prestation ORDER BY description";
                MySqlCommand command = new MySqlCommand(query, connection);
                MySqlDataAdapter da = new MySqlDataAdapter(command); // Créer un DataAdapter
                DataTable dt = new DataTable();
                da.Fill(dt);

                comboboxPrestation.DataSource = dt;
                comboboxPrestation.DisplayMember = "description";  // Ce qu’on affiche
                comboboxPrestation.ValueMember = "id_prestation";  // La valeur réelle
            }
            // Abonnement à l'événement pour charger le prix
            comboboxPrestation.SelectedIndexChanged += comboboxPrestation_SelectedIndexChanged;
        }
        private void ViderChamps()
        {
            txtNumeroFacture.Clear(); // Vider le champ du numéro de facture
            comboClient.SelectedIndex = -1; // Réinitialiser le ComboBox
            comboboxPrestation.SelectedIndex = -1;
            dateFacture.Value = DateTime.Now; // Remettre la date à aujourd'hui
            lblTotPrestations.Text = "0"; // Réinitialiser le montant total
            lblTTC.Text = "0"; // Réinitialiser le montant TTC
            txtPrixUnitaire.Text = "";
            numeriqueQuantite.Value = 0;

            // Si vous avez un DataGridView pour les prestations, vous pouvez le vider aussi
            gridPrestation.Rows.Clear(); // Vider les lignes du DataGridView
        }

        private void btnAjoutPrestation_Click(object sender, EventArgs e)
        {
            if (comboboxPrestation.SelectedValue == null || numeriqueQuantite.Value <= 0)
            {
                MessageBox.Show("Veuillez sélectionner une prestation et une quantité valide.");
                return;
            }

            // Récupération des infos
            int idPrestation = Convert.ToInt32(comboboxPrestation.SelectedValue);
            string libellePrestation = comboboxPrestation.Text;
            decimal prixUnitaire = Convert.ToDecimal(txtPrixUnitaire.Text);
            int quantite = (int)numeriqueQuantite.Value;
            decimal prixTotal = prixUnitaire * quantite;

            // Ajout au DataGridView
            gridPrestation.Rows.Add(idPrestation, libellePrestation, prixUnitaire, quantite, prixTotal);

            // Mettre à jour le total des prestations
            MettreAJourTotalPrestations();
        }

        private void MettreAJourTotalPrestations()
        {
            decimal totalPrestations = 0;
            foreach (DataGridViewRow row in gridPrestation.Rows)
            {
                totalPrestations += Convert.ToDecimal(row.Cells["PrixTotal"].Value);
            }

            lblTotPrestations.Text = totalPrestations.ToString("N2"); // Afficher le total dans le label

            // Calculer le TTC
            decimal tva = numTVA.Value / 100; // Convertir le pourcentage en décimal
            decimal montantTTC = totalPrestations * (1 + tva);
            lblTTC.Text = montantTTC.ToString("N2"); // Afficher le montant TTC
        }

        private void RetirerLigneSelectionnee()
        {
            // Vérifier si une ligne est sélectionnée
            if (gridPrestation.SelectedRows.Count > 0)
            {
                // Supprimer la ligne sélectionnée
                gridPrestation.Rows.RemoveAt(gridPrestation.SelectedRows[0].Index);
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner une ligne à retirer.");
            }
        }


        private void BtnSave_Click(object sender, EventArgs e)
        {
            // Récupération des valeurs à partir des contrôles de votre formulaire
            string numeroFacture = txtNumeroFacture.Text;
            int idClient = GetClientIdFromComboBox(); // Récupération de l'ID du client sélectionné
            DateTime dtFacture = dateFacture.Value;
            decimal montantTotal = Convert.ToDecimal(lblTotPrestations.Text); // Montant total à partir de lblTotPrestations
            decimal tva = Convert.ToDecimal(numTVA.Text); // TVA à partir de numTVA
            decimal montantTTC = Convert.ToDecimal(lblTTC.Text); // Montant TTC à partir de lblTTC
            string etat = "en attente"; // État par défaut
            DateTime? datePaiement = null; // Pas de date de paiement à l'enregistrement
            string modePaiement = null; // Pas de mode de paiement à l'enregistrement

            using (MySqlConnection conn = new MySqlConnection("server=localhost;database=gestionfacture;user=root;password=;"))
            {
                conn.Open();
                MySqlTransaction transaction = conn.BeginTransaction();
                // Vérifier les champs avant d'enregistrer
                if (!VerifierChamps())
                {
                    return; // Ne pas continuer si les champs ne sont pas valides
                }

                try
                {
                    // Insertion dans la table facture
                    string insertFactureQuery = "INSERT INTO facture (numero_facture, id_client, date_facture, montant_total, tva, montant_ttc, etat, date_paiement, mode_paiement) " +
                                                 "VALUES (@numero_facture, @id_client, @date_facture, @montant_total, @tva, @montant_ttc, @etat, @date_paiement, @mode_paiement);";

                    MySqlCommand cmdFacture = new MySqlCommand(insertFactureQuery, conn, transaction);
                    cmdFacture.Parameters.AddWithValue("@numero_facture", numeroFacture);
                    cmdFacture.Parameters.AddWithValue("@id_client", idClient);
                    cmdFacture.Parameters.AddWithValue("@date_facture", dtFacture);
                    cmdFacture.Parameters.AddWithValue("@montant_total", montantTotal);
                    cmdFacture.Parameters.AddWithValue("@tva", tva);
                    cmdFacture.Parameters.AddWithValue("@montant_ttc", montantTTC);
                    cmdFacture.Parameters.AddWithValue("@etat", etat);
                    cmdFacture.Parameters.AddWithValue("@date_paiement", (object)datePaiement ?? DBNull.Value);
                    cmdFacture.Parameters.AddWithValue("@mode_paiement", (object)modePaiement ?? DBNull.Value);

                    cmdFacture.ExecuteNonQuery();

                    // Récupérer l'id_facture généré
                    long idFacture = cmdFacture.LastInsertedId;

                    // Insertion des détails de la facture
                    foreach (DataGridViewRow row in gridPrestation.Rows)
                    {
                        if (row.IsNewRow) continue; // Ignorer la ligne vide

                        int idPrestation = Convert.ToInt32(row.Cells["id_prestation"].Value); // Assurez-vous que cette colonne existe
                        int quantite = Convert.ToInt32(row.Cells["Quantite"].Value);
                        decimal prixTotal = Convert.ToDecimal(row.Cells["PrixTotal"].Value);

                        string insertDetailsQuery = "INSERT INTO details_facture (id_facture, id_prestation, quantite, prix_total) " +
                                                     "VALUES (@id_facture, @id_prestation, @quantite, @prix_total);";

                        MySqlCommand cmdDetails = new MySqlCommand(insertDetailsQuery, conn, transaction);
                        cmdDetails.Parameters.AddWithValue("@id_facture", idFacture);
                        cmdDetails.Parameters.AddWithValue("@id_prestation", idPrestation);
                        cmdDetails.Parameters.AddWithValue("@quantite", quantite);
                        cmdDetails.Parameters.AddWithValue("@prix_total", prixTotal);

                        cmdDetails.ExecuteNonQuery();
                    }

                    // Commit de la transaction
                    transaction.Commit();
                    MessageBox.Show("Facture enregistrée avec succès !");
                    ViderChamps();
                }
                catch (Exception ex)
                {
                    // Annuler la transaction en cas d'erreur
                    transaction.Rollback();
                    MessageBox.Show("Erreur lors de l'enregistrement de la facture : " + ex.Message);
                }
            }
        }

        private int GetClientIdFromComboBox()
        {
            if (comboClient.SelectedValue != null)
            {
                return Convert.ToInt32(comboClient.SelectedValue); // Utiliser le ValueMember pour récupérer l'ID
            }
            throw new Exception("Aucun client sélectionné.");
        }




        private void FEfacture_Load(object sender, EventArgs e)
        {
            ChargerClients();
            ChargerPrestations();
            ViderChamps();
        }

        private void comboboxPrestation_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboboxPrestation.SelectedValue is DataRowView) return;

            using (MySqlConnection connection = new MySqlConnection("server=localhost;database=gestionfacture;user=root;password=;"))
            {
                string query = "SELECT prix_unitaire FROM prestation WHERE id_prestation = @id";
                MySqlCommand command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@id", comboboxPrestation.SelectedValue);

                connection.Open();
                object prix = command.ExecuteScalar();
                connection.Close();

                if (prix != null)
                {
                    txtPrixUnitaire.Text = Convert.ToDecimal(prix).ToString("N2");
                    numeriqueQuantite.Value = 1;
                }
            }
        }

        private void numTVA_ValueChanged(object sender, EventArgs e)
        {
            // Mettre à jour le total TTC lorsque la TVA change
            MettreAJourTotalPrestations();
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            ViderChamps();
        }

        private void btnSuppr_Click(object sender, EventArgs e)
        {
            RetirerLigneSelectionnee();
        }
    }
}
