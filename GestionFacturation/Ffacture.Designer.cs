namespace GestionFacturation
{
    partial class Ffacture
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle19 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle20 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle21 = new System.Windows.Forms.DataGridViewCellStyle();
            this.guna2ContainerControl1 = new Guna.UI2.WinForms.Guna2ContainerControl();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblTotFacture = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.guna2ContainerControl2 = new Guna.UI2.WinForms.Guna2ContainerControl();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.gridFacture = new Guna.UI2.WinForms.Guna2DataGridView();
            this.label13 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.btnDetail = new Guna.UI2.WinForms.Guna2Button();
            this.listDesQte = new System.Windows.Forms.ListView();
            this.lblMontant = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.lblMontanTTC = new System.Windows.Forms.Label();
            this.id_facture = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.numero_facture = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.date_facture = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.montant_total = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.etat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label4 = new System.Windows.Forms.Label();
            this.btnPaie = new Guna.UI2.WinForms.Guna2Button();
            this.triAttente = new Guna.UI2.WinForms.Guna2Button();
            this.triPaye = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button2 = new Guna.UI2.WinForms.Guna2Button();
            this.btnAdd = new Guna.UI2.WinForms.Guna2Button();
            this.btnSuppr = new Guna.UI2.WinForms.Guna2Button();
            this.guna2ContainerControl1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.guna2ContainerControl2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridFacture)).BeginInit();
            this.SuspendLayout();
            // 
            // guna2ContainerControl1
            // 
            this.guna2ContainerControl1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.guna2ContainerControl1.BorderRadius = 10;
            this.guna2ContainerControl1.Controls.Add(this.btnPaie);
            this.guna2ContainerControl1.Controls.Add(this.label4);
            this.guna2ContainerControl1.Controls.Add(this.lblMontanTTC);
            this.guna2ContainerControl1.Controls.Add(this.label16);
            this.guna2ContainerControl1.Controls.Add(this.label15);
            this.guna2ContainerControl1.Controls.Add(this.lblMontant);
            this.guna2ContainerControl1.Controls.Add(this.listDesQte);
            this.guna2ContainerControl1.Controls.Add(this.label13);
            this.guna2ContainerControl1.Controls.Add(this.label12);
            this.guna2ContainerControl1.Controls.Add(this.label8);
            this.guna2ContainerControl1.Controls.Add(this.label9);
            this.guna2ContainerControl1.Controls.Add(this.label10);
            this.guna2ContainerControl1.Controls.Add(this.label11);
            this.guna2ContainerControl1.Controls.Add(this.label3);
            this.guna2ContainerControl1.Location = new System.Drawing.Point(535, 3);
            this.guna2ContainerControl1.Name = "guna2ContainerControl1";
            this.guna2ContainerControl1.Size = new System.Drawing.Size(304, 411);
            this.guna2ContainerControl1.TabIndex = 2;
            this.guna2ContainerControl1.Text = "guna2ContainerControl1";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnSuppr);
            this.panel1.Controls.Add(this.triPaye);
            this.panel1.Controls.Add(this.guna2Button2);
            this.panel1.Controls.Add(this.triAttente);
            this.panel1.Controls.Add(this.lblTotFacture);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.btnAdd);
            this.panel1.Controls.Add(this.btnDetail);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(851, 60);
            this.panel1.TabIndex = 6;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.guna2ContainerControl2);
            this.panel2.Controls.Add(this.guna2ContainerControl1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 60);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(851, 423);
            this.panel2.TabIndex = 7;
            // 
            // lblTotFacture
            // 
            this.lblTotFacture.AutoSize = true;
            this.lblTotFacture.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotFacture.ForeColor = System.Drawing.Color.DimGray;
            this.lblTotFacture.Location = new System.Drawing.Point(165, 25);
            this.lblTotFacture.Name = "lblTotFacture";
            this.lblTotFacture.Size = new System.Drawing.Size(40, 13);
            this.lblTotFacture.TabIndex = 14;
            this.lblTotFacture.Text = "12 000";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.DimGray;
            this.label2.Location = new System.Drawing.Point(211, 25);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(32, 13);
            this.label2.TabIndex = 13;
            this.label2.Text = "Total";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(83)))), ((int)(((byte)(79)))));
            this.label1.Location = new System.Drawing.Point(12, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(85, 25);
            this.label1.TabIndex = 12;
            this.label1.Text = "Factures";
            // 
            // guna2ContainerControl2
            // 
            this.guna2ContainerControl2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.guna2ContainerControl2.BorderRadius = 10;
            this.guna2ContainerControl2.Controls.Add(this.gridFacture);
            this.guna2ContainerControl2.Controls.Add(this.label5);
            this.guna2ContainerControl2.Location = new System.Drawing.Point(12, 3);
            this.guna2ContainerControl2.Name = "guna2ContainerControl2";
            this.guna2ContainerControl2.Size = new System.Drawing.Size(517, 411);
            this.guna2ContainerControl2.TabIndex = 2;
            this.guna2ContainerControl2.Text = "guna2ContainerControl1";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.DimGray;
            this.label5.Location = new System.Drawing.Point(13, 14);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(115, 18);
            this.label5.TabIndex = 1;
            this.label5.Text = "Liste des factures";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.DimGray;
            this.label3.Location = new System.Drawing.Point(17, 14);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(51, 18);
            this.label3.TabIndex = 2;
            this.label3.Text = "Détails";
            // 
            // gridFacture
            // 
            dataGridViewCellStyle19.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(226)))), ((int)(((byte)(218)))));
            this.gridFacture.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle19;
            this.gridFacture.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            dataGridViewCellStyle20.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle20.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(160)))), ((int)(((byte)(133)))));
            dataGridViewCellStyle20.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle20.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle20.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle20.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle20.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridFacture.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle20;
            this.gridFacture.ColumnHeadersHeight = 28;
            this.gridFacture.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.gridFacture.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.id_facture,
            this.numero_facture,
            this.date_facture,
            this.nom,
            this.montant_total,
            this.etat});
            dataGridViewCellStyle21.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle21.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(235)))), ((int)(((byte)(230)))));
            dataGridViewCellStyle21.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle21.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle21.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(191)))), ((int)(((byte)(173)))));
            dataGridViewCellStyle21.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle21.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridFacture.DefaultCellStyle = dataGridViewCellStyle21;
            this.gridFacture.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(182)))), ((int)(((byte)(224)))), ((int)(((byte)(216)))));
            this.gridFacture.Location = new System.Drawing.Point(26, 45);
            this.gridFacture.Name = "gridFacture";
            this.gridFacture.ReadOnly = true;
            this.gridFacture.RowHeadersVisible = false;
            this.gridFacture.Size = new System.Drawing.Size(468, 348);
            this.gridFacture.TabIndex = 2;
            this.gridFacture.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.GreenSea;
            this.gridFacture.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(226)))), ((int)(((byte)(218)))));
            this.gridFacture.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.gridFacture.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.gridFacture.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.gridFacture.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.gridFacture.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.gridFacture.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(182)))), ((int)(((byte)(224)))), ((int)(((byte)(216)))));
            this.gridFacture.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(160)))), ((int)(((byte)(133)))));
            this.gridFacture.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.gridFacture.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridFacture.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.gridFacture.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.gridFacture.ThemeStyle.HeaderStyle.Height = 28;
            this.gridFacture.ThemeStyle.ReadOnly = true;
            this.gridFacture.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(235)))), ((int)(((byte)(230)))));
            this.gridFacture.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.gridFacture.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridFacture.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.Black;
            this.gridFacture.ThemeStyle.RowsStyle.Height = 22;
            this.gridFacture.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(191)))), ((int)(((byte)(173)))));
            this.gridFacture.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.Black;
            this.gridFacture.SelectionChanged += new System.EventHandler(this.gridFacture_SelectionChanged);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.BackColor = System.Drawing.Color.Transparent;
            this.label13.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.DimGray;
            this.label13.Location = new System.Drawing.Point(29, 342);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(150, 13);
            this.label13.TabIndex = 24;
            this.label13.Text = "Montant Total TTC à payer :";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BackColor = System.Drawing.Color.Transparent;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.DimGray;
            this.label12.Location = new System.Drawing.Point(29, 320);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(131, 13);
            this.label12.TabIndex = 23;
            this.label12.Text = "Montant de TVA (18%) :";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.DimGray;
            this.label8.Location = new System.Drawing.Point(29, 275);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(141, 13);
            this.label8.TabIndex = 22;
            this.label8.Text = "Réduction Commerciales :";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.DimGray;
            this.label9.Location = new System.Drawing.Point(29, 298);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(139, 13);
            this.label9.TabIndex = 21;
            this.label9.Text = "Montant Net Hors Taxes :";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.DimGray;
            this.label10.Location = new System.Drawing.Point(29, 252);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(142, 13);
            this.label10.TabIndex = 20;
            this.label10.Text = "Montant Brut Hors Taxes :";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.BackColor = System.Drawing.Color.Transparent;
            this.label11.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.DimGray;
            this.label11.Location = new System.Drawing.Point(17, 222);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(166, 18);
            this.label11.TabIndex = 19;
            this.label11.Text = "FACTURE LA TVA (art. 310)";
            // 
            // btnDetail
            // 
            this.btnDetail.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnDetail.BorderRadius = 5;
            this.btnDetail.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDetail.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnDetail.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnDetail.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnDetail.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnDetail.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(109)))), ((int)(((byte)(104)))));
            this.btnDetail.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDetail.ForeColor = System.Drawing.Color.White;
            this.btnDetail.ImageSize = new System.Drawing.Size(15, 15);
            this.btnDetail.Location = new System.Drawing.Point(688, 16);
            this.btnDetail.Name = "btnDetail";
            this.btnDetail.Size = new System.Drawing.Size(104, 33);
            this.btnDetail.TabIndex = 11;
            this.btnDetail.Text = "Voir Détails";
            this.btnDetail.Click += new System.EventHandler(this.btnDetail_Click);
            // 
            // listDesQte
            // 
            this.listDesQte.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listDesQte.HideSelection = false;
            this.listDesQte.Location = new System.Drawing.Point(0, 45);
            this.listDesQte.Name = "listDesQte";
            this.listDesQte.Size = new System.Drawing.Size(301, 143);
            this.listDesQte.TabIndex = 25;
            this.listDesQte.UseCompatibleStateImageBehavior = false;
            // 
            // lblMontant
            // 
            this.lblMontant.AutoSize = true;
            this.lblMontant.BackColor = System.Drawing.Color.White;
            this.lblMontant.Location = new System.Drawing.Point(203, 252);
            this.lblMontant.Name = "lblMontant";
            this.lblMontant.Size = new System.Drawing.Size(13, 13);
            this.lblMontant.TabIndex = 26;
            this.lblMontant.Text = "0";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.BackColor = System.Drawing.Color.White;
            this.label15.Location = new System.Drawing.Point(203, 298);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(13, 13);
            this.label15.TabIndex = 28;
            this.label15.Text = "0";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.BackColor = System.Drawing.Color.White;
            this.label16.Location = new System.Drawing.Point(203, 320);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(13, 13);
            this.label16.TabIndex = 29;
            this.label16.Text = "0";
            // 
            // lblMontanTTC
            // 
            this.lblMontanTTC.AutoSize = true;
            this.lblMontanTTC.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(248)))), ((int)(((byte)(246)))));
            this.lblMontanTTC.Location = new System.Drawing.Point(203, 342);
            this.lblMontanTTC.Name = "lblMontanTTC";
            this.lblMontanTTC.Size = new System.Drawing.Size(13, 13);
            this.lblMontanTTC.TabIndex = 30;
            this.lblMontanTTC.Text = "0";
            // 
            // id_facture
            // 
            this.id_facture.DataPropertyName = "id_facture";
            this.id_facture.HeaderText = "Identifiant";
            this.id_facture.Name = "id_facture";
            this.id_facture.ReadOnly = true;
            this.id_facture.Visible = false;
            // 
            // numero_facture
            // 
            this.numero_facture.DataPropertyName = "numero_facture";
            this.numero_facture.HeaderText = "N Facture";
            this.numero_facture.Name = "numero_facture";
            this.numero_facture.ReadOnly = true;
            // 
            // date_facture
            // 
            this.date_facture.DataPropertyName = "date_facture";
            this.date_facture.HeaderText = "Date";
            this.date_facture.Name = "date_facture";
            this.date_facture.ReadOnly = true;
            // 
            // nom
            // 
            this.nom.DataPropertyName = "nom";
            this.nom.HeaderText = "Client";
            this.nom.Name = "nom";
            this.nom.ReadOnly = true;
            // 
            // montant_total
            // 
            this.montant_total.DataPropertyName = "montant_total";
            this.montant_total.HeaderText = "Montant Total";
            this.montant_total.Name = "montant_total";
            this.montant_total.ReadOnly = true;
            this.montant_total.Visible = false;
            // 
            // etat
            // 
            this.etat.DataPropertyName = "etat";
            this.etat.HeaderText = "Statut Paiement";
            this.etat.Name = "etat";
            this.etat.ReadOnly = true;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(203, 275);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(10, 13);
            this.label4.TabIndex = 31;
            this.label4.Text = "-";
            // 
            // btnPaie
            // 
            this.btnPaie.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnPaie.BorderRadius = 5;
            this.btnPaie.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPaie.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnPaie.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnPaie.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnPaie.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnPaie.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnPaie.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPaie.ForeColor = System.Drawing.Color.White;
            this.btnPaie.ImageSize = new System.Drawing.Size(15, 15);
            this.btnPaie.Location = new System.Drawing.Point(47, 368);
            this.btnPaie.Name = "btnPaie";
            this.btnPaie.Size = new System.Drawing.Size(214, 33);
            this.btnPaie.TabIndex = 32;
            this.btnPaie.Text = "PROCEDER AU PAIEMENT";
            this.btnPaie.Click += new System.EventHandler(this.btnPaie_Click);
            // 
            // triAttente
            // 
            this.triAttente.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.triAttente.BorderRadius = 5;
            this.triAttente.Cursor = System.Windows.Forms.Cursors.Hand;
            this.triAttente.CustomizableEdges.BottomLeft = false;
            this.triAttente.CustomizableEdges.BottomRight = false;
            this.triAttente.CustomizableEdges.TopLeft = false;
            this.triAttente.CustomizableEdges.TopRight = false;
            this.triAttente.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.triAttente.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.triAttente.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.triAttente.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.triAttente.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(109)))), ((int)(((byte)(104)))));
            this.triAttente.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.triAttente.ForeColor = System.Drawing.Color.White;
            this.triAttente.ImageSize = new System.Drawing.Size(15, 15);
            this.triAttente.Location = new System.Drawing.Point(474, 16);
            this.triAttente.Name = "triAttente";
            this.triAttente.Size = new System.Drawing.Size(104, 33);
            this.triAttente.TabIndex = 16;
            this.triAttente.Text = "En attente";
            this.triAttente.Click += new System.EventHandler(this.triAttente_Click);
            // 
            // triPaye
            // 
            this.triPaye.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.triPaye.BorderRadius = 5;
            this.triPaye.Cursor = System.Windows.Forms.Cursors.Hand;
            this.triPaye.CustomizableEdges.BottomLeft = false;
            this.triPaye.CustomizableEdges.TopLeft = false;
            this.triPaye.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.triPaye.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.triPaye.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.triPaye.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.triPaye.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.triPaye.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.triPaye.ForeColor = System.Drawing.Color.White;
            this.triPaye.ImageSize = new System.Drawing.Size(15, 15);
            this.triPaye.Location = new System.Drawing.Point(581, 16);
            this.triPaye.Name = "triPaye";
            this.triPaye.Size = new System.Drawing.Size(62, 33);
            this.triPaye.TabIndex = 17;
            this.triPaye.Text = "Payée";
            this.triPaye.Click += new System.EventHandler(this.triPaye_Click);
            // 
            // guna2Button2
            // 
            this.guna2Button2.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.guna2Button2.BackColor = System.Drawing.Color.Transparent;
            this.guna2Button2.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.guna2Button2.BorderRadius = 5;
            this.guna2Button2.BorderThickness = 1;
            this.guna2Button2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.guna2Button2.CustomizableEdges.BottomRight = false;
            this.guna2Button2.CustomizableEdges.TopRight = false;
            this.guna2Button2.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button2.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button2.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button2.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button2.FillColor = System.Drawing.Color.White;
            this.guna2Button2.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2Button2.ForeColor = System.Drawing.Color.Black;
            this.guna2Button2.Image = global::GestionFacturation.Properties.Resources.alphabet_15704815;
            this.guna2Button2.ImageAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.guna2Button2.ImageSize = new System.Drawing.Size(15, 15);
            this.guna2Button2.Location = new System.Drawing.Point(402, 16);
            this.guna2Button2.Name = "guna2Button2";
            this.guna2Button2.Size = new System.Drawing.Size(68, 33);
            this.guna2Button2.TabIndex = 15;
            this.guna2Button2.Text = "Filtre";
            this.guna2Button2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.guna2Button2.Click += new System.EventHandler(this.guna2Button2_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnAdd.BackColor = System.Drawing.Color.Transparent;
            this.btnAdd.BorderRadius = 5;
            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnAdd.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnAdd.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnAdd.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnAdd.FillColor = System.Drawing.Color.White;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.ForeColor = System.Drawing.Color.DimGray;
            this.btnAdd.Image = global::GestionFacturation.Properties.Resources.plus_symbol;
            this.btnAdd.ImageSize = new System.Drawing.Size(15, 15);
            this.btnAdd.Location = new System.Drawing.Point(648, 16);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(34, 33);
            this.btnAdd.TabIndex = 10;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnSuppr
            // 
            this.btnSuppr.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnSuppr.BorderRadius = 5;
            this.btnSuppr.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSuppr.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSuppr.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSuppr.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSuppr.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSuppr.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(182)))), ((int)(((byte)(162)))));
            this.btnSuppr.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSuppr.ForeColor = System.Drawing.Color.DimGray;
            this.btnSuppr.Image = global::GestionFacturation.Properties.Resources.delete;
            this.btnSuppr.ImageSize = new System.Drawing.Size(15, 15);
            this.btnSuppr.Location = new System.Drawing.Point(798, 16);
            this.btnSuppr.Name = "btnSuppr";
            this.btnSuppr.Size = new System.Drawing.Size(41, 33);
            this.btnSuppr.TabIndex = 18;
            this.btnSuppr.Click += new System.EventHandler(this.btnSuppr_Click);
            // 
            // Ffacture
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(248)))), ((int)(((byte)(246)))));
            this.ClientSize = new System.Drawing.Size(851, 483);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "Ffacture";
            this.Text = "Ffacture";
            this.Load += new System.EventHandler(this.Ffacture_Load);
            this.guna2ContainerControl1.ResumeLayout(false);
            this.guna2ContainerControl1.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.guna2ContainerControl2.ResumeLayout(false);
            this.guna2ContainerControl2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridFacture)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2ContainerControl guna2ContainerControl1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblTotFacture;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2Button btnAdd;
        private Guna.UI2.WinForms.Guna2Button btnDetail;
        private Guna.UI2.WinForms.Guna2ContainerControl guna2ContainerControl2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private Guna.UI2.WinForms.Guna2DataGridView gridFacture;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ListView listDesQte;
        private System.Windows.Forms.Label lblMontant;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label lblMontanTTC;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataGridViewTextBoxColumn id_facture;
        private System.Windows.Forms.DataGridViewTextBoxColumn numero_facture;
        private System.Windows.Forms.DataGridViewTextBoxColumn date_facture;
        private System.Windows.Forms.DataGridViewTextBoxColumn nom;
        private System.Windows.Forms.DataGridViewTextBoxColumn montant_total;
        private System.Windows.Forms.DataGridViewTextBoxColumn etat;
        private Guna.UI2.WinForms.Guna2Button btnPaie;
        private Guna.UI2.WinForms.Guna2Button triPaye;
        private Guna.UI2.WinForms.Guna2Button guna2Button2;
        private Guna.UI2.WinForms.Guna2Button triAttente;
        private Guna.UI2.WinForms.Guna2Button btnSuppr;
    }
}