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
            grille = new DataGridView();
            etiquetteChampCode = new Label();
            champCode = new TextBox();
            etiquetteChampNom = new Label();
            champNom = new TextBox();
            etiquetteChampCoefficient = new Label();
            champCoefficient = new TextBox();
            boutonEnregistrer = new Button();
            boutonNouveau = new Button();
            boutonSupprimer = new Button();
            panneauDroite = new Panel();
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
            dataGridViewCellStyle2.BackColor = Color.FromArgb(232, 238, 246);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(232, 238, 246);
            grille.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            grille.ColumnHeadersHeight = 34;
            grille.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grille.Columns.AddRange(new DataGridViewColumn[] { grilleCode, grilleNom, grilleCoefficient });
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(207, 224, 245);
            dataGridViewCellStyle3.SelectionForeColor = Color.Black;
            grille.DefaultCellStyle = dataGridViewCellStyle3;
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
            // etiquetteChampCode
            // 
            etiquetteChampCode.AutoSize = true;
            etiquetteChampCode.Location = new Point(16, 12);
            etiquetteChampCode.Name = "etiquetteChampCode";
            etiquetteChampCode.Text = "Code";
            // 
            // champCode
            // 
            champCode.Location = new Point(16, 31);
            champCode.Name = "champCode";
            champCode.Size = new Size(280, 25);
            // 
            // etiquetteChampNom
            // 
            etiquetteChampNom.AutoSize = true;
            etiquetteChampNom.Location = new Point(16, 64);
            etiquetteChampNom.Name = "etiquetteChampNom";
            etiquetteChampNom.Text = "Nom";
            // 
            // champNom
            // 
            champNom.Location = new Point(16, 83);
            champNom.Name = "champNom";
            champNom.Size = new Size(280, 25);
            // 
            // etiquetteChampCoefficient
            // 
            etiquetteChampCoefficient.AutoSize = true;
            etiquetteChampCoefficient.Location = new Point(16, 116);
            etiquetteChampCoefficient.Name = "etiquetteChampCoefficient";
            etiquetteChampCoefficient.Text = "Coefficient";
            // 
            // champCoefficient
            // 
            champCoefficient.Location = new Point(16, 135);
            champCoefficient.Name = "champCoefficient";
            champCoefficient.Size = new Size(280, 25);
            // 
            // boutonEnregistrer
            // 
            boutonEnregistrer.BackColor = Color.SteelBlue;
            boutonEnregistrer.FlatAppearance.BorderSize = 0;
            boutonEnregistrer.FlatStyle = FlatStyle.Flat;
            boutonEnregistrer.ForeColor = Color.White;
            boutonEnregistrer.Location = new Point(16, 174);
            boutonEnregistrer.Name = "boutonEnregistrer";
            boutonEnregistrer.Size = new Size(100, 32);
            boutonEnregistrer.Text = "Enregistrer";
            boutonEnregistrer.UseVisualStyleBackColor = false;
            // 
            // boutonNouveau
            // 
            boutonNouveau.BackColor = Color.SteelBlue;
            boutonNouveau.FlatAppearance.BorderSize = 0;
            boutonNouveau.FlatStyle = FlatStyle.Flat;
            boutonNouveau.ForeColor = Color.White;
            boutonNouveau.Location = new Point(124, 174);
            boutonNouveau.Name = "boutonNouveau";
            boutonNouveau.Size = new Size(80, 32);
            boutonNouveau.Text = "Nouveau";
            boutonNouveau.UseVisualStyleBackColor = false;
            // 
            // boutonSupprimer
            // 
            boutonSupprimer.BackColor = Color.Firebrick;
            boutonSupprimer.FlatAppearance.BorderSize = 0;
            boutonSupprimer.FlatStyle = FlatStyle.Flat;
            boutonSupprimer.ForeColor = Color.White;
            boutonSupprimer.Location = new Point(212, 174);
            boutonSupprimer.Name = "boutonSupprimer";
            boutonSupprimer.Size = new Size(84, 32);
            boutonSupprimer.Text = "Supprimer";
            boutonSupprimer.UseVisualStyleBackColor = false;
            // 
            // panneauDroite
            // 
            panneauDroite.AutoScroll = true;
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
            panneauDroite.Size = new Size(330, 560);
            // 
            // titre
            // 
            titre.Size = new Size(900, 44);
            titre.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            titre.ForeColor = Color.FromArgb(31, 58, 95);
            titre.Dock = DockStyle.Top;
            titre.Name = "titre";
            titre.Text = "Matières";
            // 
            // MatiereView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(grille);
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
        private Panel panneauDroite;
        private Label titre;
    }
}
