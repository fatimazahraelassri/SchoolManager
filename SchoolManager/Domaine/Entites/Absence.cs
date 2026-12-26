namespace SchoolManager.Domaine;

public class Absence
{
    public int Id { get; set; }
    public DateTime Date { get; set; } = DateTime.Today;
    public TimeSpan HeureDebut { get; set; }
    public int DureeMinutes { get; set; }
    public bool Justifiee { get; set; }
    public string Motif { get; set; } = "";
    public int EtudiantId { get; set; }
    public int EnseignementId { get; set; }

    // Information lue par jointure
    public string NomMatiere { get; set; } = "";
}
