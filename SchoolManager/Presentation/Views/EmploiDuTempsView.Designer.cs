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
            grille = new Grille();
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
            boutonAjouter = new BoutonArrondi();
            boutonSupprimer = new BoutonArrondi();
            panneauDroite = new Carte();
            separateur = new Panel();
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
            grille.Columns.AddRange(new DataGridViewColumn[] { grilleJour, grilleHoraire, grilleClasse, grilleMatiere, grilleEnseignant, grilleSalle });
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
            // sousTitre7
            // 
            sousTitre7.AutoSize = true;
            sousTitre7.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            sousTitre7.ForeColor = Color.FromArgb(19, 78, 74);
            sousTitre7.Location = new Point(17, 16);
            sousTitre7.Name = "sousTitre7";
            sousTitre7.Text = "Nouvelle séance";
            // 
            // etiquetteChoixEnseignement
            // 
            etiquetteChoixEnseignement.AutoSize = true;
            etiquetteChoixEnseignement.Location = new Point(18, 44);
            etiquetteChoixEnseignement.Name = "etiquetteChoixEnseignement";
            etiquetteChoixEnseignement.Text = "Enseignement";
            // 
            // choixEnseignement
            // 
            choixEnseignement.DropDownStyle = ComboBoxStyle.DropDownList;
            choixEnseignement.Font = new Font("Segoe UI", 10.5F);
            choixEnseignement.Location = new Point(29, 65);
            choixEnseignement.Name = "choixEnseignement";
            choixEnseignement.Size = new Size(332, 26);
            // 
            // etiquetteChoixJour
            // 
            etiquetteChoixJour.AutoSize = true;
            etiquetteChoixJour.Location = new Point(18, 100);
            etiquetteChoixJour.Name = "etiquetteChoixJour";
            etiquetteChoixJour.Text = "Jour";
            // 
            // choixJour
            // 
            choixJour.DropDownStyle = ComboBoxStyle.DropDownList;
            choixJour.Font = new Font("Segoe UI", 10.5F);
            choixJour.Location = new Point(29, 121);
            choixJour.Name = "choixJour";
            choixJour.Size = new Size(332, 26);
            // 
            // etiquetteChampDebut
            // 
            etiquetteChampDebut.AutoSize = true;
            etiquetteChampDebut.Location = new Point(18, 156);
            etiquetteChampDebut.Name = "etiquetteChampDebut";
            etiquetteChampDebut.Text = "Heure de début (hh:mm)";
            // 
            // champDebut
            // 
            champDebut.BorderStyle = BorderStyle.None;
            champDebut.Font = new Font("Segoe UI", 10.5F);
            champDebut.Location = new Point(33, 181);
            champDebut.Name = "champDebut";
            champDebut.Size = new Size(322, 19);
            // 
            // etiquetteChampFin
            // 
            etiquetteChampFin.AutoSize = true;
            etiquetteChampFin.Location = new Point(18, 212);
            etiquetteChampFin.Name = "etiquetteChampFin";
            etiquetteChampFin.Text = "Heure de fin (hh:mm)";
            // 
            // champFin
            // 
            champFin.BorderStyle = BorderStyle.None;
            champFin.Font = new Font("Segoe UI", 10.5F);
            champFin.Location = new Point(33, 237);
            champFin.Name = "champFin";
            champFin.Size = new Size(322, 19);
            // 
            // etiquetteChampSalle
            // 
            etiquetteChampSalle.AutoSize = true;
            etiquetteChampSalle.Location = new Point(18, 268);
            etiquetteChampSalle.Name = "etiquetteChampSalle";
            etiquetteChampSalle.Text = "Salle";
            // 
            // champSalle
            // 
            champSalle.BorderStyle = BorderStyle.None;
            champSalle.Font = new Font("Segoe UI", 10.5F);
            champSalle.Location = new Point(33, 293);
            champSalle.Name = "champSalle";
            champSalle.Size = new Size(322, 19);
            // 
            // boutonAjouter
            // 
            boutonAjouter.BackColor = Color.FromArgb(15, 118, 110);
            boutonAjouter.FlatAppearance.BorderSize = 0;
            boutonAjouter.FlatStyle = FlatStyle.Flat;
            boutonAjouter.ForeColor = Color.White;
            boutonAjouter.Location = new Point(20, 330);
            boutonAjouter.Name = "boutonAjouter";
            boutonAjouter.Size = new Size(111, 36);
            boutonAjouter.Text = "Ajouter";
            boutonAjouter.UseVisualStyleBackColor = false;
            // 
            // boutonSupprimer
            // 
            boutonSupprimer.BackColor = Color.Firebrick;
            boutonSupprimer.FlatAppearance.BorderSize = 0;
            boutonSupprimer.FlatStyle = FlatStyle.Flat;
            boutonSupprimer.ForeColor = Color.White;
            boutonSupprimer.Location = new Point(140, 330);
            boutonSupprimer.Name = "boutonSupprimer";
            boutonSupprimer.Size = new Size(172, 36);
            boutonSupprimer.Text = "Supprimer la séance";
            boutonSupprimer.UseVisualStyleBackColor = false;
            // 
            // panneauDroite
            // 
            panneauDroite.AutoScroll = true;
            panneauDroite.AutoScrollMargin = new Size(0, 10);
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
            titre.Text = "Emploi du temps";
            // 
            // EmploiDuTempsView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(grille);
            Controls.Add(separateur);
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
        private Carte panneauDroite;
        private Panel separateur;
        private Label titre;
    }
}
