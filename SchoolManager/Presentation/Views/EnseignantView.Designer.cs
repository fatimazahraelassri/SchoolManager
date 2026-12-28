namespace SchoolManager.Presentation
{
    partial class EnseignantView
    {
        /// <summary>Variable nécessaire au concepteur.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Libère les ressources utilisées.</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur :
        /// modifiez l'écran avec le concepteur de Visual Studio.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            grilleNom = new DataGridViewTextBoxColumn();
            grillePrenom = new DataGridViewTextBoxColumn();
            grilleSpecialite = new DataGridViewTextBoxColumn();
            grilleTelephone = new DataGridViewTextBoxColumn();
            grille = new Grille();
            etiquetteChampNom = new Label();
            champNom = new TextBox();
            etiquetteChampPrenom = new Label();
            champPrenom = new TextBox();
            etiquetteChampNaissance = new Label();
            champNaissance = new DateTimePicker();
            etiquetteChampTelephone = new Label();
            champTelephone = new TextBox();
            etiquetteChampEmail = new Label();
            champEmail = new TextBox();
            etiquetteChampSpecialite = new Label();
            champSpecialite = new TextBox();
            etiquetteChampEmbauche = new Label();
            champEmbauche = new DateTimePicker();
            boutonEnregistrer = new BoutonArrondi();
            boutonNouveau = new BoutonArrondi();
            boutonSupprimer = new BoutonArrondi();
            panneauDroite = new Carte();
            separateur = new Panel();
            titre = new Label();
            ((System.ComponentModel.ISupportInitialize)grille).BeginInit();
            panneauDroite.SuspendLayout();
            SuspendLayout();
            // 
            // grilleNom
            // 
            grilleNom.DataPropertyName = "Nom";
            grilleNom.FillWeight = 100F;
            grilleNom.HeaderText = "Nom";
            grilleNom.Name = "grilleNom";
            // 
            // grillePrenom
            // 
            grillePrenom.DataPropertyName = "Prenom";
            grillePrenom.FillWeight = 100F;
            grillePrenom.HeaderText = "Prénom";
            grillePrenom.Name = "grillePrenom";
            // 
            // grilleSpecialite
            // 
            grilleSpecialite.DataPropertyName = "Specialite";
            grilleSpecialite.FillWeight = 100F;
            grilleSpecialite.HeaderText = "Spécialité";
            grilleSpecialite.Name = "grilleSpecialite";
            // 
            // grilleTelephone
            // 
            grilleTelephone.DataPropertyName = "Telephone";
            grilleTelephone.FillWeight = 100F;
            grilleTelephone.HeaderText = "Téléphone";
            grilleTelephone.Name = "grilleTelephone";
            // 
            // grille
            // 
            grille.AllowUserToAddRows = false;
            grille.AllowUserToDeleteRows = false;
            grille.AllowUserToResizeRows = false;
            grille.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grille.BackgroundColor = Color.White;
            grille.BorderStyle = BorderStyle.None;
            grille.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grille.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(226, 242, 239);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.Padding = new Padding(8, 0, 0, 0);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(226, 242, 239);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(19, 78, 74);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(19, 78, 74);
            grille.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            grille.ColumnHeadersHeight = 38;
            grille.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grille.Columns.AddRange(new DataGridViewColumn[] { grilleNom, grillePrenom, grilleSpecialite, grilleTelephone });
            dataGridViewCellStyle2.Padding = new Padding(8, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(204, 235, 229);
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            grille.DefaultCellStyle = dataGridViewCellStyle2;
            grille.Dock = DockStyle.Fill;
            grille.EnableHeadersVisualStyles = false;
            grille.GridColor = Color.FromArgb(226, 236, 234);
            grille.MultiSelect = false;
            grille.Name = "grille";
            grille.ReadOnly = true;
            grille.RowHeadersVisible = false;
            grille.RowTemplate.Height = 34;
            grille.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            // 
            // etiquetteChampNom
            // 
            etiquetteChampNom.AutoSize = true;
            etiquetteChampNom.Location = new Point(18, 16);
            etiquetteChampNom.Name = "etiquetteChampNom";
            etiquetteChampNom.Text = "Nom";
            // 
            // champNom
            // 
            champNom.BorderStyle = BorderStyle.None;
            champNom.Font = new Font("Segoe UI", 10.5F);
            champNom.Location = new Point(33, 41);
            champNom.Name = "champNom";
            champNom.Size = new Size(322, 19);
            // 
            // etiquetteChampPrenom
            // 
            etiquetteChampPrenom.AutoSize = true;
            etiquetteChampPrenom.Location = new Point(18, 72);
            etiquetteChampPrenom.Name = "etiquetteChampPrenom";
            etiquetteChampPrenom.Text = "Prénom";
            // 
            // champPrenom
            // 
            champPrenom.BorderStyle = BorderStyle.None;
            champPrenom.Font = new Font("Segoe UI", 10.5F);
            champPrenom.Location = new Point(33, 97);
            champPrenom.Name = "champPrenom";
            champPrenom.Size = new Size(322, 19);
            // 
            // etiquetteChampNaissance
            // 
            etiquetteChampNaissance.AutoSize = true;
            etiquetteChampNaissance.Location = new Point(18, 128);
            etiquetteChampNaissance.Name = "etiquetteChampNaissance";
            etiquetteChampNaissance.Text = "Date de naissance";
            // 
            // champNaissance
            // 
            champNaissance.Format = DateTimePickerFormat.Short;
            champNaissance.Font = new Font("Segoe UI", 10.5F);
            champNaissance.Location = new Point(29, 149);
            champNaissance.Name = "champNaissance";
            champNaissance.Size = new Size(332, 26);
            // 
            // etiquetteChampTelephone
            // 
            etiquetteChampTelephone.AutoSize = true;
            etiquetteChampTelephone.Location = new Point(18, 184);
            etiquetteChampTelephone.Name = "etiquetteChampTelephone";
            etiquetteChampTelephone.Text = "Téléphone";
            // 
            // champTelephone
            // 
            champTelephone.BorderStyle = BorderStyle.None;
            champTelephone.Font = new Font("Segoe UI", 10.5F);
            champTelephone.Location = new Point(33, 209);
            champTelephone.Name = "champTelephone";
            champTelephone.Size = new Size(322, 19);
            // 
            // etiquetteChampEmail
            // 
            etiquetteChampEmail.AutoSize = true;
            etiquetteChampEmail.Location = new Point(18, 240);
            etiquetteChampEmail.Name = "etiquetteChampEmail";
            etiquetteChampEmail.Text = "Email";
            // 
            // champEmail
            // 
            champEmail.BorderStyle = BorderStyle.None;
            champEmail.Font = new Font("Segoe UI", 10.5F);
            champEmail.Location = new Point(33, 265);
            champEmail.Name = "champEmail";
            champEmail.Size = new Size(322, 19);
            // 
            // etiquetteChampSpecialite
            // 
            etiquetteChampSpecialite.AutoSize = true;
            etiquetteChampSpecialite.Location = new Point(18, 296);
            etiquetteChampSpecialite.Name = "etiquetteChampSpecialite";
            etiquetteChampSpecialite.Text = "Spécialité";
            // 
            // champSpecialite
            // 
            champSpecialite.BorderStyle = BorderStyle.None;
            champSpecialite.Font = new Font("Segoe UI", 10.5F);
            champSpecialite.Location = new Point(33, 321);
            champSpecialite.Name = "champSpecialite";
            champSpecialite.Size = new Size(322, 19);
            // 
            // etiquetteChampEmbauche
            // 
            etiquetteChampEmbauche.AutoSize = true;
            etiquetteChampEmbauche.Location = new Point(18, 352);
            etiquetteChampEmbauche.Name = "etiquetteChampEmbauche";
            etiquetteChampEmbauche.Text = "Date d'embauche";
            // 
            // champEmbauche
            // 
            champEmbauche.Format = DateTimePickerFormat.Short;
            champEmbauche.Font = new Font("Segoe UI", 10.5F);
            champEmbauche.Location = new Point(29, 373);
            champEmbauche.Name = "champEmbauche";
            champEmbauche.Size = new Size(332, 26);
            // 
            // boutonEnregistrer
            // 
            boutonEnregistrer.BackColor = Color.FromArgb(15, 118, 110);
            boutonEnregistrer.FlatAppearance.BorderSize = 0;
            boutonEnregistrer.FlatStyle = FlatStyle.Flat;
            boutonEnregistrer.ForeColor = Color.White;
            boutonEnregistrer.Location = new Point(20, 414);
            boutonEnregistrer.Name = "boutonEnregistrer";
            boutonEnregistrer.Size = new Size(123, 36);
            boutonEnregistrer.Text = "Enregistrer";
            boutonEnregistrer.UseVisualStyleBackColor = false;
            // 
            // boutonNouveau
            // 
            boutonNouveau.BackColor = Color.FromArgb(226, 242, 239);
            boutonNouveau.FlatAppearance.BorderSize = 0;
            boutonNouveau.FlatStyle = FlatStyle.Flat;
            boutonNouveau.ForeColor = Color.FromArgb(15, 118, 110);
            boutonNouveau.Location = new Point(153, 414);
            boutonNouveau.Name = "boutonNouveau";
            boutonNouveau.Size = new Size(98, 36);
            boutonNouveau.Text = "Nouveau";
            boutonNouveau.UseVisualStyleBackColor = false;
            // 
            // boutonSupprimer
            // 
            boutonSupprimer.BackColor = Color.Firebrick;
            boutonSupprimer.FlatAppearance.BorderSize = 0;
            boutonSupprimer.FlatStyle = FlatStyle.Flat;
            boutonSupprimer.ForeColor = Color.White;
            boutonSupprimer.Location = new Point(261, 414);
            boutonSupprimer.Name = "boutonSupprimer";
            boutonSupprimer.Size = new Size(103, 36);
            boutonSupprimer.Text = "Supprimer";
            boutonSupprimer.UseVisualStyleBackColor = false;
            // 
            // panneauDroite
            // 
            panneauDroite.AutoScroll = true;
            panneauDroite.AutoScrollMargin = new Size(0, 10);
            panneauDroite.BackColor = Color.White;
            panneauDroite.Controls.Add(etiquetteChampNom);
            panneauDroite.Controls.Add(champNom);
            panneauDroite.Controls.Add(etiquetteChampPrenom);
            panneauDroite.Controls.Add(champPrenom);
            panneauDroite.Controls.Add(etiquetteChampNaissance);
            panneauDroite.Controls.Add(champNaissance);
            panneauDroite.Controls.Add(etiquetteChampTelephone);
            panneauDroite.Controls.Add(champTelephone);
            panneauDroite.Controls.Add(etiquetteChampEmail);
            panneauDroite.Controls.Add(champEmail);
            panneauDroite.Controls.Add(etiquetteChampSpecialite);
            panneauDroite.Controls.Add(champSpecialite);
            panneauDroite.Controls.Add(etiquetteChampEmbauche);
            panneauDroite.Controls.Add(champEmbauche);
            panneauDroite.Controls.Add(boutonEnregistrer);
            panneauDroite.Controls.Add(boutonNouveau);
            panneauDroite.Controls.Add(boutonSupprimer);
            panneauDroite.Dock = DockStyle.Right;
            panneauDroite.Name = "panneauDroite";
            panneauDroite.Size = new Size(398, 560);
            // 
            // separateur
            // 
            separateur.Dock = DockStyle.Right;
            separateur.Name = "separateur";
            separateur.Size = new Size(16, 560);
            // 
            // titre
            // 
            titre.Size = new Size(900, 44);
            titre.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            titre.ForeColor = Color.FromArgb(19, 78, 74);
            titre.Dock = DockStyle.Top;
            titre.Name = "titre";
            titre.Text = "Enseignants";
            // 
            // EnseignantView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(grille);
            Controls.Add(separateur);
            Controls.Add(panneauDroite);
            Controls.Add(titre);
            Name = "EnseignantView";
            Size = new Size(900, 600);
            ((System.ComponentModel.ISupportInitialize)grille).EndInit();
            panneauDroite.ResumeLayout(false);
            panneauDroite.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridViewTextBoxColumn grilleNom;
        private DataGridViewTextBoxColumn grillePrenom;
        private DataGridViewTextBoxColumn grilleSpecialite;
        private DataGridViewTextBoxColumn grilleTelephone;
        private DataGridView grille;
        private Label etiquetteChampNom;
        private TextBox champNom;
        private Label etiquetteChampPrenom;
        private TextBox champPrenom;
        private Label etiquetteChampNaissance;
        private DateTimePicker champNaissance;
        private Label etiquetteChampTelephone;
        private TextBox champTelephone;
        private Label etiquetteChampEmail;
        private TextBox champEmail;
        private Label etiquetteChampSpecialite;
        private TextBox champSpecialite;
        private Label etiquetteChampEmbauche;
        private DateTimePicker champEmbauche;
        private Button boutonEnregistrer;
        private Button boutonNouveau;
        private Button boutonSupprimer;
        private Carte panneauDroite;
        private Panel separateur;
        private Label titre;
    }
}
