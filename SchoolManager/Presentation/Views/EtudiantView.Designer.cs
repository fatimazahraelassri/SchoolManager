namespace SchoolManager.Presentation
{
    partial class EtudiantView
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
            grilleMatricule = new DataGridViewTextBoxColumn();
            grilleNom = new DataGridViewTextBoxColumn();
            grillePrenom = new DataGridViewTextBoxColumn();
            grilleClasse = new DataGridViewTextBoxColumn();
            grille = new DataGridView();
            champCritere = new TextBox();
            boutonRechercher = new Button();
            panneauHaut = new Panel();
            etiquetteChampMatricule = new Label();
            champMatricule = new TextBox();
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
            etiquetteChampAdresse = new Label();
            champAdresse = new TextBox();
            boutonEnregistrer = new Button();
            boutonNouveau = new Button();
            boutonSupprimer = new Button();
            sousTitre25 = new Label();
            etiquetteDossier = new Label();
            etiquetteChoixClasse = new Label();
            choixClasse = new ComboBox();
            boutonInscrire = new Button();
            panneauDroite = new Panel();
            titre = new Label();
            ((System.ComponentModel.ISupportInitialize)grille).BeginInit();
            panneauHaut.SuspendLayout();
            panneauDroite.SuspendLayout();
            SuspendLayout();
            // 
            // grilleMatricule
            // 
            grilleMatricule.DataPropertyName = "Matricule";
            grilleMatricule.FillWeight = 100F;
            grilleMatricule.HeaderText = "Matricule";
            grilleMatricule.Name = "grilleMatricule";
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
            // grilleClasse
            // 
            grilleClasse.DataPropertyName = "ClasseActuelle";
            grilleClasse.FillWeight = 80F;
            grilleClasse.HeaderText = "Classe";
            grilleClasse.Name = "grilleClasse";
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
            grille.Columns.AddRange(new DataGridViewColumn[] { grilleMatricule, grilleNom, grillePrenom, grilleClasse });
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
            // champCritere
            // 
            champCritere.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            champCritere.Location = new Point(0, 4);
            champCritere.Name = "champCritere";
            champCritere.Size = new Size(448, 25);
            // 
            // boutonRechercher
            // 
            boutonRechercher.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            boutonRechercher.BackColor = Color.SteelBlue;
            boutonRechercher.FlatAppearance.BorderSize = 0;
            boutonRechercher.FlatStyle = FlatStyle.Flat;
            boutonRechercher.ForeColor = Color.White;
            boutonRechercher.Location = new Point(456, 0);
            boutonRechercher.Name = "boutonRechercher";
            boutonRechercher.Size = new Size(98, 32);
            boutonRechercher.Text = "Rechercher";
            boutonRechercher.UseVisualStyleBackColor = false;
            // 
            // panneauHaut
            // 
            panneauHaut.Controls.Add(champCritere);
            panneauHaut.Controls.Add(boutonRechercher);
            panneauHaut.Dock = DockStyle.Top;
            panneauHaut.Name = "panneauHaut";
            panneauHaut.Size = new Size(570, 42);
            // 
            // etiquetteChampMatricule
            // 
            etiquetteChampMatricule.AutoSize = true;
            etiquetteChampMatricule.Location = new Point(16, 12);
            etiquetteChampMatricule.Name = "etiquetteChampMatricule";
            etiquetteChampMatricule.Text = "Matricule";
            // 
            // champMatricule
            // 
            champMatricule.Location = new Point(16, 31);
            champMatricule.Name = "champMatricule";
            champMatricule.Size = new Size(280, 25);
            // 
            // etiquetteChampNom
            // 
            etiquetteChampNom.AutoSize = true;
            etiquetteChampNom.Location = new Point(16, 64);
            etiquetteChampNom.Name = "etiquetteChampNom";
            etiquetteChampNom.Text = "Nom";
            // 
            // champNom
            // 
            champNom.Location = new Point(16, 83);
            champNom.Name = "champNom";
            champNom.Size = new Size(280, 25);
            // 
            // etiquetteChampPrenom
            // 
            etiquetteChampPrenom.AutoSize = true;
            etiquetteChampPrenom.Location = new Point(16, 116);
            etiquetteChampPrenom.Name = "etiquetteChampPrenom";
            etiquetteChampPrenom.Text = "Prénom";
            // 
            // champPrenom
            // 
            champPrenom.Location = new Point(16, 135);
            champPrenom.Name = "champPrenom";
            champPrenom.Size = new Size(280, 25);
            // 
            // etiquetteChampNaissance
            // 
            etiquetteChampNaissance.AutoSize = true;
            etiquetteChampNaissance.Location = new Point(16, 168);
            etiquetteChampNaissance.Name = "etiquetteChampNaissance";
            etiquetteChampNaissance.Text = "Date de naissance";
            // 
            // champNaissance
            // 
            champNaissance.Format = DateTimePickerFormat.Short;
            champNaissance.Location = new Point(16, 187);
            champNaissance.Name = "champNaissance";
            champNaissance.Size = new Size(280, 25);
            // 
            // etiquetteChampTelephone
            // 
            etiquetteChampTelephone.AutoSize = true;
            etiquetteChampTelephone.Location = new Point(16, 220);
            etiquetteChampTelephone.Name = "etiquetteChampTelephone";
            etiquetteChampTelephone.Text = "Téléphone";
            // 
            // champTelephone
            // 
            champTelephone.Location = new Point(16, 239);
            champTelephone.Name = "champTelephone";
            champTelephone.Size = new Size(280, 25);
            // 
            // etiquetteChampEmail
            // 
            etiquetteChampEmail.AutoSize = true;
            etiquetteChampEmail.Location = new Point(16, 272);
            etiquetteChampEmail.Name = "etiquetteChampEmail";
            etiquetteChampEmail.Text = "Email";
            // 
            // champEmail
            // 
            champEmail.Location = new Point(16, 291);
            champEmail.Name = "champEmail";
            champEmail.Size = new Size(280, 25);
            // 
            // etiquetteChampAdresse
            // 
            etiquetteChampAdresse.AutoSize = true;
            etiquetteChampAdresse.Location = new Point(16, 324);
            etiquetteChampAdresse.Name = "etiquetteChampAdresse";
            etiquetteChampAdresse.Text = "Adresse";
            // 
            // champAdresse
            // 
            champAdresse.Location = new Point(16, 343);
            champAdresse.Name = "champAdresse";
            champAdresse.Size = new Size(280, 25);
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
            // sousTitre25
            // 
            sousTitre25.AutoSize = true;
            sousTitre25.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            sousTitre25.ForeColor = Color.FromArgb(31, 58, 95);
            sousTitre25.Location = new Point(16, 426);
            sousTitre25.Name = "sousTitre25";
            sousTitre25.Text = "Dossier et inscription";
            // 
            // etiquetteDossier
            // 
            etiquetteDossier.Size = new Size(280, 54);
            etiquetteDossier.Location = new Point(16, 456);
            etiquetteDossier.Name = "etiquetteDossier";
            etiquetteDossier.Text = "";
            // 
            // etiquetteChoixClasse
            // 
            etiquetteChoixClasse.AutoSize = true;
            etiquetteChoixClasse.Location = new Point(16, 518);
            etiquetteChoixClasse.Name = "etiquetteChoixClasse";
            etiquetteChoixClasse.Text = "Inscrire dans la classe (année active)";
            // 
            // choixClasse
            // 
            choixClasse.DropDownStyle = ComboBoxStyle.DropDownList;
            choixClasse.Location = new Point(16, 537);
            choixClasse.Name = "choixClasse";
            choixClasse.Size = new Size(280, 25);
            // 
            // boutonInscrire
            // 
            boutonInscrire.BackColor = Color.SteelBlue;
            boutonInscrire.FlatAppearance.BorderSize = 0;
            boutonInscrire.FlatStyle = FlatStyle.Flat;
            boutonInscrire.ForeColor = Color.White;
            boutonInscrire.Location = new Point(16, 576);
            boutonInscrire.Name = "boutonInscrire";
            boutonInscrire.Size = new Size(90, 32);
            boutonInscrire.Text = "Inscrire";
            boutonInscrire.UseVisualStyleBackColor = false;
            // 
            // panneauDroite
            // 
            panneauDroite.AutoScroll = true;
            panneauDroite.BackColor = Color.White;
            panneauDroite.Controls.Add(etiquetteChampMatricule);
            panneauDroite.Controls.Add(champMatricule);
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
            panneauDroite.Controls.Add(etiquetteChampAdresse);
            panneauDroite.Controls.Add(champAdresse);
            panneauDroite.Controls.Add(boutonEnregistrer);
            panneauDroite.Controls.Add(boutonNouveau);
            panneauDroite.Controls.Add(boutonSupprimer);
            panneauDroite.Controls.Add(sousTitre25);
            panneauDroite.Controls.Add(etiquetteDossier);
            panneauDroite.Controls.Add(etiquetteChoixClasse);
            panneauDroite.Controls.Add(choixClasse);
            panneauDroite.Controls.Add(boutonInscrire);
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
            titre.Text = "Étudiants";
            // 
            // EtudiantView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(grille);
            Controls.Add(panneauHaut);
            Controls.Add(panneauDroite);
            Controls.Add(titre);
            Name = "EtudiantView";
            Size = new Size(900, 600);
            ((System.ComponentModel.ISupportInitialize)grille).EndInit();
            panneauHaut.ResumeLayout(false);
            panneauDroite.ResumeLayout(false);
            panneauHaut.PerformLayout();
            panneauDroite.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridViewTextBoxColumn grilleMatricule;
        private DataGridViewTextBoxColumn grilleNom;
        private DataGridViewTextBoxColumn grillePrenom;
        private DataGridViewTextBoxColumn grilleClasse;
        private DataGridView grille;
        private TextBox champCritere;
        private Button boutonRechercher;
        private Panel panneauHaut;
        private Label etiquetteChampMatricule;
        private TextBox champMatricule;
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
        private Label etiquetteChampAdresse;
        private TextBox champAdresse;
        private Button boutonEnregistrer;
        private Button boutonNouveau;
        private Button boutonSupprimer;
        private Label sousTitre25;
        private Label etiquetteDossier;
        private Label etiquetteChoixClasse;
        private ComboBox choixClasse;
        private Button boutonInscrire;
        private Panel panneauDroite;
        private Label titre;
    }
}
