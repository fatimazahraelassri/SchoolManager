namespace SchoolManager.Presentation
{
    partial class StatistiqueView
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
            etiquetteResume = new Label();
            sousTitreClasse = new Label();
            grilleClassesLibelle = new DataGridViewTextBoxColumn();
            grilleClassesTotal = new DataGridViewTextBoxColumn();
            grilleClassesJustifiees = new DataGridViewTextBoxColumn();
            grilleClassesNonJustifiees = new DataGridViewTextBoxColumn();
            grilleClassesHeures = new DataGridViewTextBoxColumn();
            grilleClasses = new Grille();
            sousTitreEtudiant = new Label();
            grilleEtudiantsLibelle = new DataGridViewTextBoxColumn();
            grilleEtudiantsTotal = new DataGridViewTextBoxColumn();
            grilleEtudiantsJustifiees = new DataGridViewTextBoxColumn();
            grilleEtudiantsNonJustifiees = new DataGridViewTextBoxColumn();
            grilleEtudiantsHeures = new DataGridViewTextBoxColumn();
            grilleEtudiants = new Grille();
            tableau = new TableLayoutPanel();
            titre = new Label();
            ((System.ComponentModel.ISupportInitialize)grilleClasses).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grilleEtudiants).BeginInit();
            tableau.SuspendLayout();
            SuspendLayout();
            // 
            // etiquetteResume
            // 
            etiquetteResume.AutoSize = true;
            etiquetteResume.Location = new Point(0, 0);
            etiquetteResume.Name = "etiquetteResume";
            etiquetteResume.Text = "";
            // 
            // sousTitreClasse
            // 
            sousTitreClasse.AutoSize = true;
            sousTitreClasse.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            sousTitreClasse.ForeColor = Color.FromArgb(19, 78, 74);
            sousTitreClasse.Location = new Point(0, 0);
            sousTitreClasse.Name = "sousTitreClasse";
            sousTitreClasse.Text = "Par classe";
            // 
            // grilleClassesLibelle
            // 
            grilleClassesLibelle.DataPropertyName = "Libelle";
            grilleClassesLibelle.FillWeight = 200F;
            grilleClassesLibelle.HeaderText = "Classe";
            grilleClassesLibelle.Name = "grilleClassesLibelle";
            // 
            // grilleClassesTotal
            // 
            grilleClassesTotal.DataPropertyName = "Total";
            grilleClassesTotal.FillWeight = 100F;
            grilleClassesTotal.HeaderText = "Total";
            grilleClassesTotal.Name = "grilleClassesTotal";
            // 
            // grilleClassesJustifiees
            // 
            grilleClassesJustifiees.DataPropertyName = "Justifiees";
            grilleClassesJustifiees.FillWeight = 100F;
            grilleClassesJustifiees.HeaderText = "Justifiées";
            grilleClassesJustifiees.Name = "grilleClassesJustifiees";
            // 
            // grilleClassesNonJustifiees
            // 
            grilleClassesNonJustifiees.DataPropertyName = "NonJustifiees";
            grilleClassesNonJustifiees.FillWeight = 100F;
            grilleClassesNonJustifiees.HeaderText = "Non justifiées";
            grilleClassesNonJustifiees.Name = "grilleClassesNonJustifiees";
            // 
            // grilleClassesHeures
            // 
            grilleClassesHeures.DataPropertyName = "Heures";
            grilleClassesHeures.FillWeight = 100F;
            grilleClassesHeures.HeaderText = "Heures";
            grilleClassesHeures.Name = "grilleClassesHeures";
            // 
            // grilleClasses
            // 
            grilleClasses.AllowUserToAddRows = false;
            grilleClasses.AllowUserToDeleteRows = false;
            grilleClasses.AllowUserToResizeRows = false;
            grilleClasses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grilleClasses.BackgroundColor = Color.White;
            grilleClasses.BorderStyle = BorderStyle.None;
            grilleClasses.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grilleClasses.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(226, 242, 239);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.Padding = new Padding(8, 0, 0, 0);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(226, 242, 239);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(19, 78, 74);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(19, 78, 74);
            grilleClasses.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            grilleClasses.ColumnHeadersHeight = 38;
            grilleClasses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grilleClasses.Columns.AddRange(new DataGridViewColumn[] { grilleClassesLibelle, grilleClassesTotal, grilleClassesJustifiees, grilleClassesNonJustifiees, grilleClassesHeures });
            dataGridViewCellStyle2.Padding = new Padding(8, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(204, 235, 229);
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            grilleClasses.DefaultCellStyle = dataGridViewCellStyle2;
            grilleClasses.Dock = DockStyle.Fill;
            grilleClasses.EnableHeadersVisualStyles = false;
            grilleClasses.GridColor = Color.FromArgb(226, 236, 234);
            grilleClasses.MultiSelect = false;
            grilleClasses.Name = "grilleClasses";
            grilleClasses.ReadOnly = true;
            grilleClasses.RowHeadersVisible = false;
            grilleClasses.RowTemplate.Height = 34;
            grilleClasses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            // 
            // sousTitreEtudiant
            // 
            sousTitreEtudiant.AutoSize = true;
            sousTitreEtudiant.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            sousTitreEtudiant.ForeColor = Color.FromArgb(19, 78, 74);
            sousTitreEtudiant.Location = new Point(0, 0);
            sousTitreEtudiant.Name = "sousTitreEtudiant";
            sousTitreEtudiant.Text = "Par étudiant";
            // 
            // grilleEtudiantsLibelle
            // 
            grilleEtudiantsLibelle.DataPropertyName = "Libelle";
            grilleEtudiantsLibelle.FillWeight = 200F;
            grilleEtudiantsLibelle.HeaderText = "Étudiant";
            grilleEtudiantsLibelle.Name = "grilleEtudiantsLibelle";
            // 
            // grilleEtudiantsTotal
            // 
            grilleEtudiantsTotal.DataPropertyName = "Total";
            grilleEtudiantsTotal.FillWeight = 100F;
            grilleEtudiantsTotal.HeaderText = "Total";
            grilleEtudiantsTotal.Name = "grilleEtudiantsTotal";
            // 
            // grilleEtudiantsJustifiees
            // 
            grilleEtudiantsJustifiees.DataPropertyName = "Justifiees";
            grilleEtudiantsJustifiees.FillWeight = 100F;
            grilleEtudiantsJustifiees.HeaderText = "Justifiées";
            grilleEtudiantsJustifiees.Name = "grilleEtudiantsJustifiees";
            // 
            // grilleEtudiantsNonJustifiees
            // 
            grilleEtudiantsNonJustifiees.DataPropertyName = "NonJustifiees";
            grilleEtudiantsNonJustifiees.FillWeight = 100F;
            grilleEtudiantsNonJustifiees.HeaderText = "Non justifiées";
            grilleEtudiantsNonJustifiees.Name = "grilleEtudiantsNonJustifiees";
            // 
            // grilleEtudiantsHeures
            // 
            grilleEtudiantsHeures.DataPropertyName = "Heures";
            grilleEtudiantsHeures.FillWeight = 100F;
            grilleEtudiantsHeures.HeaderText = "Heures";
            grilleEtudiantsHeures.Name = "grilleEtudiantsHeures";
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
            grilleEtudiants.Columns.AddRange(new DataGridViewColumn[] { grilleEtudiantsLibelle, grilleEtudiantsTotal, grilleEtudiantsJustifiees, grilleEtudiantsNonJustifiees, grilleEtudiantsHeures });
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
            tableau.ColumnCount = 1;
            tableau.RowCount = 5;
            tableau.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableau.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            tableau.Controls.Add(etiquetteResume, 0, 0);
            tableau.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableau.Controls.Add(sousTitreClasse, 0, 1);
            tableau.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
            tableau.Controls.Add(grilleClasses, 0, 2);
            tableau.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableau.Controls.Add(sousTitreEtudiant, 0, 3);
            tableau.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));
            tableau.Controls.Add(grilleEtudiants, 0, 4);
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
            titre.Text = "Statistiques des absences";
            // 
            // StatistiqueView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableau);
            Controls.Add(titre);
            Name = "StatistiqueView";
            Size = new Size(900, 600);
            ((System.ComponentModel.ISupportInitialize)grilleClasses).EndInit();
            ((System.ComponentModel.ISupportInitialize)grilleEtudiants).EndInit();
            tableau.ResumeLayout(false);
            tableau.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label etiquetteResume;
        private Label sousTitreClasse;
        private DataGridViewTextBoxColumn grilleClassesLibelle;
        private DataGridViewTextBoxColumn grilleClassesTotal;
        private DataGridViewTextBoxColumn grilleClassesJustifiees;
        private DataGridViewTextBoxColumn grilleClassesNonJustifiees;
        private DataGridViewTextBoxColumn grilleClassesHeures;
        private DataGridView grilleClasses;
        private Label sousTitreEtudiant;
        private DataGridViewTextBoxColumn grilleEtudiantsLibelle;
        private DataGridViewTextBoxColumn grilleEtudiantsTotal;
        private DataGridViewTextBoxColumn grilleEtudiantsJustifiees;
        private DataGridViewTextBoxColumn grilleEtudiantsNonJustifiees;
        private DataGridViewTextBoxColumn grilleEtudiantsHeures;
        private DataGridView grilleEtudiants;
        private TableLayoutPanel tableau;
        private Label titre;
    }
}
