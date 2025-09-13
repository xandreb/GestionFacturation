using Guna.Charts.WinForms;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace GestionFacturation
{
    public partial class FDashboard : Form
    {
        private GunaChart charTotalMois;

        public FDashboard()
        {
            InitializeComponent();
            InitializeChart();
            LoadChartData();
            LoadSummaryData();
            LoadRelanceData();
        }

        private void InitializeChart()
        {
            // Création et configuration du GunaChart
            charTotalMois = new GunaChart
            {
                Dock = DockStyle.Fill,
                Name = "charTotalMois"
            };

            // Ajout du graphique au formulaire
            this.Controls.Add(charTotalMois);
        }
        private void LoadSummaryData()
        {
            using (MySqlConnection connection = new MySqlConnection("server=localhost;database=gestionfacture;user=root;password=;"))
            {
                connection.Open();

                // Total des revenus
                string revenueQuery = "SELECT SUM(montant_ttc) FROM facture WHERE etat = 'payée';";
                MySqlCommand revenueCommand = new MySqlCommand(revenueQuery, connection);
                object revenueResult = revenueCommand.ExecuteScalar();
                lblRevenu.Text = (revenueResult != DBNull.Value ? revenueResult.ToString() : "0 ");

                // Total des clients
                string clientCountQuery = "SELECT COUNT(*) FROM client WHERE statut = 'actif';";
                MySqlCommand clientCountCommand = new MySqlCommand(clientCountQuery, connection);
                object clientCountResult = clientCountCommand.ExecuteScalar();
                lblClientTot.Text = (clientCountResult != DBNull.Value ? clientCountResult.ToString() : "0");

                // Total des relances
                string reminderCountQuery = "SELECT COUNT(*) FROM relance;";
                MySqlCommand reminderCountCommand = new MySqlCommand(reminderCountQuery, connection);
                object reminderCountResult = reminderCountCommand.ExecuteScalar();
                lblRelanceTot.Text = (reminderCountResult != DBNull.Value ? reminderCountResult.ToString() : "0");
            }
        }
        private void LoadRelanceData()
        {
            using (MySqlConnection connection = new MySqlConnection("server=localhost;database=gestionfacture;user=root;password=;"))
            {
                string query = @"
            SELECT 
                f.numero_facture,
                c.nom,
                f.montant_ttc,
                r.statut_relance 
            FROM 
                facture f
            JOIN 
                client c ON f.id_client = c.id_client
            LEFT JOIN 
                relance r ON f.id_facture = r.id_facture
            WHERE 
                f.etat = 'en attente' OR r.statut_relance IS NOT NULL;";

                MySqlCommand command = new MySqlCommand(query, connection);
                MySqlDataAdapter adapter = new MySqlDataAdapter(command);
                DataTable dataTable = new DataTable();

                connection.Open();
                adapter.Fill(dataTable);
                gridRelance.DataSource = dataTable;
            }
        }

        private void LoadChartData()
        {
            // Dataset de type barres
            var barDataset = new GunaBarDataset
            {
                Label = "Total des Factures"
            };

            // Connexion à la base de données
            using (MySqlConnection connection = new MySqlConnection("server=localhost;database=gestionfacture;user=root;password=;"))
            {
                string query = @"
                    SELECT 
                        MONTH(date_paiement) AS Mois,
                        SUM(montant_ttc) AS Total
                    FROM 
                        facture
                    WHERE 
                        etat = 'payée'
                    GROUP BY 
                        MONTH(date_paiement)
                    ORDER BY 
                        Mois;";

                MySqlCommand command = new MySqlCommand(query, connection);
                connection.Open();
                MySqlDataReader reader = command.ExecuteReader();

                // Ajouter les données au dataset
                while (reader.Read())
                {
                    int mois = reader.GetInt32(0);          // Mois (1 = janvier, etc.)
                    decimal total = reader.GetDecimal(1);  // Total TTC

                    string moisNom = System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedMonthName(mois);

                    // Ici on utilise LPoint (Label, Valeur)
                    barDataset.DataPoints.Add(new LPoint(moisNom, (double)total));
                }

                reader.Close();
            }

            // Nettoyer et ajouter le dataset
            charTotalMois.Datasets.Clear();
            charTotalMois.Datasets.Add(barDataset);

            // Rafraîchir
            charTotalMois.Update();
        }

        private void label14_Click(object sender, EventArgs e)
        {

        }
    }
}
