namespace SchoolManager.Presentation
{
    partial class LoginView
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
            icone = new Label();
            marque = new Label();
            titre = new Label();
            sousTitre = new Label();
            etiquetteChampLogin = new Label();
            champLogin = new TextBox();
            cadreLogin = new CadreChamp();
            etiquetteChampMotDePasse = new Label();
            champMotDePasse = new TextBox();
            boutonVoir = new BoutonArrondi();
            cadreMotDePasse = new CadreChamp();
            etiquetteErreur = new Label();
            boutonConnecter = new BoutonArrondi();
            boutonOubli = new BoutonArrondi();
            etiquetteInfo = new Label();
            boutonDemander = new BoutonArrondi();
            boutonRetour = new BoutonArrondi();
            panneauConnexion = new Panel();
            fond = new FondConnexion();
            cadreLogin.SuspendLayout();
            cadreMotDePasse.SuspendLayout();
            panneauConnexion.SuspendLayout();
            fond.SuspendLayout();
            SuspendLayout();
            // 
            // icone
            // 
            icone.AutoSize = false;
            icone.Font = new Font("Segoe MDL2 Assets", 18F);
            icone.ForeColor = Color.FromArgb(15, 118, 110);
            icone.Location = new Point(0, 0);
            icone.Name = "icone";
            icone.Size = new Size(36, 34);
            icone.Text = "\uE7BE";
            icone.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // marque
            // 
            marque.AutoSize = false;
            marque.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            marque.ForeColor = Color.FromArgb(19, 78, 74);
            marque.Location = new Point(38, 0);
            marque.Name = "marque";
            marque.Size = new Size(300, 34);
            marque.Text = "SchoolManager";
            marque.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // titre
            // 
            titre.AutoSize = false;
            titre.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            titre.ForeColor = Color.FromArgb(19, 78, 74);
            titre.Location = new Point(-4, 56);
            titre.Name = "titre";
            titre.Size = new Size(344, 48);
            titre.Text = "Bienvenue";
            // 
            // sousTitre
            // 
            sousTitre.AutoSize = false;
            sousTitre.Font = new Font("Segoe UI", 10F);
            sousTitre.ForeColor = Color.FromArgb(91, 112, 109);
            sousTitre.Location = new Point(0, 106);
            sousTitre.Name = "sousTitre";
            sousTitre.Size = new Size(340, 24);
            sousTitre.Text = "Connectez-vous pour accéder à votre espace.";
            // 
            // etiquetteChampLogin
            // 
            etiquetteChampLogin.AutoSize = false;
            etiquetteChampLogin.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            etiquetteChampLogin.ForeColor = Color.FromArgb(19, 78, 74);
            etiquetteChampLogin.Location = new Point(0, 144);
            etiquetteChampLogin.Name = "etiquetteChampLogin";
            etiquetteChampLogin.Size = new Size(340, 20);
            etiquetteChampLogin.Text = "Login";
            // 
            // champLogin
            // 
            champLogin.BorderStyle = BorderStyle.None;
            champLogin.Font = new Font("Segoe UI", 11F);
            champLogin.Location = new Point(42, 11);
            champLogin.Name = "champLogin";
            champLogin.PlaceholderText = "Entrez votre login";
            champLogin.Size = new Size(284, 20);
            // 
            // cadreLogin
            // 
            cadreLogin.BackColor = Color.White;
            cadreLogin.Controls.Add(champLogin);
            cadreLogin.Icone = "\uE77B";
            cadreLogin.Location = new Point(0, 166);
            cadreLogin.Name = "cadreLogin";
            cadreLogin.Size = new Size(340, 42);
            // 
            // etiquetteChampMotDePasse
            // 
            etiquetteChampMotDePasse.AutoSize = false;
            etiquetteChampMotDePasse.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            etiquetteChampMotDePasse.ForeColor = Color.FromArgb(19, 78, 74);
            etiquetteChampMotDePasse.Location = new Point(0, 220);
            etiquetteChampMotDePasse.Name = "etiquetteChampMotDePasse";
            etiquetteChampMotDePasse.Size = new Size(340, 20);
            etiquetteChampMotDePasse.Text = "Mot de passe";
            // 
            // champMotDePasse
            // 
            champMotDePasse.BorderStyle = BorderStyle.None;
            champMotDePasse.Font = new Font("Segoe UI", 11F);
            champMotDePasse.Location = new Point(42, 11);
            champMotDePasse.Name = "champMotDePasse";
            champMotDePasse.PlaceholderText = "Entrez votre mot de passe";
            champMotDePasse.Size = new Size(252, 20);
            champMotDePasse.UseSystemPasswordChar = true;
            // 
            // boutonVoir
            // 
            boutonVoir.AccessibleName = "Afficher ou masquer le mot de passe";
            boutonVoir.BackColor = Color.White;
            boutonVoir.FlatStyle = FlatStyle.Flat;
            boutonVoir.ForeColor = Color.FromArgb(91, 112, 109);
            boutonVoir.Icone = "\uE7B3";
            boutonVoir.Location = new Point(300, 5);
            boutonVoir.Name = "boutonVoir";
            boutonVoir.Size = new Size(34, 32);
            boutonVoir.TabStop = false;
            boutonVoir.UseVisualStyleBackColor = false;
            // 
            // cadreMotDePasse
            // 
            cadreMotDePasse.BackColor = Color.White;
            cadreMotDePasse.Controls.Add(champMotDePasse);
            cadreMotDePasse.Controls.Add(boutonVoir);
            cadreMotDePasse.Icone = "\uE72E";
            cadreMotDePasse.Location = new Point(0, 242);
            cadreMotDePasse.Name = "cadreMotDePasse";
            cadreMotDePasse.Size = new Size(340, 42);
            // 
            // etiquetteErreur
            // 
            etiquetteErreur.AutoSize = false;
            etiquetteErreur.Font = new Font("Segoe UI", 9F);
            etiquetteErreur.Location = new Point(0, 314);
            etiquetteErreur.Name = "etiquetteErreur";
            etiquetteErreur.Size = new Size(340, 38);
            etiquetteErreur.ForeColor = Color.Firebrick;
            etiquetteErreur.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // boutonConnecter
            // 
            boutonConnecter.BackColor = Color.FromArgb(15, 118, 110);
            boutonConnecter.FlatStyle = FlatStyle.Flat;
            boutonConnecter.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            boutonConnecter.ForeColor = Color.White;
            boutonConnecter.Location = new Point(0, 354);
            boutonConnecter.Name = "boutonConnecter";
            boutonConnecter.Size = new Size(340, 46);
            boutonConnecter.Text = "Se connecter";
            boutonConnecter.UseVisualStyleBackColor = false;
            // 
            // boutonOubli
            // 
            boutonOubli.BackColor = Color.White;
            boutonOubli.FlatAppearance.BorderSize = 0;
            boutonOubli.FlatStyle = FlatStyle.Flat;
            boutonOubli.Font = new Font("Segoe UI", 9F);
            boutonOubli.ForeColor = Color.FromArgb(15, 118, 110);
            boutonOubli.Location = new Point(190, 286);
            boutonOubli.Name = "boutonOubli";
            boutonOubli.Size = new Size(150, 28);
            boutonOubli.Text = "Mot de passe oublié ?";
            boutonOubli.UseVisualStyleBackColor = false;
            // 
            // etiquetteInfo
            // 
            etiquetteInfo.Font = new Font("Segoe UI", 9F);
            etiquetteInfo.Location = new Point(0, 212);
            etiquetteInfo.Name = "etiquetteInfo";
            etiquetteInfo.Size = new Size(340, 52);
            etiquetteInfo.TextAlign = ContentAlignment.MiddleLeft;
            etiquetteInfo.Visible = false;
            // 
            // boutonDemander
            // 
            boutonDemander.BackColor = Color.FromArgb(15, 118, 110);
            boutonDemander.FlatAppearance.BorderSize = 0;
            boutonDemander.FlatStyle = FlatStyle.Flat;
            boutonDemander.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            boutonDemander.ForeColor = Color.White;
            boutonDemander.Location = new Point(0, 268);
            boutonDemander.Name = "boutonDemander";
            boutonDemander.Size = new Size(340, 46);
            boutonDemander.Text = "Envoyer la demande";
            boutonDemander.UseVisualStyleBackColor = false;
            boutonDemander.Visible = false;
            // 
            // boutonRetour
            // 
            boutonRetour.BackColor = Color.White;
            boutonRetour.FlatAppearance.BorderSize = 0;
            boutonRetour.FlatStyle = FlatStyle.Flat;
            boutonRetour.Font = new Font("Segoe UI", 9F);
            boutonRetour.ForeColor = Color.FromArgb(15, 118, 110);
            boutonRetour.Location = new Point(90, 324);
            boutonRetour.Name = "boutonRetour";
            boutonRetour.Size = new Size(160, 30);
            boutonRetour.Text = "Retour à la connexion";
            boutonRetour.UseVisualStyleBackColor = false;
            boutonRetour.Visible = false;
            // 
            // panneauConnexion
            // 
            panneauConnexion.BackColor = Color.White;
            panneauConnexion.Controls.Add(icone);
            panneauConnexion.Controls.Add(marque);
            panneauConnexion.Controls.Add(titre);
            panneauConnexion.Controls.Add(sousTitre);
            panneauConnexion.Controls.Add(etiquetteChampLogin);
            panneauConnexion.Controls.Add(cadreLogin);
            panneauConnexion.Controls.Add(etiquetteChampMotDePasse);
            panneauConnexion.Controls.Add(cadreMotDePasse);
            panneauConnexion.Controls.Add(etiquetteErreur);
            panneauConnexion.Controls.Add(boutonConnecter);
            panneauConnexion.Controls.Add(boutonOubli);
            panneauConnexion.Controls.Add(etiquetteInfo);
            panneauConnexion.Controls.Add(boutonDemander);
            panneauConnexion.Controls.Add(boutonRetour);
            panneauConnexion.Location = new Point(60, 110);
            panneauConnexion.Name = "panneauConnexion";
            panneauConnexion.Size = new Size(340, 402);
            // 
            // fond
            // 
            fond.Controls.Add(panneauConnexion);
            fond.Dock = DockStyle.Fill;
            fond.Name = "fond";
            fond.Size = new Size(900, 600);
            // 
            // LoginView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(fond);
            Name = "LoginView";
            Size = new Size(900, 600);
            cadreLogin.ResumeLayout(false);
            cadreLogin.PerformLayout();
            cadreMotDePasse.ResumeLayout(false);
            cadreMotDePasse.PerformLayout();
            panneauConnexion.ResumeLayout(false);
            fond.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label icone;
        private Label marque;
        private Label titre;
        private Label sousTitre;
        private Label etiquetteChampLogin;
        private TextBox champLogin;
        private CadreChamp cadreLogin;
        private Label etiquetteChampMotDePasse;
        private TextBox champMotDePasse;
        private BoutonArrondi boutonVoir;
        private CadreChamp cadreMotDePasse;
        private Label etiquetteErreur;
        private BoutonArrondi boutonConnecter;
        private BoutonArrondi boutonOubli;
        private Label etiquetteInfo;
        private BoutonArrondi boutonDemander;
        private BoutonArrondi boutonRetour;
        private Panel panneauConnexion;
        private FondConnexion fond;
    }
}
