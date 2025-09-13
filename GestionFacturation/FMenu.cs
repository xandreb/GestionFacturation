using FontAwesome.Sharp;
using Guna.UI2.WinForms;
using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
namespace GestionFacturation
{
    public partial class FMenu : Form
    {
        private Form currentChildForm;
        private Guna2Button currentBtn;
        private Panel leftBorderBtn;
        public FMenu()
        {
            InitializeComponent();
            leftBorderBtn = new Panel();
            panelMenu.Controls.Add(leftBorderBtn);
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

        private struct RGBColors
        {
            public static Color color1 = Color.FromArgb(255, 255, 255);
        }
        //Methodes
        private void ActivateButton(object senderBtn, Color color)
        {
            if (senderBtn != null)
            {
                DisableButton();
                currentBtn = (Guna2Button)senderBtn;
                currentBtn.FillColor  = Color.FromArgb(34, 109, 104);
                currentBtn.ForeColor = color;
                //Cote droit
                leftBorderBtn.BackColor = Color.FromArgb(34, 109, 104);
                leftBorderBtn.Location = new Point(0, currentBtn.Location.Y);
                leftBorderBtn.Size = new Size(7, currentBtn.Height);
                leftBorderBtn.Visible = true;
                leftBorderBtn.BringToFront();


            }
        }

        private void DisableButton()
        {
            if (currentBtn != null)
            {
                currentBtn.FillColor = Color.FromArgb(236, 248, 246); // Réinitialisez la couleur de fond
                currentBtn.ForeColor = Color.DimGray;
            }
        }
        private void OpenChildForm(Form childForm)
        {
            if (currentChildForm != null)
            {
                currentChildForm.Close();
            }
            currentChildForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            panelDesktop.Controls.Add(childForm);
            panelDesktop.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }
        private void guna2Button1_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, RGBColors.color1);
            OpenChildForm(new FDashboard());
        }

        private void btnClient_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, RGBColors.color1);
            OpenChildForm(new FClient());
        }

        private void btnPresta_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, RGBColors.color1);
            OpenChildForm(new FPrestation());
        }

        private void btnFacture_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, RGBColors.color1);
            OpenChildForm(new Ffacture());
        }

        private void btnPaiement_Click(object sender, EventArgs e)
        {
           
        }

        private void btnRelance_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, RGBColors.color1);
            OpenChildForm(new FRelance());
        }

        private void btnExportEtat_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, RGBColors.color1);
            OpenChildForm(new FExportEtat());
        }

        private void panel3_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void FMenu_Load(object sender, EventArgs e)
        {
            OpenChildForm(new FDashboard());
        }

        private void btnQt_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                    "Voulez-vous vraiment quitter ?",
                    "Confirmation de sortie",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            // Vérifier la réponse de l'utilisateur
            if (result == DialogResult.Yes)
            {
                this.Close(); // Ferme le formulaire FDashboard
            }
        }
    }
}
