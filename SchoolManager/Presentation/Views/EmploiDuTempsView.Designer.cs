namespace SchoolManager.Presentation
{
    partial class EmploiDuTempsView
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
            grilleJour = new DataGridViewTextBoxColumn();
            grilleHoraire = new DataGridViewTextBoxColumn();
            grilleClasse = new DataGridViewTextBoxColumn();
            grilleMatiere = new DataGridViewTextBoxColumn();
            grilleEnseignant = new DataGridViewTextBoxColumn();
            grilleSalle = new DataGridViewTextBoxColumn();
            grille = new DataGridView();
            sousTitre7 = new Label();
            etiquetteChoixEnseignement = new Label();
            choixEnseignement = new ComboBox();
            etiquetteChoixJour = new Label();
            choixJour = new ComboBox();
            etiquetteChampDebut = new Label();
            champDebut = new TextBox();
            etiquetteChampFin = new Label();
            champFin = new TextBox();
            etiquetteChampSalle = new Label();
            champSalle = new TextBox();
            boutonAjouter = new Button();
            boutonSupprimer = new Button();
            panneauDroite = new Panel();
            titre = new Label();
            ((System.ComponentModel.ISupportInitialize)grille).BeginInit();
            panneauDroite.SuspendLayout();
            SuspendLayout();
            // 
            // grilleJour
            // 
            grilleJour.DataPropertyName = "NomJour";
            grilleJour.FillWeight = 90F;
            grilleJour.HeaderText = "Jour";
            grilleJour.Name = "grilleJour";
            // 
            // grilleHoraire
            // 
            grilleHoraire.DataPropertyName = "Horaire";
            grilleHoraire.FillWeight = 120F;
            grilleHoraire.HeaderText = "Horaire";
            grilleHoraire.Name = "grilleHoraire";
            // 
            // grilleClasse
            // 
            grilleClasse.DataPropertyName = "NomClasse";
            grilleClasse.FillWeight = 70F;
            grilleClasse.HeaderText = "Classe";
            grilleClasse.Name = "grilleClasse";
            // 
            // grilleMatiere
            // 
            grilleMatiere.DataPropertyName = "NomMatiere";
            grilleMatiere.FillWeight = 130F;
            grilleMatiere.HeaderText = "Matière";
            grilleMatiere.Name = "grilleMatiere";
            // 
            // grilleEnseignant
            // 
            grilleEnseignant.DataPropertyName = "NomEnseignant";
            grilleEnseignant.FillWeight = 130F;
            grilleEnseignant.HeaderText = "Enseignant";
            grilleEnseignant.Name = "grilleEnseignant";
            // 
            // grilleSalle
            // 
            grilleSalle.DataPropertyName = "Salle";
            grilleSalle.FillWeight = 70F;
            grilleSalle.HeaderText = "Salle";
            grilleSalle.Name = "grilleSalle";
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
            grille.Columns.AddRange(new DataGridViewColumn[] { grilleJour, grilleHoraire, grilleClasse, grilleMatiere, grilleEnseignant, grilleSalle });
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
            // sousTitre7
            // 
            sousTitre7.AutoSize = true;
            sousTitre7.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            sousTitre7.ForeColor = Color.FromArgb(31, 58, 95);
            sousTitre7.Location = new Point(16, 12);
            sousTitre7.Name = "sousTitre7";
            sousTitre7.Text = "Nouvelle séance";
            // 
            // etiquetteChoixEnseignement
            // 
            etiquetteChoixEnseignement.AutoSize = true;
            etiquetteChoixEnseignement.Location = new Point(16, 42);
            etiquetteChoixEnseignement.Name = "etiquetteChoixEnseignement";
            etiquetteChoixEnseignement.Text = "Enseignement";
            // 
            // choixEnseignement
            // 
            choixEnseignement.DropDownStyle = ComboBoxStyle.DropDownList;
            choixEnseignement.Location = new Point(16, 61);
            choixEnseignement.Name = "choixEnseignement";
            choixEnseignement.Size = new Size(280, 25);
            // 
            // etiquetteChoixJour
            // 
            etiquetteChoixJour.AutoSize = true;
            etiquetteChoixJour.Location = new Point(16, 94);
            etiquetteChoixJour.Name = "etiquetteChoixJour";
            etiquetteChoixJour.Text = "Jour";
            // 
            // choixJour
            // 
            choixJour.DropDownStyle = ComboBoxStyle.DropDownList;
            choixJour.Location = new Point(16, 113);
            choixJour.Name = "choixJour";
            choixJour.Size = new Size(280, 25);
            // 
            // etiquetteChampDebut
            // 
            etiquetteChampDebut.AutoSize = true;
            etiquetteChampDebut.Location = new Point(16, 146);
            etiquetteChampDebut.Name = "etiquetteChampDebut";
            etiquetteChampDebut.Text = "Heure de début (hh:mm)";
            // 
            // champDebut
            // 
            champDebut.Location = new Point(16, 165);
            champDebut.Name = "champDebut";
            champDebut.Size = new Size(280, 25);
            // 
            // etiquetteChampFin
            // 
            etiquetteChampFin.AutoSize = true;
            etiquetteChampFin.Location = new Point(16, 198);
            etiquetteChampFin.Name = "etiquetteChampFin";
            etiquetteChampFin.Text = "Heure de fin (hh:mm)";
            // 
            // champFin
            // 
            champFin.Location = new Point(16, 217);
            champFin.Name = "champFin";
            champFin.Size = new Size(280, 25);
            // 
            // etiquetteChampSalle
            // 
            etiquetteChampSalle.AutoSize = true;
            etiquetteChampSalle.Location = new Point(16, 250);
            etiquetteChampSalle.Name = "etiquetteChampSalle";
            etiquetteChampSalle.Text = "Salle";
            // 
            // champSalle
            // 
            champSalle.Location = new Point(16, 269);
            champSalle.Name = "champSalle";
            champSalle.Size = new Size(280, 25);
            // 
            // boutonAjouter
            // 
            boutonAjouter.BackColor = Color.SteelBlue;
            boutonAjouter.FlatAppearance.BorderSize = 0;
            boutonAjouter.FlatStyle = FlatStyle.Flat;
            boutonAjouter.ForeColor = Color.White;
            boutonAjouter.Location = new Point(16, 308);
            boutonAjouter.Name = "boutonAjouter";
            boutonAjouter.Size = new Size(90, 32);
            boutonAjouter.Text = "Ajouter";
            boutonAjouter.UseVisualStyleBackColor = false;
            // 
            // boutonSupprimer
            // 
            boutonSupprimer.BackColor = Color.Firebrick;
            boutonSupprimer.FlatAppearance.BorderSize = 0;
            boutonSupprimer.FlatStyle = FlatStyle.Flat;
            boutonSupprimer.ForeColor = Color.White;
            boutonSupprimer.Location = new Point(114, 308);
            boutonSupprimer.Name = "boutonSupprimer";
            boutonSupprimer.Size = new Size(140, 32);
            boutonSupprimer.Text = "Supprimer la séance";
            boutonSupprimer.UseVisualStyleBackColor = false;
            // 
            // panneauDroite
            // 
            panneauDroite.AutoScroll = true;
            panneauDroite.BackColor = Color.White;
            panneauDroite.Controls.Add(sousTitre7);
            panneauDroite.Controls.Add(etiquetteChoixEnseignement);
            panneauDroite.Controls.Add(choixEnseignement);
            panneauDroite.Controls.Add(etiquetteChoixJour);
            panneauDroite.Controls.Add(choixJour);
            panneauDroite.Controls.Add(etiquetteChampDebut);
            panneauDroite.Controls.Add(champDebut);
            panneauDroite.Controls.Add(etiquetteChampFin);
            panneauDroite.Controls.Add(champFin);
            panneauDroite.Controls.Add(etiquetteChampSalle);
            panneauDroite.Controls.Add(champSalle);
            panneauDroite.Controls.Add(boutonAjouter);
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
            titre.Text = "Emploi du temps";
            // 
            // EmploiDuTempsView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(grille);
            Controls.Add(panneauDroite);
            Controls.Add(titre);
            Name = "EmploiDuTempsView";
            Size = new Size(900, 600);
            ((System.ComponentModel.ISupportInitialize)grille).EndInit();
            panneauDroite.ResumeLayout(false);
            panneauDroite.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridViewTextBoxColumn grilleJour;
        private DataGridViewTextBoxColumn grilleHoraire;
        private DataGridViewTextBoxColumn grilleClasse;
        private DataGridViewTextBoxColumn grilleMatiere;
        private DataGridViewTextBoxColumn grilleEnseignant;
        private DataGridViewTextBoxColumn grilleSalle;
        private DataGridView grille;
        private Label sousTitre7;
        private Label etiquetteChoixEnseignement;
        private ComboBox choixEnseignement;
        private Label etiquetteChoixJour;
        private ComboBox choixJour;
        private Label etiquetteChampDebut;
        private TextBox champDebut;
        private Label etiquetteChampFin;
        private TextBox champFin;
        private Label etiquetteChampSalle;
        private TextBox champSalle;
        private Button boutonAjouter;
        private Button boutonSupprimer;
        private Panel panneauDroite;
        private Label titre;
    }
}
