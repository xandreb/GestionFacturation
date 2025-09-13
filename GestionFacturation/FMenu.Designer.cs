namespace GestionFacturation
{
    partial class FMenu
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
            this.panelMenu = new System.Windows.Forms.Panel();
            this.btnQt = new FontAwesome.Sharp.IconButton();
            this.btnExportEtat = new Guna.UI2.WinForms.Guna2Button();
            this.btnRelance = new Guna.UI2.WinForms.Guna2Button();
            this.btnFacture = new Guna.UI2.WinForms.Guna2Button();
            this.btnPresta = new Guna.UI2.WinForms.Guna2Button();
            this.btnClient = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button1 = new Guna.UI2.WinForms.Guna2Button();
            this.panel5 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.guna2ContainerControl1 = new Guna.UI2.WinForms.Guna2ContainerControl();
            this.iconButton2 = new FontAwesome.Sharp.IconButton();
            this.txtRecherche = new System.Windows.Forms.TextBox();
            this.panel4 = new System.Windows.Forms.Panel();
            this.guna2ControlBox1 = new Guna.UI2.WinForms.Guna2ControlBox();
            this.guna2CircleButton1 = new Guna.UI2.WinForms.Guna2CircleButton();
            this.iconButton1 = new FontAwesome.Sharp.IconButton();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.panelDesktop = new System.Windows.Forms.Panel();
            this.panelMenu.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.guna2ContainerControl1.SuspendLayout();
            this.panel4.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelMenu
            // 
            this.panelMenu.Controls.Add(this.btnQt);
            this.panelMenu.Controls.Add(this.btnExportEtat);
            this.panelMenu.Controls.Add(this.btnRelance);
            this.panelMenu.Controls.Add(this.btnFacture);
            this.panelMenu.Controls.Add(this.btnPresta);
            this.panelMenu.Controls.Add(this.btnClient);
            this.panelMenu.Controls.Add(this.guna2Button1);
            this.panelMenu.Controls.Add(this.panel5);
            this.panelMenu.Controls.Add(this.panel2);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelMenu.Location = new System.Drawing.Point(0, 0);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(161, 561);
            this.panelMenu.TabIndex = 0;
            // 
            // btnQt
            // 
            this.btnQt.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnQt.FlatAppearance.BorderSize = 0;
            this.btnQt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQt.ForeColor = System.Drawing.Color.DimGray;
            this.btnQt.IconChar = FontAwesome.Sharp.IconChar.ExternalLinkAlt;
            this.btnQt.IconColor = System.Drawing.Color.Black;
            this.btnQt.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnQt.IconSize = 30;
            this.btnQt.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnQt.Location = new System.Drawing.Point(10, 521);
            this.btnQt.Name = "btnQt";
            this.btnQt.Padding = new System.Windows.Forms.Padding(10, 0, 20, 0);
            this.btnQt.Size = new System.Drawing.Size(151, 40);
            this.btnQt.TabIndex = 9;
            this.btnQt.Text = "Quitter";
            this.btnQt.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnQt.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnQt.UseVisualStyleBackColor = true;
            this.btnQt.Click += new System.EventHandler(this.btnQt_Click);
            // 
            // btnExportEtat
            // 
            this.btnExportEtat.BackColor = System.Drawing.Color.Transparent;
            this.btnExportEtat.BorderRadius = 10;
            this.btnExportEtat.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnExportEtat.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnExportEtat.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnExportEtat.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnExportEtat.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnExportEtat.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(248)))), ((int)(((byte)(246)))));
            this.btnExportEtat.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExportEtat.ForeColor = System.Drawing.Color.DimGray;
            this.btnExportEtat.Image = global::GestionFacturation.Properties.Resources.file_export;
            this.btnExportEtat.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnExportEtat.Location = new System.Drawing.Point(10, 294);
            this.btnExportEtat.Name = "btnExportEtat";
            this.btnExportEtat.Size = new System.Drawing.Size(151, 45);
            this.btnExportEtat.TabIndex = 8;
            this.btnExportEtat.Text = "Exports et Etats";
            this.btnExportEtat.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnExportEtat.UseTransparentBackground = true;
            this.btnExportEtat.Click += new System.EventHandler(this.btnExportEtat_Click);
            // 
            // btnRelance
            // 
            this.btnRelance.BackColor = System.Drawing.Color.Transparent;
            this.btnRelance.BorderRadius = 10;
            this.btnRelance.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnRelance.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnRelance.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnRelance.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnRelance.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnRelance.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(248)))), ((int)(((byte)(246)))));
            this.btnRelance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRelance.ForeColor = System.Drawing.Color.DimGray;
            this.btnRelance.Image = global::GestionFacturation.Properties.Resources.checking;
            this.btnRelance.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnRelance.Location = new System.Drawing.Point(10, 249);
            this.btnRelance.Name = "btnRelance";
            this.btnRelance.Size = new System.Drawing.Size(151, 45);
            this.btnRelance.TabIndex = 7;
            this.btnRelance.Text = "Relances";
            this.btnRelance.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnRelance.UseTransparentBackground = true;
            this.btnRelance.Click += new System.EventHandler(this.btnRelance_Click);
            // 
            // btnFacture
            // 
            this.btnFacture.BackColor = System.Drawing.Color.Transparent;
            this.btnFacture.BorderRadius = 10;
            this.btnFacture.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnFacture.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnFacture.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnFacture.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnFacture.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnFacture.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(248)))), ((int)(((byte)(246)))));
            this.btnFacture.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFacture.ForeColor = System.Drawing.Color.DimGray;
            this.btnFacture.Image = global::GestionFacturation.Properties.Resources.blank_file;
            this.btnFacture.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnFacture.Location = new System.Drawing.Point(10, 204);
            this.btnFacture.Name = "btnFacture";
            this.btnFacture.Size = new System.Drawing.Size(151, 45);
            this.btnFacture.TabIndex = 5;
            this.btnFacture.Text = "Factures";
            this.btnFacture.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnFacture.UseTransparentBackground = true;
            this.btnFacture.Click += new System.EventHandler(this.btnFacture_Click);
            // 
            // btnPresta
            // 
            this.btnPresta.BackColor = System.Drawing.Color.Transparent;
            this.btnPresta.BorderRadius = 10;
            this.btnPresta.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnPresta.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnPresta.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnPresta.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnPresta.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnPresta.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(248)))), ((int)(((byte)(246)))));
            this.btnPresta.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPresta.ForeColor = System.Drawing.Color.DimGray;
            this.btnPresta.Image = global::GestionFacturation.Properties.Resources.freelance;
            this.btnPresta.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnPresta.Location = new System.Drawing.Point(10, 159);
            this.btnPresta.Name = "btnPresta";
            this.btnPresta.Size = new System.Drawing.Size(151, 45);
            this.btnPresta.TabIndex = 4;
            this.btnPresta.Text = "Prestations";
            this.btnPresta.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnPresta.UseTransparentBackground = true;
            this.btnPresta.Click += new System.EventHandler(this.btnPresta_Click);
            // 
            // btnClient
            // 
            this.btnClient.BackColor = System.Drawing.Color.Transparent;
            this.btnClient.BorderRadius = 10;
            this.btnClient.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnClient.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnClient.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnClient.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnClient.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnClient.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(248)))), ((int)(((byte)(246)))));
            this.btnClient.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClient.ForeColor = System.Drawing.Color.DimGray;
            this.btnClient.Image = global::GestionFacturation.Properties.Resources.profile;
            this.btnClient.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnClient.Location = new System.Drawing.Point(10, 114);
            this.btnClient.Name = "btnClient";
            this.btnClient.Size = new System.Drawing.Size(151, 45);
            this.btnClient.TabIndex = 3;
            this.btnClient.Text = "Clients";
            this.btnClient.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnClient.UseTransparentBackground = true;
            this.btnClient.Click += new System.EventHandler(this.btnClient_Click);
            // 
            // guna2Button1
            // 
            this.guna2Button1.BackColor = System.Drawing.Color.Transparent;
            this.guna2Button1.BorderRadius = 10;
            this.guna2Button1.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button1.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button1.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button1.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button1.Dock = System.Windows.Forms.DockStyle.Top;
            this.guna2Button1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(248)))), ((int)(((byte)(246)))));
            this.guna2Button1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2Button1.ForeColor = System.Drawing.Color.DimGray;
            this.guna2Button1.Image = global::GestionFacturation.Properties.Resources.bar;
            this.guna2Button1.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.guna2Button1.Location = new System.Drawing.Point(10, 69);
            this.guna2Button1.Name = "guna2Button1";
            this.guna2Button1.Size = new System.Drawing.Size(151, 45);
            this.guna2Button1.TabIndex = 2;
            this.guna2Button1.Text = "Tableau de bord";
            this.guna2Button1.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.guna2Button1.UseTransparentBackground = true;
            this.guna2Button1.Click += new System.EventHandler(this.guna2Button1_Click);
            // 
            // panel5
            // 
            this.panel5.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel5.Location = new System.Drawing.Point(0, 69);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(10, 492);
            this.panel5.TabIndex = 1;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(161, 69);
            this.panel2.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(83)))), ((int)(((byte)(79)))));
            this.label2.Location = new System.Drawing.Point(37, 38);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(106, 25);
            this.label2.TabIndex = 1;
            this.label2.Text = "EXPERTISE";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(83)))), ((int)(((byte)(79)))));
            this.label4.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(9, 8);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(123, 25);
            this.label4.TabIndex = 2;
            this.label4.Text = "ESMERALDA";
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.guna2ContainerControl1);
            this.panel3.Controls.Add(this.panel4);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(161, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1023, 52);
            this.panel3.TabIndex = 1;
            this.panel3.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panel3_MouseDown);
            // 
            // guna2ContainerControl1
            // 
            this.guna2ContainerControl1.BorderRadius = 10;
            this.guna2ContainerControl1.Controls.Add(this.iconButton2);
            this.guna2ContainerControl1.Controls.Add(this.txtRecherche);
            this.guna2ContainerControl1.Location = new System.Drawing.Point(18, 16);
            this.guna2ContainerControl1.Name = "guna2ContainerControl1";
            this.guna2ContainerControl1.Size = new System.Drawing.Size(406, 31);
            this.guna2ContainerControl1.TabIndex = 1;
            this.guna2ContainerControl1.Text = "guna2ContainerControl1";
            // 
            // iconButton2
            // 
            this.iconButton2.BackColor = System.Drawing.Color.White;
            this.iconButton2.FlatAppearance.BorderSize = 0;
            this.iconButton2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconButton2.IconChar = FontAwesome.Sharp.IconChar.Search;
            this.iconButton2.IconColor = System.Drawing.Color.Black;
            this.iconButton2.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButton2.IconSize = 25;
            this.iconButton2.Location = new System.Drawing.Point(3, 5);
            this.iconButton2.Name = "iconButton2";
            this.iconButton2.Size = new System.Drawing.Size(39, 23);
            this.iconButton2.TabIndex = 5;
            this.iconButton2.UseVisualStyleBackColor = false;
            // 
            // txtRecherche
            // 
            this.txtRecherche.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtRecherche.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtRecherche.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRecherche.Location = new System.Drawing.Point(46, 8);
            this.txtRecherche.Name = "txtRecherche";
            this.txtRecherche.Size = new System.Drawing.Size(335, 14);
            this.txtRecherche.TabIndex = 0;
            this.txtRecherche.Text = "Recherche ...";
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.guna2ControlBox1);
            this.panel4.Controls.Add(this.guna2CircleButton1);
            this.panel4.Controls.Add(this.iconButton1);
            this.panel4.Controls.Add(this.label1);
            this.panel4.Controls.Add(this.label3);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel4.Location = new System.Drawing.Point(832, 0);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(191, 52);
            this.panel4.TabIndex = 0;
            // 
            // guna2ControlBox1
            // 
            this.guna2ControlBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.guna2ControlBox1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(152)))), ((int)(((byte)(166)))));
            this.guna2ControlBox1.IconColor = System.Drawing.Color.White;
            this.guna2ControlBox1.Location = new System.Drawing.Point(164, 1);
            this.guna2ControlBox1.Name = "guna2ControlBox1";
            this.guna2ControlBox1.Size = new System.Drawing.Size(27, 14);
            this.guna2ControlBox1.TabIndex = 6;
            // 
            // guna2CircleButton1
            // 
            this.guna2CircleButton1.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2CircleButton1.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2CircleButton1.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2CircleButton1.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2CircleButton1.FillColor = System.Drawing.Color.Silver;
            this.guna2CircleButton1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.guna2CircleButton1.ForeColor = System.Drawing.Color.White;
            this.guna2CircleButton1.Image = global::GestionFacturation.Properties.Resources.profile;
            this.guna2CircleButton1.Location = new System.Drawing.Point(39, 14);
            this.guna2CircleButton1.Name = "guna2CircleButton1";
            this.guna2CircleButton1.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.guna2CircleButton1.Size = new System.Drawing.Size(32, 29);
            this.guna2CircleButton1.TabIndex = 5;
            // 
            // iconButton1
            // 
            this.iconButton1.FlatAppearance.BorderSize = 0;
            this.iconButton1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconButton1.IconChar = FontAwesome.Sharp.IconChar.Bell;
            this.iconButton1.IconColor = System.Drawing.Color.Black;
            this.iconButton1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButton1.IconSize = 25;
            this.iconButton1.Location = new System.Drawing.Point(5, 18);
            this.iconButton1.Name = "iconButton1";
            this.iconButton1.Size = new System.Drawing.Size(39, 23);
            this.iconButton1.TabIndex = 4;
            this.iconButton1.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Light", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(86, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(57, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Comptable";
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(76, 12);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(81, 13);
            this.label3.TabIndex = 3;
            this.label3.Text = "Administateur";
            // 
            // panelDesktop
            // 
            this.panelDesktop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDesktop.Location = new System.Drawing.Point(161, 52);
            this.panelDesktop.Name = "panelDesktop";
            this.panelDesktop.Size = new System.Drawing.Size(1023, 509);
            this.panelDesktop.TabIndex = 2;
            // 
            // FMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(248)))), ((int)(((byte)(246)))));
            this.ClientSize = new System.Drawing.Size(1184, 561);
            this.Controls.Add(this.panelDesktop);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panelMenu);
            this.MinimumSize = new System.Drawing.Size(1200, 600);
            this.Name = "FMenu";
            this.Text = "FMenu";
            this.Load += new System.EventHandler(this.FMenu_Load);
            this.panelMenu.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.guna2ContainerControl1.ResumeLayout(false);
            this.guna2ContainerControl1.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelMenu;
        private Guna.UI2.WinForms.Guna2Button guna2Button1;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
        private Guna.UI2.WinForms.Guna2Button btnClient;
        private Guna.UI2.WinForms.Guna2Button btnExportEtat;
        private Guna.UI2.WinForms.Guna2Button btnRelance;
        private Guna.UI2.WinForms.Guna2Button btnFacture;
        private Guna.UI2.WinForms.Guna2Button btnPresta;
        private FontAwesome.Sharp.IconButton btnQt;
        private FontAwesome.Sharp.IconButton iconButton1;
        private System.Windows.Forms.Label label3;
        private Guna.UI2.WinForms.Guna2CircleButton guna2CircleButton1;
        private Guna.UI2.WinForms.Guna2ContainerControl guna2ContainerControl1;
        private System.Windows.Forms.Label label1;
        private FontAwesome.Sharp.IconButton iconButton2;
        private System.Windows.Forms.TextBox txtRecherche;
        private System.Windows.Forms.Panel panelDesktop;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private Guna.UI2.WinForms.Guna2ControlBox guna2ControlBox1;
    }
}