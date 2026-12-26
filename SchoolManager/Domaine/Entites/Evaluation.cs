namespace SchoolManager.Domaine;

public class Evaluation
{
    public int Id { get; set; }
    public string Titre { get; set; } = "";
    public int Periode { get; set; } = 1;
    public DateTime Date { get; set; } = DateTime.Today;
    public int EnseignementId { get; set; }

    public string Libelle => $"{Titre} - période {Periode} ({Date:dd/MM/yyyy})";
}