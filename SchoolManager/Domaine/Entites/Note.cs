namespace SchoolManager.Domaine;

public class Note
{
    public int Id { get; set; }
    /// <summary>Note sur 20 ; null tant que l'étudiant n'est pas noté.</summary>
    public decimal? Valeur { get; set; }
    public int EvaluationId { get; set; }
    public int EtudiantId { get; set; }

    // Informations lues par jointure
    public string NomEtudiant { get; set; } = "";
    public int MatiereId { get; set; }
    public decimal Coefficient { get; set; }
}