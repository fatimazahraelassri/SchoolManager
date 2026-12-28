namespace SchoolManager.Presentation
{
    partial class MatiereView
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
            grilleCode = new DataGridViewTextBoxColumn();
            grilleNom = new DataGridViewTextBoxColumn();
            grilleCoefficient = new DataGridViewTextBoxColumn();
            grille = new Grille();
            etiquetteChampCode = new Label();
            champCode = new TextBox();
            etiquetteChampNom = new Label();
            champNom = new TextBox();
            etiquetteChampCoefficient = new Label();
            champCoefficient = new TextBox();
            boutonEnregistrer = new BoutonArrondi();
            boutonNouveau = new BoutonArrondi();
            boutonSupprimer = new BoutonArrondi();
            panneauDroite = new Carte();
            separateur = new Panel();
            titre = new Label();
            ((System.ComponentModel.ISupportInitialize)grille).BeginInit();
            panneauDroite.SuspendLayout();
            SuspendLayout();
            // 
            // grilleCode
            // 
            grilleCode.DataPropertyName = "Code";
            grilleCode.FillWeight = 100F;
            grilleCode.HeaderText = "Code";
            grilleCode.Name = "grilleCode";
            // 
            // grilleNom
            // 
            grilleNom.DataPropertyName = "Nom";
            grilleNom.FillWeight = 200F;
            grilleNom.HeaderText = "Nom";
            grilleNom.Name = "grilleNom";
            // 
            // grilleCoefficient
            // 
            grilleCoefficient.DataPropertyName = "Coefficient";
            dataGridViewCellStyle1.Format = "0.##";
            grilleCoefficient.DefaultCellStyle = dataGridViewCellStyle1;
            grilleCoefficient.FillWeight = 100F;
            grilleCoefficient.HeaderText = "Coefficient";
            grilleCoefficient.Name = "grilleCoefficient";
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
            dataGridViewCellStyle2.BackColor = Color.FromArgb(226, 242, 239);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle2.Padding = new Padding(8, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(226, 242, 239);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(19, 78, 74);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(19, 78, 74);
            grille.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            grille.ColumnHeadersHeight = 38;
            grille.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grille.Columns.AddRange(new DataGridViewColumn[] { grilleCode, grilleNom, grilleCoefficient });
            dataGridViewCellStyle3.Padding = new Padding(8, 0, 0, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(204, 235, 229);
            dataGridViewCellStyle3.SelectionForeColor = Color.Black;
            grille.DefaultCellStyle = dataGridViewCellStyle3;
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
            // etiquetteChampCode
            // 
            etiquetteChampCode.AutoSize = true;
            etiquetteChampCode.Location = new Point(18, 16);
            etiquetteChampCode.Name = "etiquetteChampCode";
            etiquetteChampCode.Text = "Code";
            // 
            // champCode
            // 
            champCode.BorderStyle = BorderStyle.None;
            champCode.Font = new Font("Segoe UI", 10.5F);
            champCode.Location = new Point(33, 41);
            champCode.Name = "champCode";
            champCode.Size = new Size(322, 19);
            // 
            // etiquetteChampNom
            // 
            etiquetteChampNom.AutoSize = true;
            etiquetteChampNom.Location = new Point(18, 72);
            etiquetteChampNom.Name = "etiquetteChampNom";
            etiquetteChampNom.Text = "Nom";
            // 
            // champNom
            // 
            champNom.BorderStyle = BorderStyle.None;
            champNom.Font = new Font("Segoe UI", 10.5F);
            champNom.Location = new Point(33, 97);
            champNom.Name = "champNom";
            champNom.Size = new Size(322, 19);
            // 
            // etiquetteChampCoefficient
            // 
            etiquetteChampCoefficient.AutoSize = true;
            etiquetteChampCoefficient.Location = new Point(18, 128);
            etiquetteChampCoefficient.Name = "etiquetteChampCoefficient";
            etiquetteChampCoefficient.Text = "Coefficient";
            // 
            // champCoefficient
            // 
            champCoefficient.BorderStyle = BorderStyle.None;
            champCoefficient.Font = new Font("Segoe UI", 10.5F);
            champCoefficient.Location = new Point(33, 153);
            champCoefficient.Name = "champCoefficient";
            champCoefficient.Size = new Size(322, 19);
            // 
            // boutonEnregistrer
            // 
            boutonEnregistrer.BackColor = Color.FromArgb(15, 118, 110);
            boutonEnregistrer.FlatAppearance.BorderSize = 0;
            boutonEnregistrer.FlatStyle = FlatStyle.Flat;
            boutonEnregistrer.ForeColor = Color.White;
            boutonEnregistrer.Location = new Point(20, 190);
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
            boutonNouveau.Location = new Point(153, 190);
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
            boutonSupprimer.Location = new Point(261, 190);
            boutonSupprimer.Name = "boutonSupprimer";
            boutonSupprimer.Size = new Size(103, 36);
            boutonSupprimer.Text = "Supprimer";
            boutonSupprimer.UseVisualStyleBackColor = false;
            // 
            // panneauDroite
            // 
            panneauDroite.AutoScroll = true;
            panneauDroite.AutoScrollMargin = new Size(0, 10);
            panneauDroite.BackColor = Color.White;
            panneauDroite.Controls.Add(etiquetteChampCode);
            panneauDroite.Controls.Add(champCode);
            panneauDroite.Controls.Add(etiquetteChampNom);
            panneauDroite.Controls.Add(champNom);
            panneauDroite.Controls.Add(etiquetteChampCoefficient);
            panneauDroite.Controls.Add(champCoefficient);
            panneauDroite.Controls.Add(boutonEnregistrer);
            panneauDroite.Controls.Add(boutonNouveau);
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
            titre.Text = "Matières";
            // 
            // MatiereView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(grille);
            Controls.Add(separateur);
            Controls.Add(panneauDroite);
            Controls.Add(titre);
            Name = "MatiereView";
            Size = new Size(900, 600);
            ((System.ComponentModel.ISupportInitialize)grille).EndInit();
            panneauDroite.ResumeLayout(false);
            panneauDroite.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridViewTextBoxColumn grilleCode;
        private DataGridViewTextBoxColumn grilleNom;
        private DataGridViewTextBoxColumn grilleCoefficient;
        private DataGridView grille;
        private Label etiquetteChampCode;
        private TextBox champCode;
        private Label etiquetteChampNom;
        private TextBox champNom;
        private Label etiquetteChampCoefficient;
        private TextBox champCoefficient;
        private Button boutonEnregistrer;
        private Button boutonNouveau;
        private Button boutonSupprimer;
        private Carte panneauDroite;
        private Panel separateur;
        private Label titre;
    }
}
