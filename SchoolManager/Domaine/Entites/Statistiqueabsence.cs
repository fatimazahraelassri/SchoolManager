namespace SchoolManager.Domaine;

/// <summary>Une ligne de statistiques : une classe ou un étudiant.</summary>
public class StatistiqueAbsence
{
    public string Libelle { get; set; } = "";
    public int Total { get; set; }
    public int Justifiees { get; set; }
    public int Minutes { get; set; }

    public int NonJustifiees => Total - Justifiees;
    public double Heures => Math.Round(Minutes / 60.0, 1);
}