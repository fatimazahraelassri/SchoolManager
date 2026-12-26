namespace SchoolManager.Domaine;

/// <summary>Un enseignant enseigne une matière à une classe pendant une année.</summary>
public class Enseignement
{
    public int Id { get; set; }
    public int VolumeHoraire { get; set; }
    public int EnseignantId { get; set; }
    public int MatiereId { get; set; }
    public int ClasseId { get; set; }
    public int AnneeId { get; set; }

    // Informations lues par jointure
    public string NomEnseignant { get; set; } = "";
    public string NomMatiere { get; set; } = "";
    public string NomClasse { get; set; } = "";

    public string Libelle => $"{NomClasse} - {NomMatiere} ({NomEnseignant})";
}
