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
            etiquetteChampLogin = new Label();
            champLogin = new TextBox();
            etiquetteChampMotDePasse = new Label();
            champMotDePasse = new TextBox();
            titre = new Label();
            boutonConnecter = new Button();
            panneauConnexion = new Panel();
            panneauConnexion.SuspendLayout();
            SuspendLayout();
            // 
            // etiquetteChampLogin
            // 
            etiquetteChampLogin.AutoSize = true;
            etiquetteChampLogin.Location = new Point(16, 60);
            etiquetteChampLogin.Name = "etiquetteChampLogin";
            etiquetteChampLogin.Text = "Login";
            // 
            // champLogin
            // 
            champLogin.Location = new Point(16, 79);
            champLogin.Name = "champLogin";
            champLogin.Size = new Size(280, 25);
            // 
            // etiquetteChampMotDePasse
            // 
            etiquetteChampMotDePasse.AutoSize = true;
            etiquetteChampMotDePasse.Location = new Point(16, 112);
            etiquetteChampMotDePasse.Name = "etiquetteChampMotDePasse";
            etiquetteChampMotDePasse.Text = "Mot de passe";
            // 
            // champMotDePasse
            // 
            champMotDePasse.UseSystemPasswordChar = true;
            champMotDePasse.Location = new Point(16, 131);
            champMotDePasse.Name = "champMotDePasse";
            champMotDePasse.Size = new Size(280, 25);
            // 
            // titre
            // 
            titre.AutoSize = true;
            titre.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            titre.ForeColor = Color.FromArgb(31, 58, 95);
            titre.Location = new Point(16, 14);
            titre.Name = "titre";
            titre.Text = "Connexion";
            // 
            // boutonConnecter
            // 
            boutonConnecter.BackColor = Color.SteelBlue;
            boutonConnecter.FlatAppearance.BorderSize = 0;
            boutonConnecter.FlatStyle = FlatStyle.Flat;
            boutonConnecter.ForeColor = Color.White;
            boutonConnecter.Location = new Point(16, 170);
            boutonConnecter.Name = "boutonConnecter";
            boutonConnecter.Size = new Size(280, 32);
            boutonConnecter.Text = "Se connecter";
            boutonConnecter.UseVisualStyleBackColor = false;
            // 
            // panneauConnexion
            // 
            panneauConnexion.Anchor = AnchorStyles.None;
            panneauConnexion.BackColor = Color.White;
            panneauConnexion.Location = new Point(294, 190);
            panneauConnexion.Controls.Add(titre);
            panneauConnexion.Controls.Add(etiquetteChampLogin);
            panneauConnexion.Controls.Add(champLogin);
            panneauConnexion.Controls.Add(etiquetteChampMotDePasse);
            panneauConnexion.Controls.Add(champMotDePasse);
            panneauConnexion.Controls.Add(boutonConnecter);
            panneauConnexion.Dock = DockStyle.None;
            panneauConnexion.Name = "panneauConnexion";
            panneauConnexion.Size = new Size(312, 220);
            // 
            // LoginView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panneauConnexion);
            Name = "LoginView";
            Size = new Size(900, 600);
            panneauConnexion.ResumeLayout(false);
            panneauConnexion.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label etiquetteChampLogin;
        private TextBox champLogin;
        private Label etiquetteChampMotDePasse;
        private TextBox champMotDePasse;
        private Label titre;
        private Button boutonConnecter;
        private Panel panneauConnexion;
    }
}
