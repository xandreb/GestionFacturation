using MySql.Data.MySqlClient;
using System.Windows.Forms;

namespace GestionFacturation
{
    partial class DataSetFacturation
    {
        public void RemplirDataSet(int idFacture)
        {
            string connStr = "server=localhost;database=gestionfacture;uid=root;pwd=;";
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();

                // Remplir la table Facture
                string sqlFacture = @"SELECT f.id_facture, f.numero_facture, f.date_facture,
                                         f.montant_total, f.tva, f.montant_ttc, f.etat,
                                         c.nom AS nom_client, c.adresse, c.telephone, c.email
                                      FROM facture f
                                      JOIN client c ON f.id_client = c.id_client
                                      WHERE f.id_facture = @idFacture";

                MySqlDataAdapter daFacture = new MySqlDataAdapter(sqlFacture, conn);
                daFacture.SelectCommand.Parameters.AddWithValue("@idFacture", idFacture);
                daFacture.Fill(this.facture); // <-- table du DataSet

                // Remplir la table Details_Facture
                string sqlDetails = @"SELECT d.id_detail, p.description, d.quantite, p.prix_unitaire, d.prix_total
                                      FROM details_facture d
                                      JOIN prestation p ON d.id_prestation = p.id_prestation
                                      WHERE d.id_facture = @idFacture";

                MySqlDataAdapter daDetails = new MySqlDataAdapter(sqlDetails, conn);
                daDetails.SelectCommand.Parameters.AddWithValue("@idFacture", idFacture);
                daDetails.Fill(this.details_facture); // <-- table du DataSet

                // Vérification
                MessageBox.Show(
                    "Factures: " + this.facture.Rows.Count +
                    " | Détails: " + this.details_facture.Rows.Count
                );
            }
        }
    }
}
