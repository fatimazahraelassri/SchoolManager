namespace SchoolManager.Domaine;

public class Classe
{
    public int Id { get; set; }
    public string Nom { get; set; } = "";
    public string Niveau { get; set; } = "";
    public int Capacite { get; set; } = 30;

    public Classe Copier() => (Classe)MemberwiseClone();
}
