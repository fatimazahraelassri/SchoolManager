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
            grille = new DataGridView();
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
            boutonEnregistrer = new Button();
            boutonNouveau = new Button();
            boutonSupprimer = new Button();
            panneauDroite = new Panel();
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
            dataGridViewCellStyle1.BackColor = Color.FromArgb(232, 238, 246);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(232, 238, 246);
            grille.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            grille.ColumnHeadersHeight = 34;
            grille.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grille.Columns.AddRange(new DataGridViewColumn[] { grilleNom, grillePrenom, grilleSpecialite, grilleTelephone });
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(207, 224, 245);
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            grille.DefaultCellStyle = dataGridViewCellStyle2;
            grille.Dock = DockStyle.Fill;
            grille.EnableHeadersVisualStyles = false;
            grille.GridColor = Color.FromArgb(229, 233, 240);
            grille.MultiSelect = false;
            grille.Name = "grille";
            grille.ReadOnly = true;
            grille.RowHeadersVisible = false;
            grille.RowTemplate.Height = 30;
            grille.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            // 
            // etiquetteChampNom
            // 
            etiquetteChampNom.AutoSize = true;
            etiquetteChampNom.Location = new Point(16, 12);
            etiquetteChampNom.Name = "etiquetteChampNom";
            etiquetteChampNom.Text = "Nom";
            // 
            // champNom
            // 
            champNom.Location = new Point(16, 31);
            champNom.Name = "champNom";
            champNom.Size = new Size(280, 25);
            // 
            // etiquetteChampPrenom
            // 
            etiquetteChampPrenom.AutoSize = true;
            etiquetteChampPrenom.Location = new Point(16, 64);
            etiquetteChampPrenom.Name = "etiquetteChampPrenom";
            etiquetteChampPrenom.Text = "Prénom";
            // 
            // champPrenom
            // 
            champPrenom.Location = new Point(16, 83);
            champPrenom.Name = "champPrenom";
            champPrenom.Size = new Size(280, 25);
            // 
            // etiquetteChampNaissance
            // 
            etiquetteChampNaissance.AutoSize = true;
            etiquetteChampNaissance.Location = new Point(16, 116);
            etiquetteChampNaissance.Name = "etiquetteChampNaissance";
            etiquetteChampNaissance.Text = "Date de naissance";
            // 
            // champNaissance
            // 
            champNaissance.Format = DateTimePickerFormat.Short;
            champNaissance.Location = new Point(16, 135);
            champNaissance.Name = "champNaissance";
            champNaissance.Size = new Size(280, 25);
            // 
            // etiquetteChampTelephone
            // 
            etiquetteChampTelephone.AutoSize = true;
            etiquetteChampTelephone.Location = new Point(16, 168);
            etiquetteChampTelephone.Name = "etiquetteChampTelephone";
            etiquetteChampTelephone.Text = "Téléphone";
            // 
            // champTelephone
            // 
            champTelephone.Location = new Point(16, 187);
            champTelephone.Name = "champTelephone";
            champTelephone.Size = new Size(280, 25);
            // 
            // etiquetteChampEmail
            // 
            etiquetteChampEmail.AutoSize = true;
            etiquetteChampEmail.Location = new Point(16, 220);
            etiquetteChampEmail.Name = "etiquetteChampEmail";
            etiquetteChampEmail.Text = "Email";
            // 
            // champEmail
            // 
            champEmail.Location = new Point(16, 239);
            champEmail.Name = "champEmail";
            champEmail.Size = new Size(280, 25);
            // 
            // etiquetteChampSpecialite
            // 
            etiquetteChampSpecialite.AutoSize = true;
            etiquetteChampSpecialite.Location = new Point(16, 272);
            etiquetteChampSpecialite.Name = "etiquetteChampSpecialite";
            etiquetteChampSpecialite.Text = "Spécialité";
            // 
            // champSpecialite
            // 
            champSpecialite.Location = new Point(16, 291);
            champSpecialite.Name = "champSpecialite";
            champSpecialite.Size = new Size(280, 25);
            // 
            // etiquetteChampEmbauche
            // 
            etiquetteChampEmbauche.AutoSize = true;
            etiquetteChampEmbauche.Location = new Point(16, 324);
            etiquetteChampEmbauche.Name = "etiquetteChampEmbauche";
            etiquetteChampEmbauche.Text = "Date d'embauche";
            // 
            // champEmbauche
            // 
            champEmbauche.Format = DateTimePickerFormat.Short;
            champEmbauche.Location = new Point(16, 343);
            champEmbauche.Name = "champEmbauche";
            champEmbauche.Size = new Size(280, 25);
            // 
            // boutonEnregistrer
            // 
            boutonEnregistrer.BackColor = Color.SteelBlue;
            boutonEnregistrer.FlatAppearance.BorderSize = 0;
            boutonEnregistrer.FlatStyle = FlatStyle.Flat;
            boutonEnregistrer.ForeColor = Color.White;
            boutonEnregistrer.Location = new Point(16, 382);
            boutonEnregistrer.Name = "boutonEnregistrer";
            boutonEnregistrer.Size = new Size(100, 32);
            boutonEnregistrer.Text = "Enregistrer";
            boutonEnregistrer.UseVisualStyleBackColor = false;
            // 
            // boutonNouveau
            // 
            boutonNouveau.BackColor = Color.SteelBlue;
            boutonNouveau.FlatAppearance.BorderSize = 0;
            boutonNouveau.FlatStyle = FlatStyle.Flat;
            boutonNouveau.ForeColor = Color.White;
            boutonNouveau.Location = new Point(124, 382);
            boutonNouveau.Name = "boutonNouveau";
            boutonNouveau.Size = new Size(80, 32);
            boutonNouveau.Text = "Nouveau";
            boutonNouveau.UseVisualStyleBackColor = false;
            // 
            // boutonSupprimer
            // 
            boutonSupprimer.BackColor = Color.Firebrick;
            boutonSupprimer.FlatAppearance.BorderSize = 0;
            boutonSupprimer.FlatStyle = FlatStyle.Flat;
            boutonSupprimer.ForeColor = Color.White;
            boutonSupprimer.Location = new Point(212, 382);
            boutonSupprimer.Name = "boutonSupprimer";
            boutonSupprimer.Size = new Size(84, 32);
            boutonSupprimer.Text = "Supprimer";
            boutonSupprimer.UseVisualStyleBackColor = false;
            // 
            // panneauDroite
            // 
            panneauDroite.AutoScroll = true;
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
            panneauDroite.Size = new Size(330, 560);
            // 
            // titre
            // 
            titre.Size = new Size(900, 44);
            titre.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            titre.ForeColor = Color.FromArgb(31, 58, 95);
            titre.Dock = DockStyle.Top;
            titre.Name = "titre";
            titre.Text = "Enseignants";
            // 
            // EnseignantView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(grille);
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
        private Panel panneauDroite;
        private Label titre;
    }
}
