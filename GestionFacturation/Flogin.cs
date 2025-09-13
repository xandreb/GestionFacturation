using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace GestionFacturation
{
    public partial class FLogin : Form
    {
        public FLogin()
        {
            InitializeComponent();
            //retrait de la barre de ctrl
            this.Text = string.Empty;
            this.ControlBox = false;
            this.DoubleBuffered = true;
        }
        //Drag Form
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();

        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr wnd, int wMsg, int wParam, int lParam);

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = lblUsername.Text; // Assurez-vous que lblUsername est un TextBox
            string password = lblPassword.Text;
            if (ValidateUser(username, password))
            {
                FMenu mainForm = new FMenu();
                mainForm.Show();
                this.Hide(); // Masquer le formulaire de connexion
            }
            else
            {
                MessageBox.Show("Nom d'utilisateur ou mot de passe incorrect.", "Erreur de connexion", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private bool ValidateUser(string username, string password)
        {
            // Remplacez ces valeurs par vos propres informations de connexion à la base de données
            string connectionString = "server=localhost;database=gestionfacture;user=root;password=;";
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM administrateur WHERE email = @username AND mot_de_passe = @password";
                MySqlCommand command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@username", username);
                command.Parameters.AddWithValue("@password", password); // Note: Ne stockez pas les mots de passe en clair

                connection.Open();
                int count = Convert.ToInt32(command.ExecuteScalar());
                return count > 0; // Retourne vrai si l'utilisateur existe
            }
        }
        private void panel2_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }
    }
}
