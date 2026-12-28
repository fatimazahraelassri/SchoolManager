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
            grilleDemande = new DataGridViewTextBoxColumn();
            grille = new Grille();
            boutonDesactiver = new BoutonArrondi();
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
            boutonCreer = new BoutonArrondi();
            sousTitreMotDePasse = new Label();
            etiquetteNouveau = new Label();
            champNouveau = new TextBox();
            boutonChanger = new BoutonArrondi();
            panneauDroite = new Carte();
            separateur = new Panel();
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
            // grilleDemande
            // 
            grilleDemande.DataPropertyName = "Demande";
            grilleDemande.FillWeight = 110F;
            grilleDemande.HeaderText = "Demande";
            grilleDemande.Name = "grilleDemande";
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
            grille.Columns.AddRange(new DataGridViewColumn[] { grilleLogin, grilleRole, grilleActif, grilleDemande });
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
            // boutonDesactiver
            // 
            boutonDesactiver.BackColor = Color.Firebrick;
            boutonDesactiver.FlatAppearance.BorderSize = 0;
            boutonDesactiver.FlatStyle = FlatStyle.Flat;
            boutonDesactiver.ForeColor = Color.White;
            boutonDesactiver.Location = new Point(0, 8);
            boutonDesactiver.Name = "boutonDesactiver";
            boutonDesactiver.Size = new Size(170, 36);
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
            sousTitre6.ForeColor = Color.FromArgb(19, 78, 74);
            sousTitre6.Location = new Point(17, 16);
            sousTitre6.Name = "sousTitre6";
            sousTitre6.Text = "Nouveau compte";
            // 
            // etiquetteChampLogin
            // 
            etiquetteChampLogin.AutoSize = true;
            etiquetteChampLogin.Location = new Point(18, 44);
            etiquetteChampLogin.Name = "etiquetteChampLogin";
            etiquetteChampLogin.Text = "Login";
            // 
            // champLogin
            // 
            champLogin.BorderStyle = BorderStyle.None;
            champLogin.Font = new Font("Segoe UI", 10.5F);
            champLogin.Location = new Point(33, 69);
            champLogin.Name = "champLogin";
            champLogin.Size = new Size(322, 19);
            // 
            // etiquetteChampMotDePasse
            // 
            etiquetteChampMotDePasse.AutoSize = true;
            etiquetteChampMotDePasse.Location = new Point(18, 100);
            etiquetteChampMotDePasse.Name = "etiquetteChampMotDePasse";
            etiquetteChampMotDePasse.Text = "Mot de passe (8 caractères minimum)";
            // 
            // champMotDePasse
            // 
            champMotDePasse.UseSystemPasswordChar = true;
            champMotDePasse.BorderStyle = BorderStyle.None;
            champMotDePasse.Font = new Font("Segoe UI", 10.5F);
            champMotDePasse.Location = new Point(33, 125);
            champMotDePasse.Name = "champMotDePasse";
            champMotDePasse.Size = new Size(322, 19);
            // 
            // etiquetteChoixRole
            // 
            etiquetteChoixRole.AutoSize = true;
            etiquetteChoixRole.Location = new Point(18, 156);
            etiquetteChoixRole.Name = "etiquetteChoixRole";
            etiquetteChoixRole.Text = "Rôle";
            // 
            // choixRole
            // 
            choixRole.DropDownStyle = ComboBoxStyle.DropDownList;
            choixRole.Font = new Font("Segoe UI", 10.5F);
            choixRole.Location = new Point(29, 177);
            choixRole.Name = "choixRole";
            choixRole.Size = new Size(332, 26);
            // 
            // etiquetteChoixEnseignant
            // 
            etiquetteChoixEnseignant.AutoSize = true;
            etiquetteChoixEnseignant.Location = new Point(18, 212);
            etiquetteChoixEnseignant.Name = "etiquetteChoixEnseignant";
            etiquetteChoixEnseignant.Text = "Enseignant lié (rôle Enseignant)";
            // 
            // choixEnseignant
            // 
            choixEnseignant.DropDownStyle = ComboBoxStyle.DropDownList;
            choixEnseignant.Font = new Font("Segoe UI", 10.5F);
            choixEnseignant.Location = new Point(29, 233);
            choixEnseignant.Name = "choixEnseignant";
            choixEnseignant.Size = new Size(332, 26);
            // 
            // boutonCreer
            // 
            boutonCreer.BackColor = Color.FromArgb(15, 118, 110);
            boutonCreer.FlatAppearance.BorderSize = 0;
            boutonCreer.FlatStyle = FlatStyle.Flat;
            boutonCreer.ForeColor = Color.White;
            boutonCreer.Location = new Point(20, 274);
            boutonCreer.Name = "boutonCreer";
            boutonCreer.Size = new Size(147, 36);
            boutonCreer.Text = "Créer le compte";
            boutonCreer.UseVisualStyleBackColor = false;
            // 
            // sousTitreMotDePasse
            // 
            sousTitreMotDePasse.AutoSize = true;
            sousTitreMotDePasse.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            sousTitreMotDePasse.ForeColor = Color.FromArgb(19, 78, 74);
            sousTitreMotDePasse.Location = new Point(17, 328);
            sousTitreMotDePasse.Name = "sousTitreMotDePasse";
            sousTitreMotDePasse.Text = "Changer un mot de passe";
            // 
            // etiquetteNouveau
            // 
            etiquetteNouveau.AutoSize = true;
            etiquetteNouveau.Location = new Point(18, 356);
            etiquetteNouveau.Name = "etiquetteNouveau";
            etiquetteNouveau.Text = "Nouveau mot de passe";
            // 
            // champNouveau
            // 
            champNouveau.UseSystemPasswordChar = true;
            champNouveau.BorderStyle = BorderStyle.None;
            champNouveau.Font = new Font("Segoe UI", 10.5F);
            champNouveau.Location = new Point(33, 381);
            champNouveau.Name = "champNouveau";
            champNouveau.Size = new Size(322, 19);
            // 
            // boutonChanger
            // 
            boutonChanger.BackColor = Color.FromArgb(15, 118, 110);
            boutonChanger.FlatAppearance.BorderSize = 0;
            boutonChanger.FlatStyle = FlatStyle.Flat;
            boutonChanger.Font = new Font("Segoe UI", 9F);
            boutonChanger.ForeColor = Color.White;
            boutonChanger.Location = new Point(20, 418);
            boutonChanger.Name = "boutonChanger";
            boutonChanger.Size = new Size(190, 36);
            boutonChanger.Text = "Changer le mot de passe";
            boutonChanger.UseVisualStyleBackColor = false;
            // 
            // panneauDroite
            // 
            panneauDroite.AutoScroll = true;
            panneauDroite.AutoScrollMargin = new Size(0, 10);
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
            panneauDroite.Controls.Add(sousTitreMotDePasse);
            panneauDroite.Controls.Add(etiquetteNouveau);
            panneauDroite.Controls.Add(champNouveau);
            panneauDroite.Controls.Add(boutonChanger);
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
            titre.Text = "Utilisateurs";
            // 
            // UtilisateurView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(grille);
            Controls.Add(panneauBas);
            Controls.Add(separateur);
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
        private DataGridViewTextBoxColumn grilleDemande;
        private Label sousTitreMotDePasse;
        private Label etiquetteNouveau;
        private TextBox champNouveau;
        private BoutonArrondi boutonChanger;
        private Carte panneauDroite;
        private Panel separateur;
        private Label titre;
    }
}
