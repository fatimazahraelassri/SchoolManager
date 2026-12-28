namespace SchoolManager.Presentation
{
    partial class MesClassesView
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
            grilleEnseignementsClasse = new DataGridViewTextBoxColumn();
            grilleEnseignementsMatiere = new DataGridViewTextBoxColumn();
            grilleEnseignementsHeures = new DataGridViewTextBoxColumn();
            grilleEnseignements = new Grille();
            grilleEtudiantsMatricule = new DataGridViewTextBoxColumn();
            grilleEtudiantsNom = new DataGridViewTextBoxColumn();
            grilleEtudiantsPrenom = new DataGridViewTextBoxColumn();
            grilleEtudiantsEmail = new DataGridViewTextBoxColumn();
            grilleEtudiants = new Grille();
            tableau = new TableLayoutPanel();
            titre = new Label();
            ((System.ComponentModel.ISupportInitialize)grilleEnseignements).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grilleEtudiants).BeginInit();
            tableau.SuspendLayout();
            SuspendLayout();
            // 
            // grilleEnseignementsClasse
            // 
            grilleEnseignementsClasse.DataPropertyName = "NomClasse";
            grilleEnseignementsClasse.FillWeight = 80F;
            grilleEnseignementsClasse.HeaderText = "Classe";
            grilleEnseignementsClasse.Name = "grilleEnseignementsClasse";
            // 
            // grilleEnseignementsMatiere
            // 
            grilleEnseignementsMatiere.DataPropertyName = "NomMatiere";
            grilleEnseignementsMatiere.FillWeight = 130F;
            grilleEnseignementsMatiere.HeaderText = "Matière";
            grilleEnseignementsMatiere.Name = "grilleEnseignementsMatiere";
            // 
            // grilleEnseignementsHeures
            // 
            grilleEnseignementsHeures.DataPropertyName = "VolumeHoraire";
            grilleEnseignementsHeures.FillWeight = 70F;
            grilleEnseignementsHeures.HeaderText = "Heures";
            grilleEnseignementsHeures.Name = "grilleEnseignementsHeures";
            // 
            // grilleEnseignements
            // 
            grilleEnseignements.AllowUserToAddRows = false;
            grilleEnseignements.AllowUserToDeleteRows = false;
            grilleEnseignements.AllowUserToResizeRows = false;
            grilleEnseignements.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grilleEnseignements.BackgroundColor = Color.White;
            grilleEnseignements.BorderStyle = BorderStyle.None;
            grilleEnseignements.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grilleEnseignements.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(226, 242, 239);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.Padding = new Padding(8, 0, 0, 0);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(226, 242, 239);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(19, 78, 74);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(19, 78, 74);
            grilleEnseignements.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            grilleEnseignements.ColumnHeadersHeight = 38;
            grilleEnseignements.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grilleEnseignements.Columns.AddRange(new DataGridViewColumn[] { grilleEnseignementsClasse, grilleEnseignementsMatiere, grilleEnseignementsHeures });
            dataGridViewCellStyle2.Padding = new Padding(8, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(204, 235, 229);
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            grilleEnseignements.DefaultCellStyle = dataGridViewCellStyle2;
            grilleEnseignements.Dock = DockStyle.Fill;
            grilleEnseignements.EnableHeadersVisualStyles = false;
            grilleEnseignements.GridColor = Color.FromArgb(226, 236, 234);
            grilleEnseignements.MultiSelect = false;
            grilleEnseignements.Name = "grilleEnseignements";
            grilleEnseignements.ReadOnly = true;
            grilleEnseignements.RowHeadersVisible = false;
            grilleEnseignements.RowTemplate.Height = 34;
            grilleEnseignements.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            // 
            // grilleEtudiantsMatricule
            // 
            grilleEtudiantsMatricule.DataPropertyName = "Matricule";
            grilleEtudiantsMatricule.FillWeight = 90F;
            grilleEtudiantsMatricule.HeaderText = "Matricule";
            grilleEtudiantsMatricule.Name = "grilleEtudiantsMatricule";
            // 
            // grilleEtudiantsNom
            // 
            grilleEtudiantsNom.DataPropertyName = "Nom";
            grilleEtudiantsNom.FillWeight = 100F;
            grilleEtudiantsNom.HeaderText = "Nom";
            grilleEtudiantsNom.Name = "grilleEtudiantsNom";
            // 
            // grilleEtudiantsPrenom
            // 
            grilleEtudiantsPrenom.DataPropertyName = "Prenom";
            grilleEtudiantsPrenom.FillWeight = 100F;
            grilleEtudiantsPrenom.HeaderText = "Prénom";
            grilleEtudiantsPrenom.Name = "grilleEtudiantsPrenom";
            // 
            // grilleEtudiantsEmail
            // 
            grilleEtudiantsEmail.DataPropertyName = "Email";
            grilleEtudiantsEmail.FillWeight = 160F;
            grilleEtudiantsEmail.HeaderText = "Email";
            grilleEtudiantsEmail.Name = "grilleEtudiantsEmail";
            // 
            // grilleEtudiants
            // 
            grilleEtudiants.AllowUserToAddRows = false;
            grilleEtudiants.AllowUserToDeleteRows = false;
            grilleEtudiants.AllowUserToResizeRows = false;
            grilleEtudiants.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grilleEtudiants.BackgroundColor = Color.White;
            grilleEtudiants.BorderStyle = BorderStyle.None;
            grilleEtudiants.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grilleEtudiants.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(226, 242, 239);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle3.Padding = new Padding(8, 0, 0, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(226, 242, 239);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(19, 78, 74);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(19, 78, 74);
            grilleEtudiants.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            grilleEtudiants.ColumnHeadersHeight = 38;
            grilleEtudiants.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grilleEtudiants.Columns.AddRange(new DataGridViewColumn[] { grilleEtudiantsMatricule, grilleEtudiantsNom, grilleEtudiantsPrenom, grilleEtudiantsEmail });
            dataGridViewCellStyle4.Padding = new Padding(8, 0, 0, 0);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(204, 235, 229);
            dataGridViewCellStyle4.SelectionForeColor = Color.Black;
            grilleEtudiants.DefaultCellStyle = dataGridViewCellStyle4;
            grilleEtudiants.Dock = DockStyle.Fill;
            grilleEtudiants.EnableHeadersVisualStyles = false;
            grilleEtudiants.GridColor = Color.FromArgb(226, 236, 234);
            grilleEtudiants.MultiSelect = false;
            grilleEtudiants.Name = "grilleEtudiants";
            grilleEtudiants.ReadOnly = true;
            grilleEtudiants.RowHeadersVisible = false;
            grilleEtudiants.RowTemplate.Height = 34;
            grilleEtudiants.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            // 
            // tableau
            // 
            tableau.ColumnCount = 2;
            tableau.RowCount = 1;
            tableau.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableau.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tableau.Controls.Add(grilleEnseignements, 0, 0);
            tableau.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tableau.Controls.Add(grilleEtudiants, 1, 0);
            tableau.Dock = DockStyle.Fill;
            tableau.Name = "tableau";
            // 
            // titre
            // 
            titre.Size = new Size(900, 44);
            titre.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            titre.ForeColor = Color.FromArgb(19, 78, 74);
            titre.Dock = DockStyle.Top;
            titre.Name = "titre";
            titre.Text = "Mes classes";
            // 
            // MesClassesView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableau);
            Controls.Add(titre);
            Name = "MesClassesView";
            Size = new Size(900, 600);
            ((System.ComponentModel.ISupportInitialize)grilleEnseignements).EndInit();
            ((System.ComponentModel.ISupportInitialize)grilleEtudiants).EndInit();
            tableau.ResumeLayout(false);
            tableau.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridViewTextBoxColumn grilleEnseignementsClasse;
        private DataGridViewTextBoxColumn grilleEnseignementsMatiere;
        private DataGridViewTextBoxColumn grilleEnseignementsHeures;
        private DataGridView grilleEnseignements;
        private DataGridViewTextBoxColumn grilleEtudiantsMatricule;
        private DataGridViewTextBoxColumn grilleEtudiantsNom;
        private DataGridViewTextBoxColumn grilleEtudiantsPrenom;
        private DataGridViewTextBoxColumn grilleEtudiantsEmail;
        private DataGridView grilleEtudiants;
        private TableLayoutPanel tableau;
        private Label titre;
    }
}
