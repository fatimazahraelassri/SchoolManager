namespace SchoolManager.Domaine;

public class Inscription
{
    public int Id { get; set; }
    public DateTime DateInscription { get; set; } = DateTime.Today;
    public int EtudiantId { get; set; }
    public int ClasseId { get; set; }
    public int AnneeId { get; set; }
}