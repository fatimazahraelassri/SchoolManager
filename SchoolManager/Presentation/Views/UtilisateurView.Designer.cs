namespace SchoolManager.Presentation
{
    partial class UtilisateurView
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
            grilleLogin = new DataGridViewTextBoxColumn();
            grilleRole = new DataGridViewTextBoxColumn();
            grilleActif = new DataGridViewCheckBoxColumn();
            grille = new DataGridView();
            boutonDesactiver = new Button();
            panneauBas = new Panel();
            sousTitre6 = new Label();
            etiquetteChampLogin = new Label();
            champLogin = new TextBox();
            etiquetteChampMotDePasse = new Label();
            champMotDePasse = new TextBox();
            etiquetteChoixRole = new Label();
            choixRole = new ComboBox();
            etiquetteChoixEnseignant = new Label();
            choixEnseignant = new ComboBox();
            boutonCreer = new Button();
            panneauDroite = new Panel();
            titre = new Label();
            ((System.ComponentModel.ISupportInitialize)grille).BeginInit();
            panneauBas.SuspendLayout();
            panneauDroite.SuspendLayout();
            SuspendLayout();
            // 
            // grilleLogin
            // 
            grilleLogin.DataPropertyName = "Login";
            grilleLogin.FillWeight = 100F;
            grilleLogin.HeaderText = "Login";
            grilleLogin.Name = "grilleLogin";
            // 
            // grilleRole
            // 
            grilleRole.DataPropertyName = "Role";
            grilleRole.FillWeight = 100F;
            grilleRole.HeaderText = "Rôle";
            grilleRole.Name = "grilleRole";
            // 
            // grilleActif
            // 
            grilleActif.DataPropertyName = "Actif";
            grilleActif.FillWeight = 50F;
            grilleActif.HeaderText = "Actif";
            grilleActif.Name = "grilleActif";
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
            grille.Columns.AddRange(new DataGridViewColumn[] { grilleLogin, grilleRole, grilleActif });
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
            // boutonDesactiver
            // 
            boutonDesactiver.BackColor = Color.Firebrick;
            boutonDesactiver.FlatAppearance.BorderSize = 0;
            boutonDesactiver.FlatStyle = FlatStyle.Flat;
            boutonDesactiver.ForeColor = Color.White;
            boutonDesactiver.Location = new Point(16, 6);
            boutonDesactiver.Name = "boutonDesactiver";
            boutonDesactiver.Size = new Size(150, 32);
            boutonDesactiver.Text = "Désactiver le compte";
            boutonDesactiver.UseVisualStyleBackColor = false;
            // 
            // panneauBas
            // 
            panneauBas.Controls.Add(boutonDesactiver);
            panneauBas.Dock = DockStyle.Bottom;
            panneauBas.Name = "panneauBas";
            panneauBas.Size = new Size(570, 50);
            // 
            // sousTitre6
            // 
            sousTitre6.AutoSize = true;
            sousTitre6.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            sousTitre6.ForeColor = Color.FromArgb(31, 58, 95);
            sousTitre6.Location = new Point(16, 12);
            sousTitre6.Name = "sousTitre6";
            sousTitre6.Text = "Nouveau compte";
            // 
            // etiquetteChampLogin
            // 
            etiquetteChampLogin.AutoSize = true;
            etiquetteChampLogin.Location = new Point(16, 42);
            etiquetteChampLogin.Name = "etiquetteChampLogin";
            etiquetteChampLogin.Text = "Login";
            // 
            // champLogin
            // 
            champLogin.Location = new Point(16, 61);
            champLogin.Name = "champLogin";
            champLogin.Size = new Size(280, 25);
            // 
            // etiquetteChampMotDePasse
            // 
            etiquetteChampMotDePasse.AutoSize = true;
            etiquetteChampMotDePasse.Location = new Point(16, 94);
            etiquetteChampMotDePasse.Name = "etiquetteChampMotDePasse";
            etiquetteChampMotDePasse.Text = "Mot de passe (8 caractères minimum)";
            // 
            // champMotDePasse
            // 
            champMotDePasse.UseSystemPasswordChar = true;
            champMotDePasse.Location = new Point(16, 113);
            champMotDePasse.Name = "champMotDePasse";
            champMotDePasse.Size = new Size(280, 25);
            // 
            // etiquetteChoixRole
            // 
            etiquetteChoixRole.AutoSize = true;
            etiquetteChoixRole.Location = new Point(16, 146);
            etiquetteChoixRole.Name = "etiquetteChoixRole";
            etiquetteChoixRole.Text = "Rôle";
            // 
            // choixRole
            // 
            choixRole.DropDownStyle = ComboBoxStyle.DropDownList;
            choixRole.Location = new Point(16, 165);
            choixRole.Name = "choixRole";
            choixRole.Size = new Size(280, 25);
            // 
            // etiquetteChoixEnseignant
            // 
            etiquetteChoixEnseignant.AutoSize = true;
            etiquetteChoixEnseignant.Location = new Point(16, 198);
            etiquetteChoixEnseignant.Name = "etiquetteChoixEnseignant";
            etiquetteChoixEnseignant.Text = "Enseignant lié (rôle Enseignant)";
            // 
            // choixEnseignant
            // 
            choixEnseignant.DropDownStyle = ComboBoxStyle.DropDownList;
            choixEnseignant.Location = new Point(16, 217);
            choixEnseignant.Name = "choixEnseignant";
            choixEnseignant.Size = new Size(280, 25);
            // 
            // boutonCreer
            // 
            boutonCreer.BackColor = Color.SteelBlue;
            boutonCreer.FlatAppearance.BorderSize = 0;
            boutonCreer.FlatStyle = FlatStyle.Flat;
            boutonCreer.ForeColor = Color.White;
            boutonCreer.Location = new Point(16, 256);
            boutonCreer.Name = "boutonCreer";
            boutonCreer.Size = new Size(120, 32);
            boutonCreer.Text = "Créer le compte";
            boutonCreer.UseVisualStyleBackColor = false;
            // 
            // panneauDroite
            // 
            panneauDroite.AutoScroll = true;
            panneauDroite.BackColor = Color.White;
            panneauDroite.Controls.Add(sousTitre6);
            panneauDroite.Controls.Add(etiquetteChampLogin);
            panneauDroite.Controls.Add(champLogin);
            panneauDroite.Controls.Add(etiquetteChampMotDePasse);
            panneauDroite.Controls.Add(champMotDePasse);
            panneauDroite.Controls.Add(etiquetteChoixRole);
            panneauDroite.Controls.Add(choixRole);
            panneauDroite.Controls.Add(etiquetteChoixEnseignant);
            panneauDroite.Controls.Add(choixEnseignant);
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
            titre.Text = "Utilisateurs";
            // 
            // UtilisateurView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(grille);
            Controls.Add(panneauBas);
            Controls.Add(panneauDroite);
            Controls.Add(titre);
            Name = "UtilisateurView";
            Size = new Size(900, 600);
            ((System.ComponentModel.ISupportInitialize)grille).EndInit();
            panneauBas.ResumeLayout(false);
            panneauDroite.ResumeLayout(false);
            panneauBas.PerformLayout();
            panneauDroite.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridViewTextBoxColumn grilleLogin;
        private DataGridViewTextBoxColumn grilleRole;
        private DataGridViewCheckBoxColumn grilleActif;
        private DataGridView grille;
        private Button boutonDesactiver;
        private Panel panneauBas;
        private Label sousTitre6;
        private Label etiquetteChampLogin;
        private TextBox champLogin;
        private Label etiquetteChampMotDePasse;
        private TextBox champMotDePasse;
        private Label etiquetteChoixRole;
        private ComboBox choixRole;
        private Label etiquetteChoixEnseignant;
        private ComboBox choixEnseignant;
        private Button boutonCreer;
        private Panel panneauDroite;
        private Label titre;
    }
}
