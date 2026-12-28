namespace SchoolManager.Presentation
{
    partial class ClasseView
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
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            grilleClassesNom = new DataGridViewTextBoxColumn();
            grilleClassesNiveau = new DataGridViewTextBoxColumn();
            grilleClassesCapacite = new DataGridViewTextBoxColumn();
            grilleClasses = new Grille();
            sousTitreEnseignements = new Label();
            grilleEnseignementsMatiere = new DataGridViewTextBoxColumn();
            grilleEnseignementsEnseignant = new DataGridViewTextBoxColumn();
            grilleEnseignementsVolume = new DataGridViewTextBoxColumn();
            grilleEnseignements = new Grille();
            boutonRetirer = new BoutonArrondi();
            tableau = new TableLayoutPanel();
            etiquetteAnnee = new Label();
            choixAnnee = new ComboBox();
            boutonActiver = new BoutonArrondi();
            champNouvelleAnnee = new TextBox();
            boutonCreerAnnee = new BoutonArrondi();
            panneauHaut = new PanneauChamps();
            sousTitre17 = new Label();
            etiquetteChampNom = new Label();
            champNom = new TextBox();
            etiquetteChampNiveau = new Label();
            champNiveau = new TextBox();
            etiquetteChampCapacite = new Label();
            champCapacite = new TextBox();
            boutonEnregistrer = new BoutonArrondi();
            boutonNouveau = new BoutonArrondi();
            boutonSupprimer = new BoutonArrondi();
            sousTitre27 = new Label();
            etiquetteChoixEnseignant = new Label();
            choixEnseignant = new ComboBox();
            etiquetteChoixMatiere = new Label();
            choixMatiere = new ComboBox();
            etiquetteChampVolume = new Label();
            champVolume = new TextBox();
            boutonAffecter = new BoutonArrondi();
            panneauDroite = new Carte();
            separateur = new Panel();
            titre = new Label();
            ((System.ComponentModel.ISupportInitialize)grilleClasses).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grilleEnseignements).BeginInit();
            tableau.SuspendLayout();
            panneauHaut.SuspendLayout();
            panneauDroite.SuspendLayout();
            SuspendLayout();
            // 
            // grilleClassesNom
            // 
            grilleClassesNom.DataPropertyName = "Nom";
            grilleClassesNom.FillWeight = 100F;
            grilleClassesNom.HeaderText = "Classe";
            grilleClassesNom.Name = "grilleClassesNom";
            // 
            // grilleClassesNiveau
            // 
            grilleClassesNiveau.DataPropertyName = "Niveau";
            grilleClassesNiveau.FillWeight = 100F;
            grilleClassesNiveau.HeaderText = "Niveau";
            grilleClassesNiveau.Name = "grilleClassesNiveau";
            // 
            // grilleClassesCapacite
            // 
            grilleClassesCapacite.DataPropertyName = "Capacite";
            grilleClassesCapacite.FillWeight = 100F;
            grilleClassesCapacite.HeaderText = "Capacité";
            grilleClassesCapacite.Name = "grilleClassesCapacite";
            // 
            // grilleClasses
            // 
            grilleClasses.AllowUserToAddRows = false;
            grilleClasses.AllowUserToDeleteRows = false;
            grilleClasses.AllowUserToResizeRows = false;
            grilleClasses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grilleClasses.BackgroundColor = Color.White;
            grilleClasses.BorderStyle = BorderStyle.None;
            grilleClasses.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grilleClasses.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(226, 242, 239);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.Padding = new Padding(8, 0, 0, 0);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(226, 242, 239);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(19, 78, 74);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(19, 78, 74);
            grilleClasses.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            grilleClasses.ColumnHeadersHeight = 38;
            grilleClasses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grilleClasses.Columns.AddRange(new DataGridViewColumn[] { grilleClassesNom, grilleClassesNiveau, grilleClassesCapacite });
            dataGridViewCellStyle2.Padding = new Padding(8, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(204, 235, 229);
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            grilleClasses.DefaultCellStyle = dataGridViewCellStyle2;
            grilleClasses.Dock = DockStyle.Fill;
            grilleClasses.EnableHeadersVisualStyles = false;
            grilleClasses.GridColor = Color.FromArgb(226, 236, 234);
            grilleClasses.MultiSelect = false;
            grilleClasses.Name = "grilleClasses";
            grilleClasses.ReadOnly = true;
            grilleClasses.RowHeadersVisible = false;
            grilleClasses.RowTemplate.Height = 34;
            grilleClasses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            // 
            // sousTitreEnseignements
            // 
            sousTitreEnseignements.AutoSize = true;
            sousTitreEnseignements.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            sousTitreEnseignements.ForeColor = Color.FromArgb(19, 78, 74);
            sousTitreEnseignements.Location = new Point(0, 0);
            sousTitreEnseignements.Name = "sousTitreEnseignements";
            sousTitreEnseignements.Text = "Enseignements de la classe sélectionnée";
            // 
            // grilleEnseignementsMatiere
            // 
            grilleEnseignementsMatiere.DataPropertyName = "NomMatiere";
            grilleEnseignementsMatiere.FillWeight = 100F;
            grilleEnseignementsMatiere.HeaderText = "Matière";
            grilleEnseignementsMatiere.Name = "grilleEnseignementsMatiere";
            // 
            // grilleEnseignementsEnseignant
            // 
            grilleEnseignementsEnseignant.DataPropertyName = "NomEnseignant";
            grilleEnseignementsEnseignant.FillWeight = 100F;
            grilleEnseignementsEnseignant.HeaderText = "Enseignant";
            grilleEnseignementsEnseignant.Name = "grilleEnseignementsEnseignant";
            // 
            // grilleEnseignementsVolume
            // 
            grilleEnseignementsVolume.DataPropertyName = "VolumeHoraire";
            grilleEnseignementsVolume.FillWeight = 100F;
            grilleEnseignementsVolume.HeaderText = "Volume horaire";
            grilleEnseignementsVolume.Name = "grilleEnseignementsVolume";
            // 
            // grilleEnseignements
            // 
            grilleEnseignements.AllowUserToAddRows = false;
            grilleEnseignements.AllowUserToDeleteRows = false;
            grilleEnseignements.AllowUserToResizeRows = false;
            grilleEnseignements.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grilleEnseignements.BackgroundColor = Color.White;
            grilleEnseignements.BorderStyle = BorderStyle.None;
            grilleEnseignements.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grilleEnseignements.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(226, 242, 239);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle3.Padding = new Padding(8, 0, 0, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(226, 242, 239);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(19, 78, 74);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(19, 78, 74);
            grilleEnseignements.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            grilleEnseignements.ColumnHeadersHeight = 38;
            grilleEnseignements.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grilleEnseignements.Columns.AddRange(new DataGridViewColumn[] { grilleEnseignementsMatiere, grilleEnseignementsEnseignant, grilleEnseignementsVolume });
            dataGridViewCellStyle4.Padding = new Padding(8, 0, 0, 0);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(204, 235, 229);
            dataGridViewCellStyle4.SelectionForeColor = Color.Black;
            grilleEnseignements.DefaultCellStyle = dataGridViewCellStyle4;
            grilleEnseignements.Dock = DockStyle.Fill;
            grilleEnseignements.EnableHeadersVisualStyles = false;
            grilleEnseignements.GridColor = Color.FromArgb(226, 236, 234);
            grilleEnseignements.MultiSelect = false;
            grilleEnseignements.Name = "grilleEnseignements";
            grilleEnseignements.ReadOnly = true;
            grilleEnseignements.RowHeadersVisible = false;
            grilleEnseignements.RowTemplate.Height = 34;
            grilleEnseignements.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            // 
            // boutonRetirer
            // 
            boutonRetirer.BackColor = Color.Firebrick;
            boutonRetirer.FlatAppearance.BorderSize = 0;
            boutonRetirer.FlatStyle = FlatStyle.Flat;
            boutonRetirer.ForeColor = Color.White;
            boutonRetirer.Location = new Point(3, 3);
            boutonRetirer.Name = "boutonRetirer";
            boutonRetirer.Size = new Size(160, 36);
            boutonRetirer.Text = "Retirer l'affectation";
            boutonRetirer.UseVisualStyleBackColor = false;
            // 
            // tableau
            // 
            tableau.ColumnCount = 1;
            tableau.RowCount = 4;
            tableau.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableau.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableau.Controls.Add(grilleClasses, 0, 0);
            tableau.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            tableau.Controls.Add(sousTitreEnseignements, 0, 1);
            tableau.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableau.Controls.Add(grilleEnseignements, 0, 2);
            tableau.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tableau.Controls.Add(boutonRetirer, 0, 3);
            tableau.Dock = DockStyle.Fill;
            tableau.Name = "tableau";
            // 
            // etiquetteAnnee
            // 
            etiquetteAnnee.AutoSize = true;
            etiquetteAnnee.Location = new Point(0, 10);
            etiquetteAnnee.Name = "etiquetteAnnee";
            etiquetteAnnee.Text = "Année scolaire";
            // 
            // choixAnnee
            // 
            choixAnnee.DropDownStyle = ComboBoxStyle.DropDownList;
            choixAnnee.Font = new Font("Segoe UI", 10.5F);
            choixAnnee.Location = new Point(107, 5);
            choixAnnee.Name = "choixAnnee";
            choixAnnee.Size = new Size(100, 26);
            // 
            // boutonActiver
            // 
            boutonActiver.BackColor = Color.FromArgb(15, 118, 110);
            boutonActiver.FlatAppearance.BorderSize = 0;
            boutonActiver.FlatStyle = FlatStyle.Flat;
            boutonActiver.ForeColor = Color.White;
            boutonActiver.Location = new Point(218, 0);
            boutonActiver.Name = "boutonActiver";
            boutonActiver.Size = new Size(62, 36);
            boutonActiver.Text = "Activer";
            boutonActiver.UseVisualStyleBackColor = false;
            // 
            // champNouvelleAnnee
            // 
            champNouvelleAnnee.BorderStyle = BorderStyle.None;
            champNouvelleAnnee.Font = new Font("Segoe UI", 9.5F);
            champNouvelleAnnee.Location = new Point(303, 9);
            champNouvelleAnnee.Name = "champNouvelleAnnee";
            champNouvelleAnnee.Size = new Size(74, 19);
            champNouvelleAnnee.PlaceholderText = "2027-2028";
            // 
            // boutonCreerAnnee
            // 
            boutonCreerAnnee.BackColor = Color.FromArgb(15, 118, 110);
            boutonCreerAnnee.FlatAppearance.BorderSize = 0;
            boutonCreerAnnee.FlatStyle = FlatStyle.Flat;
            boutonCreerAnnee.ForeColor = Color.White;
            boutonCreerAnnee.Location = new Point(394, 0);
            boutonCreerAnnee.Name = "boutonCreerAnnee";
            boutonCreerAnnee.Size = new Size(102, 36);
            boutonCreerAnnee.Text = "Créer l'année";
            boutonCreerAnnee.UseVisualStyleBackColor = false;
            // 
            // panneauHaut
            // 
            panneauHaut.Controls.Add(etiquetteAnnee);
            panneauHaut.Controls.Add(choixAnnee);
            panneauHaut.Controls.Add(boutonActiver);
            panneauHaut.Controls.Add(champNouvelleAnnee);
            panneauHaut.Controls.Add(boutonCreerAnnee);
            panneauHaut.Dock = DockStyle.Top;
            panneauHaut.Name = "panneauHaut";
            panneauHaut.Size = new Size(570, 48);
            // 
            // sousTitre17
            // 
            sousTitre17.AutoSize = true;
            sousTitre17.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            sousTitre17.ForeColor = Color.FromArgb(19, 78, 74);
            sousTitre17.Location = new Point(17, 16);
            sousTitre17.Name = "sousTitre17";
            sousTitre17.Text = "Classe";
            // 
            // etiquetteChampNom
            // 
            etiquetteChampNom.AutoSize = true;
            etiquetteChampNom.Location = new Point(18, 44);
            etiquetteChampNom.Name = "etiquetteChampNom";
            etiquetteChampNom.Text = "Nom";
            // 
            // champNom
            // 
            champNom.BorderStyle = BorderStyle.None;
            champNom.Font = new Font("Segoe UI", 10.5F);
            champNom.Location = new Point(33, 69);
            champNom.Name = "champNom";
            champNom.Size = new Size(322, 19);
            // 
            // etiquetteChampNiveau
            // 
            etiquetteChampNiveau.AutoSize = true;
            etiquetteChampNiveau.Location = new Point(18, 100);
            etiquetteChampNiveau.Name = "etiquetteChampNiveau";
            etiquetteChampNiveau.Text = "Niveau";
            // 
            // champNiveau
            // 
            champNiveau.BorderStyle = BorderStyle.None;
            champNiveau.Font = new Font("Segoe UI", 10.5F);
            champNiveau.Location = new Point(33, 125);
            champNiveau.Name = "champNiveau";
            champNiveau.Size = new Size(322, 19);
            // 
            // etiquetteChampCapacite
            // 
            etiquetteChampCapacite.AutoSize = true;
            etiquetteChampCapacite.Location = new Point(18, 156);
            etiquetteChampCapacite.Name = "etiquetteChampCapacite";
            etiquetteChampCapacite.Text = "Capacité";
            // 
            // champCapacite
            // 
            champCapacite.BorderStyle = BorderStyle.None;
            champCapacite.Font = new Font("Segoe UI", 10.5F);
            champCapacite.Location = new Point(33, 181);
            champCapacite.Name = "champCapacite";
            champCapacite.Size = new Size(322, 19);
            // 
            // boutonEnregistrer
            // 
            boutonEnregistrer.BackColor = Color.FromArgb(15, 118, 110);
            boutonEnregistrer.FlatAppearance.BorderSize = 0;
            boutonEnregistrer.FlatStyle = FlatStyle.Flat;
            boutonEnregistrer.ForeColor = Color.White;
            boutonEnregistrer.Location = new Point(20, 218);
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
            boutonNouveau.Location = new Point(153, 218);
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
            boutonSupprimer.Location = new Point(261, 218);
            boutonSupprimer.Name = "boutonSupprimer";
            boutonSupprimer.Size = new Size(103, 36);
            boutonSupprimer.Text = "Supprimer";
            boutonSupprimer.UseVisualStyleBackColor = false;
            // 
            // sousTitre27
            // 
            sousTitre27.AutoSize = true;
            sousTitre27.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            sousTitre27.ForeColor = Color.FromArgb(19, 78, 74);
            sousTitre27.Location = new Point(17, 266);
            sousTitre27.Name = "sousTitre27";
            sousTitre27.Text = "Affecter un enseignant";
            // 
            // etiquetteChoixEnseignant
            // 
            etiquetteChoixEnseignant.AutoSize = true;
            etiquetteChoixEnseignant.Location = new Point(18, 294);
            etiquetteChoixEnseignant.Name = "etiquetteChoixEnseignant";
            etiquetteChoixEnseignant.Text = "Enseignant";
            // 
            // choixEnseignant
            // 
            choixEnseignant.DropDownStyle = ComboBoxStyle.DropDownList;
            choixEnseignant.Font = new Font("Segoe UI", 10.5F);
            choixEnseignant.Location = new Point(29, 315);
            choixEnseignant.Name = "choixEnseignant";
            choixEnseignant.Size = new Size(332, 26);
            // 
            // etiquetteChoixMatiere
            // 
            etiquetteChoixMatiere.AutoSize = true;
            etiquetteChoixMatiere.Location = new Point(18, 350);
            etiquetteChoixMatiere.Name = "etiquetteChoixMatiere";
            etiquetteChoixMatiere.Text = "Matière";
            // 
            // choixMatiere
            // 
            choixMatiere.DropDownStyle = ComboBoxStyle.DropDownList;
            choixMatiere.Font = new Font("Segoe UI", 10.5F);
            choixMatiere.Location = new Point(29, 371);
            choixMatiere.Name = "choixMatiere";
            choixMatiere.Size = new Size(332, 26);
            // 
            // etiquetteChampVolume
            // 
            etiquetteChampVolume.AutoSize = true;
            etiquetteChampVolume.Location = new Point(18, 406);
            etiquetteChampVolume.Name = "etiquetteChampVolume";
            etiquetteChampVolume.Text = "Volume horaire (heures)";
            // 
            // champVolume
            // 
            champVolume.BorderStyle = BorderStyle.None;
            champVolume.Font = new Font("Segoe UI", 10.5F);
            champVolume.Location = new Point(33, 431);
            champVolume.Name = "champVolume";
            champVolume.Size = new Size(322, 19);
            // 
            // boutonAffecter
            // 
            boutonAffecter.BackColor = Color.FromArgb(15, 118, 110);
            boutonAffecter.FlatAppearance.BorderSize = 0;
            boutonAffecter.FlatStyle = FlatStyle.Flat;
            boutonAffecter.ForeColor = Color.White;
            boutonAffecter.Location = new Point(20, 468);
            boutonAffecter.Name = "boutonAffecter";
            boutonAffecter.Size = new Size(172, 36);
            boutonAffecter.Text = "Affecter à la classe";
            boutonAffecter.UseVisualStyleBackColor = false;
            // 
            // panneauDroite
            // 
            panneauDroite.AutoScroll = true;
            panneauDroite.AutoScrollMargin = new Size(0, 10);
            panneauDroite.BackColor = Color.White;
            panneauDroite.Controls.Add(sousTitre17);
            panneauDroite.Controls.Add(etiquetteChampNom);
            panneauDroite.Controls.Add(champNom);
            panneauDroite.Controls.Add(etiquetteChampNiveau);
            panneauDroite.Controls.Add(champNiveau);
            panneauDroite.Controls.Add(etiquetteChampCapacite);
            panneauDroite.Controls.Add(champCapacite);
            panneauDroite.Controls.Add(boutonEnregistrer);
            panneauDroite.Controls.Add(boutonNouveau);
            panneauDroite.Controls.Add(boutonSupprimer);
            panneauDroite.Controls.Add(sousTitre27);
            panneauDroite.Controls.Add(etiquetteChoixEnseignant);
            panneauDroite.Controls.Add(choixEnseignant);
            panneauDroite.Controls.Add(etiquetteChoixMatiere);
            panneauDroite.Controls.Add(choixMatiere);
            panneauDroite.Controls.Add(etiquetteChampVolume);
            panneauDroite.Controls.Add(champVolume);
            panneauDroite.Controls.Add(boutonAffecter);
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
            titre.Text = "Classes, années et affectations";
            // 
            // ClasseView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableau);
            Controls.Add(panneauHaut);
            Controls.Add(separateur);
            Controls.Add(panneauDroite);
            Controls.Add(titre);
            Name = "ClasseView";
            Size = new Size(900, 600);
            ((System.ComponentModel.ISupportInitialize)grilleClasses).EndInit();
            ((System.ComponentModel.ISupportInitialize)grilleEnseignements).EndInit();
            tableau.ResumeLayout(false);
            panneauHaut.ResumeLayout(false);
            panneauDroite.ResumeLayout(false);
            tableau.PerformLayout();
            panneauHaut.PerformLayout();
            panneauDroite.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridViewTextBoxColumn grilleClassesNom;
        private DataGridViewTextBoxColumn grilleClassesNiveau;
        private DataGridViewTextBoxColumn grilleClassesCapacite;
        private DataGridView grilleClasses;
        private Label sousTitreEnseignements;
        private DataGridViewTextBoxColumn grilleEnseignementsMatiere;
        private DataGridViewTextBoxColumn grilleEnseignementsEnseignant;
        private DataGridViewTextBoxColumn grilleEnseignementsVolume;
        private DataGridView grilleEnseignements;
        private Button boutonRetirer;
        private TableLayoutPanel tableau;
        private Label etiquetteAnnee;
        private ComboBox choixAnnee;
        private Button boutonActiver;
        private TextBox champNouvelleAnnee;
        private Button boutonCreerAnnee;
        private PanneauChamps panneauHaut;
        private Label sousTitre17;
        private Label etiquetteChampNom;
        private TextBox champNom;
        private Label etiquetteChampNiveau;
        private TextBox champNiveau;
        private Label etiquetteChampCapacite;
        private TextBox champCapacite;
        private Button boutonEnregistrer;
        private Button boutonNouveau;
        private Button boutonSupprimer;
        private Label sousTitre27;
        private Label etiquetteChoixEnseignant;
        private ComboBox choixEnseignant;
        private Label etiquetteChoixMatiere;
        private ComboBox choixMatiere;
        private Label etiquetteChampVolume;
        private TextBox champVolume;
        private Button boutonAffecter;
        private Carte panneauDroite;
        private Panel separateur;
        private Label titre;
    }
}
