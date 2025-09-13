using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System;
using System.Windows.Forms;

namespace GestionFacturation
{
    public partial class FormFacture : Form
    {
        private int idFacture;
        private ReportDocument rapport;

        public FormFacture(int idFacture)
        {
            InitializeComponent();
            this.idFacture = idFacture;   // on récupère l'ID de la facture sélectionnée
        }

        private void FormFacture_Load(object sender, EventArgs e)
        {
            try
            {
                // Création du DataSet
                DataSetFacturation ds = new DataSetFacturation();
                ds.RemplirDataSet(idFacture);
               
                if (ds.facture.Rows.Count == 0)
                {
                    MessageBox.Show("Aucune donnée trouvée pour la facture " + idFacture);
                    return;
                }

                // Charger le rapport
                rapport = new ReportDocument();
                rapport.Load(@"C:\Users\Alexandre\Documents\Visual Studio 2022\GestionFacturation\GestionFacturation\FactureReport.rpt");

                // Associer les données
                rapport.SetDataSource(ds);

                // Envoyer vers le viewer
                crystalReportViewer1.ReportSource = rapport;
                crystalReportViewer1.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement : " + ex.Message);
            }
        }
    }
}
