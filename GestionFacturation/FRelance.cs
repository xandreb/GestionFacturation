using Guna.UI2.WinForms;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Net;
using System.Net.Mail;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Printing;

namespace GestionFacturation
{
    public partial class FRelance : Form
    {
        private Guna2Button BtnRelance;
        private Timer colorTimer;
        private int colorIndex = 0;
        private Color[] colors = { Color.Red, Color.Green, Color.Blue, Color.Yellow, Color.Purple };
        private PrintDocument printDocument1 = new PrintDocument();
        public FRelance()
        {
            InitializeComponent();
            LoadClients();
            SetupButton();
            printDocument = new PrintDocument();
            printDocument.PrintPage += new PrintPageEventHandler(printDocument1_PrintPage);

            
            if (btnPDF != null)
            {
                btnPDF.Click += new EventHandler(btnPDF_Click);
            }
        }
        private void SetupButton()
        {
            btnRelance = new Guna2Button
            {
                Text = "Démarrer la relance",
                Size = new Size(200, 50),
                Location = new Point(50, 50)
            };
            btnRelance.Click += BtnRelance_Click;
            Controls.Add(btnRelance);

            colorTimer = new Timer();
            colorTimer.Interval = 500; // Change de couleur toutes les 500 ms
            colorTimer.Tick += ColorTimer_Tick;
        }
        private void PerformRelance()
        {
            // Simulez un travail en arrière-plan (par exemple, une relance)
            // Remplacez ceci par votre logique de relance réelle
            System.Threading.Tasks.Task.Run(() =>
            {
                System.Threading.Thread.Sleep(5000); // Simuler un délai de 5 secondes pour la relance
                this.Invoke((MethodInvoker)delegate
                {
                    colorTimer.Stop(); // Arrêter l'animation
                    btnRelance.BackColor = Color.LightGray; // Réinitialiser la couleur
                    btnRelance.Text = "Relance effectuée"; // Mettre à jour le texte
                    btnRelance.Enabled = true; // Réactiver le bouton
                });
            });
        }
        private void LoadClients()
        {
            string query = @"
    SELECT f.id_facture, c.nom, c.email, c.statut, f.date_facture, f.numero_facture, f.montant_ttc 
    FROM facture f
    JOIN client c ON f.id_client = c.id_client
    WHERE f.etat IN ('en attente');";

            using (MySqlConnection connection = new MySqlConnection("server=localhost;database=gestionfacture;user=root;password=;"))
            {
                MySqlCommand command = new MySqlCommand(query, connection);
                MySqlDataAdapter adapter = new MySqlDataAdapter(command);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                comboClient.DataSource = dt;
                comboClient.DisplayMember = "nom";
                comboClient.ValueMember = "email"; // Utilisé pour récupérer l'email
            }

            comboClient.SelectedIndexChanged += comboClient_SelectedIndexChanged;

            // Vérification de la date d'échéance lors du chargement du formulaire
            CheckDateEcheance();
        }
        private void BtnRelance_Click(object sender, EventArgs e)
        {
            btnRelance.Enabled = false; // Désactiver le bouton pendant la relance
            btnRelance.Text = "Relance en cours...";
            colorTimer.Start(); // Démarrer l'animation de couleur

            // Simuler le processus de relance
            PerformRelance();
        }

        private void comboClient_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboClient.SelectedIndex >= 0)
            {
                DataRowView selectedClient = (DataRowView)comboClient.SelectedItem;
                lblMail.Text = selectedClient["email"].ToString();
                string statut = selectedClient["statut"].ToString();
                DateTime dateFacture = Convert.ToDateTime(selectedClient["date_facture"]);

                // Affichage du statut
                if (statut == "actif")
                {
                    btnStatut.Text = "Actif";
                    btnStatut.ForeColor = System.Drawing.Color.Lime;
                    btnStatut.FillColor = System.Drawing.Color.FromArgb(192, 255, 255);
                }
                else
                {
                    btnStatut.Text = "Inactif";
                    btnStatut.ForeColor = System.Drawing.Color.Red;
                    btnStatut.FillColor = System.Drawing.Color.FromArgb(255, 192, 192);
                }

                // Affichage de la date de facture
                dateFacturePicker.Value = dateFacture;

                // Vérification de la date d'échéance
                CheckDateEcheance();
            }
        }
        private void CheckDateEcheance()
        {
            if (comboClient.SelectedIndex >= 0)
            {
                DataRowView selectedClient = comboClient.SelectedItem as DataRowView;

                if (selectedClient != null)
                {
                    // Vérifiez si "id_facture" existe
                    if (selectedClient["id_facture"] != null)
                    {
                        int idFacture = Convert.ToInt32(selectedClient["id_facture"]); // Récupérez comme entier

                        using (MySqlConnection connection = new MySqlConnection("server=localhost;database=gestionfacture;user=root;password=;"))
                        {
                            connection.Open();

                            // Récupérer la date_facture
                            DateTime? dateFacture = null;
                            string factureQuery = "SELECT date_facture FROM facture WHERE id_facture = @idFacture";
                            using (MySqlCommand factureCommand = new MySqlCommand(factureQuery, connection))
                            {
                                factureCommand.Parameters.AddWithValue("@idFacture", idFacture);
                                var factureResult = factureCommand.ExecuteScalar();
                                if (factureResult != null)
                                {
                                    dateFacture = Convert.ToDateTime(factureResult);
                                }
                            }

                            // Calculer la nouvelle date d'échéance
                            DateTime dateEcheance;
                            if (dateFacture.HasValue)
                            {
                                dateEcheance = dateFacture.Value.AddDays(30); // +30 jours à la date de facture
                                dateEcheancePicker.Value = dateEcheance; // Mettre à jour le DateTimePicker
                            }
                            else
                            {
                                // Si aucune facture n'existe, utilisez la date actuelle
                                dateEcheance = DateTime.Now.Date.AddDays(30);
                                dateEcheancePicker.Value = dateEcheance;
                            }

                            // Vérification de la date d'échéance
                            if (DateTime.Now < dateEcheance)
                            {
                                lblMessage.Text = "Vous ne pouvez pas effectuer de relance car la date d'échéance n'est pas atteinte.";
                                btnPDF.Visible = false;
                                btnMail.Visible = false;
                            }
                            else
                            {
                                lblMessage.Text = ""; // Vider le message si la date d'échéance est atteinte
                                btnPDF.Visible = true;
                                btnMail.Visible = true;
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("L'identifiant de facture est introuvable.");
                    }
                }
                else
                {
                    MessageBox.Show("Aucun client sélectionné.");
                }
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner un client.");
            }
        }

        private void viderMessage()
        {
            label12.Text = "";
            label7.Text = "";
            label10.Text = "";
            label14.Text = "";
            label17.Text = "";
            label18.Text = "";
            label19.Text = "";
            label15.Text = "";
            lblDateEcheance.Text = "";
            lblNom.Text = "";
            lblNumFac.Text = "";
            lblMontantTTC.Text = "";

        }
        private void btnApercu_Click(object sender, EventArgs e)
        {
            if (comboClient.SelectedIndex >= 0)
            {
                DataRowView selectedClient = (DataRowView)comboClient.SelectedItem;

                // Récupérer les informations nécessaires
                string nomClient = selectedClient["nom"].ToString();
                string numFacture = selectedClient["numero_facture"].ToString(); // Assurez-vous que cette colonne existe
                decimal montantTTC = Convert.ToDecimal(selectedClient["montant_ttc"]); // Assurez-vous que cette colonne existe
                DateTime dateFacture = Convert.ToDateTime(selectedClient["date_facture"]);
                DateTime dateEcheance = dateFacture.AddDays(30); // Calculer la date d'échéance

                // Mettre à jour les labels
                lblNom.Text = nomClient;
                lblNumFac.Text = numFacture;
                lblMontantTTC.Text = montantTTC.ToString("F2"); 
                lblDateEcheance.Text = dateEcheance.ToShortDateString(); // Format date courte
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner un client.");
            }
        }
        private void btnMail_Click(object sender, EventArgs e)
        {
            if (comboClient.SelectedIndex >= 0)
            {
                DataRowView selectedClient = (DataRowView)comboClient.SelectedItem;

                // Récupérer les informations nécessaires
                string nomClient = selectedClient["nom"].ToString();
                string numFacture = selectedClient["numero_facture"].ToString();
                decimal montantTTC = Convert.ToDecimal(selectedClient["montant_ttc"]);
                DateTime dateFacture = Convert.ToDateTime(selectedClient["date_facture"]);
                DateTime dateEcheance = dateFacture.AddDays(30);
                string emailClient = selectedClient["email"].ToString(); // Assurez-vous que cette colonne existe

                // Créer le message
                string message = $"Bonjour {nomClient},\n\n" +
                                 $"Nous vous rappelons que la facture n°{numFacture} d’un montant de " +
                                 $"{montantTTC} F CFA est arrivée à échéance le {dateEcheance.ToShortDateString()} " +
                                 $"et reste impayée à ce jour.\n\n" +
                                 $"Merci de procéder au règlement dans les plus brefs délais.\n\n" +
                                 $"Cordialement,\nEsmeralda Expertise";

                // Envoyer l'e-mail
                try
                {
                    SmtpClient smtpClient = new SmtpClient("smtp.mail.yahoo.com") // Remplacez par votre serveur SMTP
                    {
                        Port = 587, // Port pour TLS
                        Credentials = new NetworkCredential("alexandrenapo20@yahoo.com", "rzcupyvqsgabkcsz"), // Remplacez par vos identifiants
                        EnableSsl = true,
                    };

                    MailMessage mailMessage = new MailMessage
                    {
                        From = new MailAddress("alexandrenapo20@yahoo.com"), // Remplacez par votre adresse e-mail
                        Subject = "Rappel de Facture Impayée",
                        Body = message,
                        IsBodyHtml = false,
                    };

                    mailMessage.To.Add(emailClient);

                    smtpClient.Send(mailMessage);
                    MessageBox.Show("E-mail envoyé avec succès.");

                    // Enregistrer la relance dans la base de données
                    EnregistrerRelance(numFacture, "envoyée", "email");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erreur lors de l'envoi de l'e-mail : {ex.Message}");
                }
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner un client.");
            }
        }

        private void EnregistrerRelance(string numFacture, string statut, string moyen)
        {
            using (MySqlConnection connection = new MySqlConnection("server=localhost;database=gestionfacture;user=root;password=;"))
            {
                connection.Open();
                CheckDateEcheance();
                // Récupérer l'id_facture à partir du numero_facture
                int idFacture = 0;
                string selectQuery = "SELECT id_facture FROM facture WHERE numero_facture = @numeroFacture";
                using (MySqlCommand selectCommand = new MySqlCommand(selectQuery, connection))
                {
                    selectCommand.Parameters.AddWithValue("@numeroFacture", numFacture);
                    var result = selectCommand.ExecuteScalar();
                    if (result != null)
                    {
                        idFacture = Convert.ToInt32(result);
                    }
                    else
                    {
                        MessageBox.Show("Aucune facture trouvée avec ce numéro.");
                        return; // Sortir si aucune facture n'est trouvée
                    }
                }

                // Insérer la relance
                string insertQuery = "INSERT INTO relance (id_facture, date_relance, moyen_relance, statut_relance) VALUES (@idFacture, @dateRelance, @moyen, @statut)";
                using (MySqlCommand insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    insertCommand.Parameters.AddWithValue("@idFacture", idFacture);
                    insertCommand.Parameters.AddWithValue("@dateRelance", DateTime.Now.Date); // Enregistrer la date de relance actuelle
                    insertCommand.Parameters.AddWithValue("@moyen", moyen);
                    insertCommand.Parameters.AddWithValue("@statut", statut);
                    insertCommand.ExecuteNonQuery();
                }
            }
        }
        private void ColorTimer_Tick(object sender, EventArgs e)
        {
            btnRelance.BackColor = colors[colorIndex]; // Changer la couleur
            colorIndex = (colorIndex + 1) % colors.Length; // Passer à la couleur suivante
        }

        private void btnPDF_Click(object sender, EventArgs e)
        {
            PrintDialog printDialog = new PrintDialog();
            printDialog.Document = printDocument;

            if (printDialog.ShowDialog() == DialogResult.OK)
            {
                printDocument.Print();
            }
        }

        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            // Créer un bitmap à partir du panel
            Bitmap bitmap = new Bitmap(panelApercu.Width, panelApercu.Height);
            panelApercu.DrawToBitmap(bitmap, new Rectangle(0, 0, panelApercu.Width, panelApercu.Height));

            // Dessiner le bitmap sur la page imprimée
            e.Graphics.DrawImage(bitmap, 0, 0);
        }
    }
}
