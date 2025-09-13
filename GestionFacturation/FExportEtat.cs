using iTextSharp.text;
using iTextSharp.text.pdf;
using MySql.Data.MySqlClient;
using OfficeOpenXml;
using System;
using System.Data;
using System.IO;
using System.Windows.Forms;

namespace GestionFacturation
{
    public partial class FExportEtat : Form
    {
        public FExportEtat()
        {
            InitializeComponent();
            ChargerFactures();
        }

        private void ChargerFactures()
        {
            using (MySqlConnection connection = new MySqlConnection("server=localhost;database=gestionfacture;user=root;password=;"))
            {
                string query = @"
                    SELECT f.id_facture, f.numero_facture, f.date_facture, c.nom, f.montant_total
                    FROM facture f
                    JOIN client c ON f.id_client = c.id_client
                    WHERE f.etat IN ('en attente', 'payée');";

                try
                {
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    gridViewFacture.DataSource = dataTable;

                    // Charger les détails de la première facture si disponible
                    if (gridViewFacture.Rows.Count > 0)
                    {
                        int idFacture = Convert.ToInt32(gridViewFacture.Rows[0].Cells["id_facture"].Value);
                        ChargerDetailsFacture(idFacture);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur lors du chargement des factures : " + ex.Message);
                }
            }
        }

        private void ChargerDetailsFacture(int idFacture)
        {
            var factureDetails = RécupérerDetailsFacture(idFacture);

            if (factureDetails != null)
            {
                lblNuméroFacture.Text = factureDetails.Numero;
                lblClient.Text = factureDetails.Client;
                lblDate.Text = factureDetails.Date.ToString("yyyy-MM-dd");
                lblMontantTotal.Text = factureDetails.MontantTotal.ToString("C", new System.Globalization.CultureInfo("fr-CM"));

                gridViewDetail.DataSource = factureDetails.Articles;
            }
        }


        private FactureDetails RécupérerDetailsFacture(int idFacture)
        {
            FactureDetails factureDetails = new FactureDetails();

            string query = @"
                SELECT p.description, d.quantite, p.prix_unitaire
                FROM details_facture d
                INNER JOIN prestation p ON p.id_prestation = d.id_prestation
                WHERE d.id_facture = @idFacture";

            using (MySqlConnection connection = new MySqlConnection("server=localhost;database=gestionfacture;user=root;password=;"))
            {
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@idFacture", idFacture);
                    MySqlDataAdapter adapter = new MySqlDataAdapter(command);
                    DataTable dataTable = new DataTable();

                    try
                    {
                        adapter.Fill(dataTable);
                        factureDetails.Articles = dataTable; // Remplacer par votre logique pour convertir dataTable en liste d'articles
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erreur lors du chargement des détails de la facture : " + ex.Message);
                    }
                }
            }

            return factureDetails;
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (gridViewFacture.SelectedRows.Count > 0)
            {
                int idFacture = Convert.ToInt32(gridViewFacture.SelectedRows[0].Cells["id_facture"].Value);
                FormFacture frm = new FormFacture(idFacture);
                frm.ShowDialog(); // modal, ou .Show() si tu veux non modal
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner une facture.");
            }
        }

        private void gridViewFacture_SelectionChanged(object sender, EventArgs e)
        {
            if (gridViewFacture.SelectedRows.Count > 0)
            {
                // Récupérer la ligne sélectionnée
                int idFacture = Convert.ToInt32(gridViewFacture.SelectedRows[0].Cells["id_facture"].Value);
                ChargerDetailsFacture(idFacture);
                var selectedRow = gridViewFacture.SelectedRows[0];

                // Extraire les informations de la ligne sélectionnée
                string numeroFacture = selectedRow.Cells["numero_facture"].Value.ToString();
                string clientNom = selectedRow.Cells["nom"].Value.ToString();
                DateTime dateFacture = Convert.ToDateTime(selectedRow.Cells["date_facture"].Value);
                decimal montantTotal = Convert.ToDecimal(selectedRow.Cells["montant_total"].Value);

                // Mettre à jour les labels avec les informations de la facture
                lblNuméroFacture.Text = numeroFacture;
                lblClient.Text = clientNom;
                lblDate.Text = dateFacture.ToString("yyyy-MM-dd");
                lblMontantTotal.Text = montantTotal.ToString("C", new System.Globalization.CultureInfo("fr-CM"));

            }
        }
        private void ExporterVersPDF()
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.FileName = "Factures.pdf";
            sfd.Filter = "PDF Files|*.pdf";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                using (FileStream stream = new FileStream(sfd.FileName, FileMode.Create))
                {
                    Document document = new Document(PageSize.A4);
                    PdfWriter.GetInstance(document, stream);
                    document.Open();

                    PdfPTable table = new PdfPTable(gridViewFacture.Columns.Count);

                    // En-têtes
                    foreach (DataGridViewColumn column in gridViewFacture.Columns)
                    {
                        table.AddCell(new Phrase(column.HeaderText));
                    }

                    // Données
                    foreach (DataGridViewRow row in gridViewFacture.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            foreach (DataGridViewCell cell in row.Cells)
                            {
                                table.AddCell(cell.Value?.ToString() ?? "");
                            }
                        }
                    }

                    document.Add(table);
                    document.Close();
                }

                MessageBox.Show("Exportation PDF réussie !");
            }
        }

        private void ExporterVersExcel()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using (ExcelPackage excel = new ExcelPackage())
            {
                var workSheet = excel.Workbook.Worksheets.Add("Factures");

                // En-têtes
                for (int i = 0; i < gridViewFacture.Columns.Count; i++)
                {
                    workSheet.Cells[1, i + 1].Value = gridViewFacture.Columns[i].HeaderText;
                }

                // Données
                for (int i = 0; i < gridViewFacture.Rows.Count; i++)
                {
                    if (!gridViewFacture.Rows[i].IsNewRow)
                    {
                        for (int j = 0; j < gridViewFacture.Columns.Count; j++)
                        {
                            workSheet.Cells[i + 2, j + 1].Value = gridViewFacture.Rows[i].Cells[j].Value?.ToString();
                        }
                    }
                }

                SaveFileDialog sfd = new SaveFileDialog();
                sfd.FileName = "Factures.xlsx";
                sfd.Filter = "Excel Files|*.xlsx";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    FileInfo fi = new FileInfo(sfd.FileName);
                    excel.SaveAs(fi);
                    MessageBox.Show("Exportation Excel réussie !");
                }
            }
        }

        public class FactureDetails
        {
            public string Numero { get; set; }
            public string Client { get; set; }
            public DateTime Date { get; set; }
            public decimal MontantTotal { get; set; }
            public DataTable Articles { get; set; }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            ExporterVersPDF();
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            ExporterVersExcel();
        }
    }
}
