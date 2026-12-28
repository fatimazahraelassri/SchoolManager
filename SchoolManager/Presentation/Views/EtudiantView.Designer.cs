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
            grille = new Grille();
            champCritere = new TextBox();
            boutonRechercher = new BoutonArrondi();
            panneauHaut = new PanneauChamps();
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
            boutonEnregistrer = new BoutonArrondi();
            boutonNouveau = new BoutonArrondi();
            boutonSupprimer = new BoutonArrondi();
            sousTitre25 = new Label();
            etiquetteDossier = new Label();
            etiquetteChoixClasse = new Label();
            choixClasse = new ComboBox();
            boutonInscrire = new BoutonArrondi();
            panneauDroite = new Carte();
            separateur = new Panel();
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
            grille.Columns.AddRange(new DataGridViewColumn[] { grilleMatricule, grilleNom, grillePrenom, grilleClasse });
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
            // champCritere
            // 
            champCritere.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            champCritere.BorderStyle = BorderStyle.None;
            champCritere.Font = new Font("Segoe UI", 10.5F);
            champCritere.Location = new Point(14, 9);
            champCritere.PlaceholderText = "Rechercher un étudiant…";
            champCritere.Name = "champCritere";
            champCritere.Size = new Size(428, 19);
            // 
            // boutonRechercher
            // 
            boutonRechercher.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            boutonRechercher.BackColor = Color.FromArgb(15, 118, 110);
            boutonRechercher.FlatAppearance.BorderSize = 0;
            boutonRechercher.FlatStyle = FlatStyle.Flat;
            boutonRechercher.ForeColor = Color.White;
            boutonRechercher.Location = new Point(460, 0);
            boutonRechercher.Name = "boutonRechercher";
            boutonRechercher.Size = new Size(110, 36);
            boutonRechercher.Text = "Rechercher";
            boutonRechercher.UseVisualStyleBackColor = false;
            // 
            // panneauHaut
            // 
            panneauHaut.Controls.Add(champCritere);
            panneauHaut.Controls.Add(boutonRechercher);
            panneauHaut.Dock = DockStyle.Top;
            panneauHaut.Name = "panneauHaut";
            panneauHaut.Size = new Size(570, 48);
            // 
            // etiquetteChampMatricule
            // 
            etiquetteChampMatricule.AutoSize = true;
            etiquetteChampMatricule.Location = new Point(18, 16);
            etiquetteChampMatricule.Name = "etiquetteChampMatricule";
            etiquetteChampMatricule.Text = "Matricule";
            // 
            // champMatricule
            // 
            champMatricule.BorderStyle = BorderStyle.None;
            champMatricule.Font = new Font("Segoe UI", 10.5F);
            champMatricule.Location = new Point(33, 41);
            champMatricule.Name = "champMatricule";
            champMatricule.Size = new Size(322, 19);
            // 
            // etiquetteChampNom
            // 
            etiquetteChampNom.AutoSize = true;
            etiquetteChampNom.Location = new Point(18, 72);
            etiquetteChampNom.Name = "etiquetteChampNom";
            etiquetteChampNom.Text = "Nom";
            // 
            // champNom
            // 
            champNom.BorderStyle = BorderStyle.None;
            champNom.Font = new Font("Segoe UI", 10.5F);
            champNom.Location = new Point(33, 97);
            champNom.Name = "champNom";
            champNom.Size = new Size(322, 19);
            // 
            // etiquetteChampPrenom
            // 
            etiquetteChampPrenom.AutoSize = true;
            etiquetteChampPrenom.Location = new Point(18, 128);
            etiquetteChampPrenom.Name = "etiquetteChampPrenom";
            etiquetteChampPrenom.Text = "Prénom";
            // 
            // champPrenom
            // 
            champPrenom.BorderStyle = BorderStyle.None;
            champPrenom.Font = new Font("Segoe UI", 10.5F);
            champPrenom.Location = new Point(33, 153);
            champPrenom.Name = "champPrenom";
            champPrenom.Size = new Size(322, 19);
            // 
            // etiquetteChampNaissance
            // 
            etiquetteChampNaissance.AutoSize = true;
            etiquetteChampNaissance.Location = new Point(18, 184);
            etiquetteChampNaissance.Name = "etiquetteChampNaissance";
            etiquetteChampNaissance.Text = "Date de naissance";
            // 
            // champNaissance
            // 
            champNaissance.Format = DateTimePickerFormat.Short;
            champNaissance.Font = new Font("Segoe UI", 10.5F);
            champNaissance.Location = new Point(29, 205);
            champNaissance.Name = "champNaissance";
            champNaissance.Size = new Size(332, 26);
            // 
            // etiquetteChampTelephone
            // 
            etiquetteChampTelephone.AutoSize = true;
            etiquetteChampTelephone.Location = new Point(18, 240);
            etiquetteChampTelephone.Name = "etiquetteChampTelephone";
            etiquetteChampTelephone.Text = "Téléphone";
            // 
            // champTelephone
            // 
            champTelephone.BorderStyle = BorderStyle.None;
            champTelephone.Font = new Font("Segoe UI", 10.5F);
            champTelephone.Location = new Point(33, 265);
            champTelephone.Name = "champTelephone";
            champTelephone.Size = new Size(322, 19);
            // 
            // etiquetteChampEmail
            // 
            etiquetteChampEmail.AutoSize = true;
            etiquetteChampEmail.Location = new Point(18, 296);
            etiquetteChampEmail.Name = "etiquetteChampEmail";
            etiquetteChampEmail.Text = "Email";
            // 
            // champEmail
            // 
            champEmail.BorderStyle = BorderStyle.None;
            champEmail.Font = new Font("Segoe UI", 10.5F);
            champEmail.Location = new Point(33, 321);
            champEmail.Name = "champEmail";
            champEmail.Size = new Size(322, 19);
            // 
            // etiquetteChampAdresse
            // 
            etiquetteChampAdresse.AutoSize = true;
            etiquetteChampAdresse.Location = new Point(18, 352);
            etiquetteChampAdresse.Name = "etiquetteChampAdresse";
            etiquetteChampAdresse.Text = "Adresse";
            // 
            // champAdresse
            // 
            champAdresse.BorderStyle = BorderStyle.None;
            champAdresse.Font = new Font("Segoe UI", 10.5F);
            champAdresse.Location = new Point(33, 377);
            champAdresse.Name = "champAdresse";
            champAdresse.Size = new Size(322, 19);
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
            // sousTitre25
            // 
            sousTitre25.AutoSize = true;
            sousTitre25.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            sousTitre25.ForeColor = Color.FromArgb(19, 78, 74);
            sousTitre25.Location = new Point(17, 462);
            sousTitre25.Name = "sousTitre25";
            sousTitre25.Text = "Dossier et inscription";
            // 
            // etiquetteDossier
            // 
            etiquetteDossier.Size = new Size(344, 54);
            etiquetteDossier.Location = new Point(18, 490);
            etiquetteDossier.Name = "etiquetteDossier";
            etiquetteDossier.Text = "";
            // 
            // etiquetteChoixClasse
            // 
            etiquetteChoixClasse.AutoSize = true;
            etiquetteChoixClasse.Location = new Point(18, 548);
            etiquetteChoixClasse.Name = "etiquetteChoixClasse";
            etiquetteChoixClasse.Text = "Inscrire dans la classe (année active)";
            // 
            // choixClasse
            // 
            choixClasse.DropDownStyle = ComboBoxStyle.DropDownList;
            choixClasse.Font = new Font("Segoe UI", 10.5F);
            choixClasse.Location = new Point(29, 569);
            choixClasse.Name = "choixClasse";
            choixClasse.Size = new Size(332, 26);
            // 
            // boutonInscrire
            // 
            boutonInscrire.BackColor = Color.FromArgb(15, 118, 110);
            boutonInscrire.FlatAppearance.BorderSize = 0;
            boutonInscrire.FlatStyle = FlatStyle.Flat;
            boutonInscrire.ForeColor = Color.White;
            boutonInscrire.Location = new Point(20, 610);
            boutonInscrire.Name = "boutonInscrire";
            boutonInscrire.Size = new Size(111, 36);
            boutonInscrire.Text = "Inscrire";
            boutonInscrire.UseVisualStyleBackColor = false;
            // 
            // panneauDroite
            // 
            panneauDroite.AutoScroll = true;
            panneauDroite.AutoScrollMargin = new Size(0, 10);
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
            titre.Text = "Étudiants";
            // 
            // EtudiantView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(grille);
            Controls.Add(panneauHaut);
            Controls.Add(separateur);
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
        private PanneauChamps panneauHaut;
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
        private Carte panneauDroite;
        private Panel separateur;
        private Label titre;
    }
}
