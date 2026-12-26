using System.ComponentModel;
using System.Windows.Input;

namespace SchoolManager.Presentation;

public class EmploiDuTempsViewModel : ViewModelBase
{
    private readonly IEmploiDuTempsService _service;
    private readonly IClasseService _classes;
    private Creneau? _selection;
    private Enseignement? _enseignement;

    public EmploiDuTempsViewModel(IEmploiDuTempsService service, IClasseService classes)
    {
        (_service, _classes) = (service, classes);
        AjouterCommand = Commande(AjouterAsync, () => EnseignementChoisi is not null);
        SupprimerCommand = Commande(SupprimerAsync, () => Selection is not null);
    }

    public bool PeutModifier => _service.PeutModifier;
    public BindingList<Creneau> Creneaux { get; } = [];
    public BindingList<Enseignement> Enseignements { get; } = [];
    public string[] Jours => Creneau.Jours;

    public Creneau? Selection { get => _selection; set => Modifier(ref _selection, value); }
    public Enseignement? EnseignementChoisi { get => _enseignement; set => Modifier(ref _enseignement, value); }
    public int IndexJour { get; set; }
    public string HeureDebut { get; set; } = "08:00";
    public string HeureFin { get; set; } = "10:00";
    public string Salle { get; set; } = "";

    public ICommand AjouterCommand { get; }
    public ICommand SupprimerCommand { get; }

    public override async Task ChargerAsync()
    {
        var annee = await _classes.GetAnneeActiveAsync();
        Remplir(Enseignements, await _classes.ListerEnseignementsAccessiblesAsync(annee.Id));
        await ChargerCreneauxAsync();
    }

    private async Task ChargerCreneauxAsync()
    {
        var annee = await _classes.GetAnneeActiveAsync();
        Remplir(Creneaux, await _service.ListerAsync(annee.Id));
    }

    private async Task AjouterAsync()
    {
        await _service.AjouterAsync(new Creneau
        {
            EnseignementId = EnseignementChoisi!.Id,
            Jour = IndexJour + 1,
            HeureDebut = LireHeure(HeureDebut, "Heure de début"),
            HeureFin = LireHeure(HeureFin, "Heure de fin"),
            Salle = Salle
        });
        await ChargerCreneauxAsync();
        Succes("Séance ajoutée.");
    }

    private async Task SupprimerAsync()
    {
        if (!Confirmer($"Supprimer la séance {Selection!.NomJour} {Selection.Horaire} ({Selection.NomClasse}) ?")) return;
        await _service.SupprimerAsync(Selection.Id);
        await ChargerCreneauxAsync();
        Succes("Séance supprimée.");
    }
}
