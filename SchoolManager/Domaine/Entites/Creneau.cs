namespace SchoolManager.Domaine;

/// <summary>Une séance de l'emploi du temps.</summary>
public class Creneau
{
    public static readonly string[] Jours = ["Lundi", "Mardi", "Mercredi", "Jeudi", "Vendredi", "Samedi"];

    public int Id { get; set; }
    /// <summary>1 = lundi ... 6 = samedi.</summary>
    public int Jour { get; set; } = 1;
    public TimeSpan HeureDebut { get; set; }
    public TimeSpan HeureFin { get; set; }
    public string Salle { get; set; } = "";
    public int EnseignementId { get; set; }

    // Informations lues par jointure
    public string NomClasse { get; set; } = "";
    public string NomMatiere { get; set; } = "";
    public string NomEnseignant { get; set; } = "";

    public string NomJour => Jours[Jour - 1];
    public string Horaire => $@"{HeureDebut:hh\:mm} - {HeureFin:hh\:mm}";
}
