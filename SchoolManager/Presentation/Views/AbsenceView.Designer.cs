namespace SchoolManager.Presentation
{
    partial class AbsenceView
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
            grilleDate = new DataGridViewTextBoxColumn();
            grilleHeure = new DataGridViewTextBoxColumn();
            grilleDuree = new DataGridViewTextBoxColumn();
            grilleMatiere = new DataGridViewTextBoxColumn();
            grilleJustifiee = new DataGridViewCheckBoxColumn();
            grilleMotif = new DataGridViewTextBoxColumn();
            grille = new DataGridView();
            etiquetteChoixEnseignement = new Label();
            choixEnseignement = new ComboBox();
            etiquetteChoixEtudiant = new Label();
            choixEtudiant = new ComboBox();
            panneauHaut = new Panel();
            etiquetteChampDate = new Label();
            champDate = new DateTimePicker();
            etiquetteChampHeure = new Label();
            champHeure = new TextBox();
            etiquetteChampDuree = new Label();
            champDuree = new TextBox();
            etiquetteChampMotif = new Label();
            champMotif = new TextBox();
            boutonSaisir = new Button();
            boutonModifier = new Button();
            boutonJustifier = new Button();
            boutonSupprimer = new Button();
            panneauDroite = new Panel();
            titre = new Label();
            ((System.ComponentModel.ISupportInitialize)grille).BeginInit();
            panneauHaut.SuspendLayout();
            panneauDroite.SuspendLayout();
            SuspendLayout();
            // 
            // grilleDate
            // 
            grilleDate.DataPropertyName = "Date";
            dataGridViewCellStyle1.Format = "dd/MM/yyyy";
            grilleDate.DefaultCellStyle = dataGridViewCellStyle1;
            grilleDate.FillWeight = 100F;
            grilleDate.HeaderText = "Date";
            grilleDate.Name = "grilleDate";
            // 
            // grilleHeure
            // 
            grilleHeure.DataPropertyName = "HeureDebut";
            dataGridViewCellStyle2.Format = @"hh\:mm";
            grilleHeure.DefaultCellStyle = dataGridViewCellStyle2;
            grilleHeure.FillWeight = 70F;
            grilleHeure.HeaderText = "Heure";
            grilleHeure.Name = "grilleHeure";
            // 
            // grilleDuree
            // 
            grilleDuree.DataPropertyName = "DureeMinutes";
            grilleDuree.FillWeight = 70F;
            grilleDuree.HeaderText = "Minutes";
            grilleDuree.Name = "grilleDuree";
            // 
            // grilleMatiere
            // 
            grilleMatiere.DataPropertyName = "NomMatiere";
            grilleMatiere.FillWeight = 130F;
            grilleMatiere.HeaderText = "Matière";
            grilleMatiere.Name = "grilleMatiere";
            // 
            // grilleJustifiee
            // 
            grilleJustifiee.DataPropertyName = "Justifiee";
            grilleJustifiee.FillWeight = 70F;
            grilleJustifiee.HeaderText = "Justifiée";
            grilleJustifiee.Name = "grilleJustifiee";
            // 
            // grilleMotif
            // 
            grilleMotif.DataPropertyName = "Motif";
            grilleMotif.FillWeight = 150F;
            grilleMotif.HeaderText = "Motif";
            grilleMotif.Name = "grilleMotif";
            // 
            // grille
            // 
            grille.AllowUserToAddRows = false;
            grille.AllowUserToDeleteRows = false;
            grille.AllowUserToResizeRows = false;
            grille.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grille.BackgroundColor = Color.White;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(232, 238, 246);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(232, 238, 246);
            grille.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            grille.ColumnHeadersHeight = 34;
            grille.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grille.Columns.AddRange(new DataGridViewColumn[] { grilleDate, grilleHeure, grilleDuree, grilleMatiere, grilleJustifiee, grilleMotif });
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(207, 224, 245);
            dataGridViewCellStyle4.SelectionForeColor = Color.Black;
            grille.DefaultCellStyle = dataGridViewCellStyle4;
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
            // etiquetteChoixEnseignement
            // 
            etiquetteChoixEnseignement.AutoSize = true;
            etiquetteChoixEnseignement.Location = new Point(16, 0);
            etiquetteChoixEnseignement.Name = "etiquetteChoixEnseignement";
            etiquetteChoixEnseignement.Text = "Enseignement";
            // 
            // choixEnseignement
            // 
            choixEnseignement.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            choixEnseignement.DropDownStyle = ComboBoxStyle.DropDownList;
            choixEnseignement.Location = new Point(16, 19);
            choixEnseignement.Name = "choixEnseignement";
            choixEnseignement.Size = new Size(538, 25);
            // 
            // etiquetteChoixEtudiant
            // 
            etiquetteChoixEtudiant.AutoSize = true;
            etiquetteChoixEtudiant.Location = new Point(16, 52);
            etiquetteChoixEtudiant.Name = "etiquetteChoixEtudiant";
            etiquetteChoixEtudiant.Text = "Étudiant";
            // 
            // choixEtudiant
            // 
            choixEtudiant.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            choixEtudiant.DropDownStyle = ComboBoxStyle.DropDownList;
            choixEtudiant.Location = new Point(16, 71);
            choixEtudiant.Name = "choixEtudiant";
            choixEtudiant.Size = new Size(538, 25);
            // 
            // panneauHaut
            // 
            panneauHaut.Controls.Add(etiquetteChoixEnseignement);
            panneauHaut.Controls.Add(choixEnseignement);
            panneauHaut.Controls.Add(etiquetteChoixEtudiant);
            panneauHaut.Controls.Add(choixEtudiant);
            panneauHaut.Dock = DockStyle.Top;
            panneauHaut.Name = "panneauHaut";
            panneauHaut.Size = new Size(570, 104);
            // 
            // etiquetteChampDate
            // 
            etiquetteChampDate.AutoSize = true;
            etiquetteChampDate.Location = new Point(16, 12);
            etiquetteChampDate.Name = "etiquetteChampDate";
            etiquetteChampDate.Text = "Date";
            // 
            // champDate
            // 
            champDate.Format = DateTimePickerFormat.Short;
            champDate.Location = new Point(16, 31);
            champDate.Name = "champDate";
            champDate.Size = new Size(280, 25);
            // 
            // etiquetteChampHeure
            // 
            etiquetteChampHeure.AutoSize = true;
            etiquetteChampHeure.Location = new Point(16, 64);
            etiquetteChampHeure.Name = "etiquetteChampHeure";
            etiquetteChampHeure.Text = "Heure de début (hh:mm)";
            // 
            // champHeure
            // 
            champHeure.Location = new Point(16, 83);
            champHeure.Name = "champHeure";
            champHeure.Size = new Size(280, 25);
            // 
            // etiquetteChampDuree
            // 
            etiquetteChampDuree.AutoSize = true;
            etiquetteChampDuree.Location = new Point(16, 116);
            etiquetteChampDuree.Name = "etiquetteChampDuree";
            etiquetteChampDuree.Text = "Durée (minutes)";
            // 
            // champDuree
            // 
            champDuree.Location = new Point(16, 135);
            champDuree.Name = "champDuree";
            champDuree.Size = new Size(280, 25);
            // 
            // etiquetteChampMotif
            // 
            etiquetteChampMotif.AutoSize = true;
            etiquetteChampMotif.Location = new Point(16, 168);
            etiquetteChampMotif.Name = "etiquetteChampMotif";
            etiquetteChampMotif.Text = "Motif";
            // 
            // champMotif
            // 
            champMotif.Location = new Point(16, 187);
            champMotif.Name = "champMotif";
            champMotif.Size = new Size(280, 25);
            // 
            // boutonSaisir
            // 
            boutonSaisir.BackColor = Color.SteelBlue;
            boutonSaisir.FlatAppearance.BorderSize = 0;
            boutonSaisir.FlatStyle = FlatStyle.Flat;
            boutonSaisir.ForeColor = Color.White;
            boutonSaisir.Location = new Point(16, 226);
            boutonSaisir.Name = "boutonSaisir";
            boutonSaisir.Size = new Size(150, 32);
            boutonSaisir.Text = "Enregistrer l'absence";
            boutonSaisir.UseVisualStyleBackColor = false;
            // 
            // boutonModifier
            // 
            boutonModifier.BackColor = Color.SteelBlue;
            boutonModifier.FlatAppearance.BorderSize = 0;
            boutonModifier.FlatStyle = FlatStyle.Flat;
            boutonModifier.ForeColor = Color.White;
            boutonModifier.Location = new Point(174, 226);
            boutonModifier.Name = "boutonModifier";
            boutonModifier.Size = new Size(84, 32);
            boutonModifier.Text = "Modifier";
            boutonModifier.UseVisualStyleBackColor = false;
            // 
            // boutonJustifier
            // 
            boutonJustifier.BackColor = Color.SteelBlue;
            boutonJustifier.FlatAppearance.BorderSize = 0;
            boutonJustifier.FlatStyle = FlatStyle.Flat;
            boutonJustifier.ForeColor = Color.White;
            boutonJustifier.Location = new Point(16, 264);
            boutonJustifier.Name = "boutonJustifier";
            boutonJustifier.Size = new Size(84, 32);
            boutonJustifier.Text = "Justifier";
            boutonJustifier.UseVisualStyleBackColor = false;
            // 
            // boutonSupprimer
            // 
            boutonSupprimer.BackColor = Color.Firebrick;
            boutonSupprimer.FlatAppearance.BorderSize = 0;
            boutonSupprimer.FlatStyle = FlatStyle.Flat;
            boutonSupprimer.ForeColor = Color.White;
            boutonSupprimer.Location = new Point(108, 264);
            boutonSupprimer.Name = "boutonSupprimer";
            boutonSupprimer.Size = new Size(84, 32);
            boutonSupprimer.Text = "Supprimer";
            boutonSupprimer.UseVisualStyleBackColor = false;
            // 
            // panneauDroite
            // 
            panneauDroite.AutoScroll = true;
            panneauDroite.BackColor = Color.White;
            panneauDroite.Controls.Add(etiquetteChampDate);
            panneauDroite.Controls.Add(champDate);
            panneauDroite.Controls.Add(etiquetteChampHeure);
            panneauDroite.Controls.Add(champHeure);
            panneauDroite.Controls.Add(etiquetteChampDuree);
            panneauDroite.Controls.Add(champDuree);
            panneauDroite.Controls.Add(etiquetteChampMotif);
            panneauDroite.Controls.Add(champMotif);
            panneauDroite.Controls.Add(boutonSaisir);
            panneauDroite.Controls.Add(boutonModifier);
            panneauDroite.Controls.Add(boutonJustifier);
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
            titre.Text = "Absences";
            // 
            // AbsenceView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(grille);
            Controls.Add(panneauHaut);
            Controls.Add(panneauDroite);
            Controls.Add(titre);
            Name = "AbsenceView";
            Size = new Size(900, 600);
            ((System.ComponentModel.ISupportInitialize)grille).EndInit();
            panneauHaut.ResumeLayout(false);
            panneauDroite.ResumeLayout(false);
            panneauHaut.PerformLayout();
            panneauDroite.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridViewTextBoxColumn grilleDate;
        private DataGridViewTextBoxColumn grilleHeure;
        private DataGridViewTextBoxColumn grilleDuree;
        private DataGridViewTextBoxColumn grilleMatiere;
        private DataGridViewCheckBoxColumn grilleJustifiee;
        private DataGridViewTextBoxColumn grilleMotif;
        private DataGridView grille;
        private Label etiquetteChoixEnseignement;
        private ComboBox choixEnseignement;
        private Label etiquetteChoixEtudiant;
        private ComboBox choixEtudiant;
        private Panel panneauHaut;
        private Label etiquetteChampDate;
        private DateTimePicker champDate;
        private Label etiquetteChampHeure;
        private TextBox champHeure;
        private Label etiquetteChampDuree;
        private TextBox champDuree;
        private Label etiquetteChampMotif;
        private TextBox champMotif;
        private Button boutonSaisir;
        private Button boutonModifier;
        private Button boutonJustifier;
        private Button boutonSupprimer;
        private Panel panneauDroite;
        private Label titre;
    }
}
