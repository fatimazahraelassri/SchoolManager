namespace SchoolManager
{
    partial class Form1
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
            etiquetteApplication = new Label();
            listeMenu = new FlowLayoutPanel();
            etiquetteUtilisateur = new Label();
            boutonDeconnecter = new Button();
            panneauMenu = new Panel();
            etiquetteMessage = new Label();
            panneauContenu = new Panel();
            panneauMenu.SuspendLayout();
            SuspendLayout();
            // 
            // etiquetteApplication
            // 
            etiquetteApplication.Dock = DockStyle.Top;
            etiquetteApplication.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            etiquetteApplication.ForeColor = Color.White;
            etiquetteApplication.Name = "etiquetteApplication";
            etiquetteApplication.Padding = new Padding(12, 0, 0, 0);
            etiquetteApplication.Size = new Size(190, 64);
            etiquetteApplication.Text = "SchoolManager";
            etiquetteApplication.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // listeMenu
            // 
            listeMenu.Dock = DockStyle.Fill;
            listeMenu.FlowDirection = FlowDirection.TopDown;
            listeMenu.Name = "listeMenu";
            listeMenu.WrapContents = false;
            // 
            // etiquetteUtilisateur
            // 
            etiquetteUtilisateur.Dock = DockStyle.Bottom;
            etiquetteUtilisateur.ForeColor = Color.LightSteelBlue;
            etiquetteUtilisateur.Name = "etiquetteUtilisateur";
            etiquetteUtilisateur.Padding = new Padding(14, 0, 0, 0);
            etiquetteUtilisateur.Size = new Size(190, 30);
            etiquetteUtilisateur.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // boutonDeconnecter
            // 
            boutonDeconnecter.Dock = DockStyle.Bottom;
            boutonDeconnecter.FlatAppearance.BorderSize = 0;
            boutonDeconnecter.FlatStyle = FlatStyle.Flat;
            boutonDeconnecter.ForeColor = Color.White;
            boutonDeconnecter.Name = "boutonDeconnecter";
            boutonDeconnecter.Padding = new Padding(10, 0, 0, 0);
            boutonDeconnecter.Size = new Size(190, 38);
            boutonDeconnecter.Text = "Se déconnecter";
            boutonDeconnecter.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panneauMenu
            // 
            panneauMenu.BackColor = Color.FromArgb(31, 58, 95);
            panneauMenu.Controls.Add(listeMenu);
            panneauMenu.Controls.Add(etiquetteApplication);
            panneauMenu.Controls.Add(etiquetteUtilisateur);
            panneauMenu.Controls.Add(boutonDeconnecter);
            panneauMenu.Dock = DockStyle.Left;
            panneauMenu.Name = "panneauMenu";
            panneauMenu.Size = new Size(190, 720);
            // 
            // etiquetteMessage
            // 
            etiquetteMessage.Dock = DockStyle.Bottom;
            etiquetteMessage.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            etiquetteMessage.Name = "etiquetteMessage";
            etiquetteMessage.Padding = new Padding(16, 0, 0, 0);
            etiquetteMessage.Size = new Size(994, 40);
            etiquetteMessage.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panneauContenu
            // 
            panneauContenu.Dock = DockStyle.Fill;
            panneauContenu.Name = "panneauContenu";
            panneauContenu.Padding = new Padding(16, 12, 16, 0);
            panneauContenu.Size = new Size(994, 680);
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 249);
            ClientSize = new Size(1184, 720);
            Controls.Add(panneauContenu);
            Controls.Add(etiquetteMessage);
            Controls.Add(panneauMenu);
            MinimumSize = new Size(1000, 640);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SchoolManager";
            panneauMenu.ResumeLayout(false);
            panneauMenu.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label etiquetteApplication;
        private FlowLayoutPanel listeMenu;
        private Label etiquetteUtilisateur;
        private Button boutonDeconnecter;
        private Panel panneauMenu;
        private Label etiquetteMessage;
        private Panel panneauContenu;
    }
}
