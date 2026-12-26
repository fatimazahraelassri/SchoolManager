namespace SchoolManager.Presentation
{
    partial class NoteView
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
            grilleEtudiant = new DataGridViewTextBoxColumn();
            grilleSaisie = new DataGridViewTextBoxColumn();
            grille = new DataGridView();
            etiquetteMoyenne = new Label();
            boutonSaisir = new Button();
            boutonSupprimer = new Button();
            panneauBas = new Panel();
            etiquetteChoixEnseignement = new Label();
            choixEnseignement = new ComboBox();
            etiquetteChoixEvaluation = new Label();
            choixEvaluation = new ComboBox();
            panneauHaut = new Panel();
            sousTitre12 = new Label();
            etiquetteChampTitre = new Label();
            champTitre = new TextBox();
            etiquetteChoixPeriode = new Label();
            choixPeriode = new ComboBox();
            etiquetteChampDate = new Label();
            champDate = new DateTimePicker();
            boutonCreer = new Button();
            panneauDroite = new Panel();
            titre = new Label();
            ((System.ComponentModel.ISupportInitialize)grille).BeginInit();
            panneauBas.SuspendLayout();
            panneauHaut.SuspendLayout();
            panneauDroite.SuspendLayout();
            SuspendLayout();
            // 
            // grilleEtudiant
            // 
            grilleEtudiant.DataPropertyName = "NomEtudiant";
            grilleEtudiant.FillWeight = 200F;
            grilleEtudiant.HeaderText = "Étudiant";
            grilleEtudiant.Name = "grilleEtudiant";
            grilleEtudiant.ReadOnly = true;
            // 
            // grilleSaisie
            // 
            grilleSaisie.DataPropertyName = "Saisie";
            grilleSaisie.FillWeight = 100F;
            grilleSaisie.HeaderText = "Note / 20";
            grilleSaisie.Name = "grilleSaisie";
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
            grille.Columns.AddRange(new DataGridViewColumn[] { grilleEtudiant, grilleSaisie });
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(207, 224, 245);
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            grille.DefaultCellStyle = dataGridViewCellStyle2;
            grille.Dock = DockStyle.Fill;
            grille.EditMode = DataGridViewEditMode.EditOnEnter;
            grille.EnableHeadersVisualStyles = false;
            grille.GridColor = Color.FromArgb(229, 233, 240);
            grille.MultiSelect = false;
            grille.Name = "grille";
            grille.RowHeadersVisible = false;
            grille.RowTemplate.Height = 30;
            // 
            // etiquetteMoyenne
            // 
            etiquetteMoyenne.Size = new Size(540, 24);
            etiquetteMoyenne.Location = new Point(16, 0);
            etiquetteMoyenne.Name = "etiquetteMoyenne";
            etiquetteMoyenne.Text = "";
            // 
            // boutonSaisir
            // 
            boutonSaisir.BackColor = Color.SteelBlue;
            boutonSaisir.FlatAppearance.BorderSize = 0;
            boutonSaisir.FlatStyle = FlatStyle.Flat;
            boutonSaisir.ForeColor = Color.White;
            boutonSaisir.Location = new Point(16, 38);
            boutonSaisir.Name = "boutonSaisir";
            boutonSaisir.Size = new Size(150, 32);
            boutonSaisir.Text = "Enregistrer les notes";
            boutonSaisir.UseVisualStyleBackColor = false;
            // 
            // boutonSupprimer
            // 
            boutonSupprimer.BackColor = Color.Firebrick;
            boutonSupprimer.FlatAppearance.BorderSize = 0;
            boutonSupprimer.FlatStyle = FlatStyle.Flat;
            boutonSupprimer.ForeColor = Color.White;
            boutonSupprimer.Location = new Point(174, 38);
            boutonSupprimer.Name = "boutonSupprimer";
            boutonSupprimer.Size = new Size(130, 32);
            boutonSupprimer.Text = "Supprimer la note";
            boutonSupprimer.UseVisualStyleBackColor = false;
            // 
            // panneauBas
            // 
            panneauBas.Controls.Add(etiquetteMoyenne);
            panneauBas.Controls.Add(boutonSaisir);
            panneauBas.Controls.Add(boutonSupprimer);
            panneauBas.Dock = DockStyle.Bottom;
            panneauBas.Name = "panneauBas";
            panneauBas.Size = new Size(570, 82);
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
            // etiquetteChoixEvaluation
            // 
            etiquetteChoixEvaluation.AutoSize = true;
            etiquetteChoixEvaluation.Location = new Point(16, 52);
            etiquetteChoixEvaluation.Name = "etiquetteChoixEvaluation";
            etiquetteChoixEvaluation.Text = "Évaluation";
            // 
            // choixEvaluation
            // 
            choixEvaluation.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            choixEvaluation.DropDownStyle = ComboBoxStyle.DropDownList;
            choixEvaluation.Location = new Point(16, 71);
            choixEvaluation.Name = "choixEvaluation";
            choixEvaluation.Size = new Size(538, 25);
            // 
            // panneauHaut
            // 
            panneauHaut.Controls.Add(etiquetteChoixEnseignement);
            panneauHaut.Controls.Add(choixEnseignement);
            panneauHaut.Controls.Add(etiquetteChoixEvaluation);
            panneauHaut.Controls.Add(choixEvaluation);
            panneauHaut.Dock = DockStyle.Top;
            panneauHaut.Name = "panneauHaut";
            panneauHaut.Size = new Size(570, 104);
            // 
            // sousTitre12
            // 
            sousTitre12.AutoSize = true;
            sousTitre12.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            sousTitre12.ForeColor = Color.FromArgb(31, 58, 95);
            sousTitre12.Location = new Point(16, 12);
            sousTitre12.Name = "sousTitre12";
            sousTitre12.Text = "Nouvelle évaluation";
            // 
            // etiquetteChampTitre
            // 
            etiquetteChampTitre.AutoSize = true;
            etiquetteChampTitre.Location = new Point(16, 42);
            etiquetteChampTitre.Name = "etiquetteChampTitre";
            etiquetteChampTitre.Text = "Titre";
            // 
            // champTitre
            // 
            champTitre.Location = new Point(16, 61);
            champTitre.Name = "champTitre";
            champTitre.Size = new Size(280, 25);
            // 
            // etiquetteChoixPeriode
            // 
            etiquetteChoixPeriode.AutoSize = true;
            etiquetteChoixPeriode.Location = new Point(16, 94);
            etiquetteChoixPeriode.Name = "etiquetteChoixPeriode";
            etiquetteChoixPeriode.Text = "Période";
            // 
            // choixPeriode
            // 
            choixPeriode.DropDownStyle = ComboBoxStyle.DropDownList;
            choixPeriode.Location = new Point(16, 113);
            choixPeriode.Name = "choixPeriode";
            choixPeriode.Size = new Size(280, 25);
            // 
            // etiquetteChampDate
            // 
            etiquetteChampDate.AutoSize = true;
            etiquetteChampDate.Location = new Point(16, 146);
            etiquetteChampDate.Name = "etiquetteChampDate";
            etiquetteChampDate.Text = "Date";
            // 
            // champDate
            // 
            champDate.Format = DateTimePickerFormat.Short;
            champDate.Location = new Point(16, 165);
            champDate.Name = "champDate";
            champDate.Size = new Size(280, 25);
            // 
            // boutonCreer
            // 
            boutonCreer.BackColor = Color.SteelBlue;
            boutonCreer.FlatAppearance.BorderSize = 0;
            boutonCreer.FlatStyle = FlatStyle.Flat;
            boutonCreer.ForeColor = Color.White;
            boutonCreer.Location = new Point(16, 204);
            boutonCreer.Name = "boutonCreer";
            boutonCreer.Size = new Size(130, 32);
            boutonCreer.Text = "Créer l'évaluation";
            boutonCreer.UseVisualStyleBackColor = false;
            // 
            // panneauDroite
            // 
            panneauDroite.AutoScroll = true;
            panneauDroite.BackColor = Color.White;
            panneauDroite.Controls.Add(sousTitre12);
            panneauDroite.Controls.Add(etiquetteChampTitre);
            panneauDroite.Controls.Add(champTitre);
            panneauDroite.Controls.Add(etiquetteChoixPeriode);
            panneauDroite.Controls.Add(choixPeriode);
            panneauDroite.Controls.Add(etiquetteChampDate);
            panneauDroite.Controls.Add(champDate);
            panneauDroite.Controls.Add(boutonCreer);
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
            titre.Text = "Notes et moyennes";
            // 
            // NoteView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(grille);
            Controls.Add(panneauBas);
            Controls.Add(panneauHaut);
            Controls.Add(panneauDroite);
            Controls.Add(titre);
            Name = "NoteView";
            Size = new Size(900, 600);
            ((System.ComponentModel.ISupportInitialize)grille).EndInit();
            panneauBas.ResumeLayout(false);
            panneauHaut.ResumeLayout(false);
            panneauDroite.ResumeLayout(false);
            panneauBas.PerformLayout();
            panneauHaut.PerformLayout();
            panneauDroite.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridViewTextBoxColumn grilleEtudiant;
        private DataGridViewTextBoxColumn grilleSaisie;
        private DataGridView grille;
        private Label etiquetteMoyenne;
        private Button boutonSaisir;
        private Button boutonSupprimer;
        private Panel panneauBas;
        private Label etiquetteChoixEnseignement;
        private ComboBox choixEnseignement;
        private Label etiquetteChoixEvaluation;
        private ComboBox choixEvaluation;
        private Panel panneauHaut;
        private Label sousTitre12;
        private Label etiquetteChampTitre;
        private TextBox champTitre;
        private Label etiquetteChoixPeriode;
        private ComboBox choixPeriode;
        private Label etiquetteChampDate;
        private DateTimePicker champDate;
        private Button boutonCreer;
        private Panel panneauDroite;
        private Label titre;
    }
}
