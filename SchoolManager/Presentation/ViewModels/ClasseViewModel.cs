using System.ComponentModel;
using System.Windows.Input;

namespace SchoolManager.Presentation;

public class ClasseViewModel : ViewModelBase
{
    private readonly IClasseService _classes;
    private readonly IEnseignantService _enseignants;
    private readonly IMatiereService _matieres;
    private Classe? _selection;
    private Classe _formulaire = new();
    private string _capacite = "30";
    private AnneeScolaire? _annee;
    private string _nouvelleAnnee = "";
    private Enseignement? _enseignement;
    private Enseignant? _enseignant;
    private Matiere? _matiere;

    public ClasseViewModel(IClasseService classes, IEnseignantService enseignants, IMatiereService matieres)
    {
        (_classes, _enseignants, _matieres) = (classes, enseignants, matieres);
        NouveauCommand = Commande(() => { Selection = null; return Task.CompletedTask; });
        EnregistrerCommand = Commande(EnregistrerAsync);
        SupprimerCommand = Commande(SupprimerAsync, () => Selection is not null);
        AffecterCommand = Commande(AffecterAsync, () =>
            Selection is not null && AnneeSelectionnee is not null &&
            EnseignantChoisi is not null && MatiereChoisie is not null);
        RetirerCommand = Commande(RetirerAsync, () => EnseignementSelectionne is not null);
        CreerAnneeCommand = Commande(CreerAnneeAsync);
        ActiverAnneeCommand = Commande(ActiverAnneeAsync, () => AnneeSelectionnee is { EstActive: false });
    }

    public BindingList<Classe> Classes { get; } = [];
    public BindingList<AnneeScolaire> Annees { get; } = [];
    public BindingList<Enseignement> Enseignements { get; } = [];
    public BindingList<Enseignant> Enseignants { get; } = [];
    public BindingList<Matiere> Matieres { get; } = [];

    // Classe
    public Classe Formulaire { get => _formulaire; private set => Modifier(ref _formulaire, value); }
    public string Capacite { get => _capacite; set => Modifier(ref _capacite, value); }

    public Classe? Selection
    {
        get => _selection;
        set
        {
            Modifier(ref _selection, value);
            Formulaire = value?.Copier() ?? new Classe();
            Capacite = Formulaire.Capacite.ToString();
            _ = ExecuterAsync(ChargerEnseignementsAsync);
        }
    }

    // Année scolaire
    public string NouvelleAnnee { get => _nouvelleAnnee; set => Modifier(ref _nouvelleAnnee, value); }

    public AnneeScolaire? AnneeSelectionnee
    {
        get => _annee;
        set
        {
            Modifier(ref _annee, value);
            _ = ExecuterAsync(ChargerEnseignementsAsync);
        }
    }

    // Affectation d'un enseignant
    public Enseignement? EnseignementSelectionne { get => _enseignement; set => Modifier(ref _enseignement, value); }
    public Enseignant? EnseignantChoisi { get => _enseignant; set => Modifier(ref _enseignant, value); }
    public Matiere? MatiereChoisie { get => _matiere; set => Modifier(ref _matiere, value); }
    public string VolumeHoraire { get; set; } = "60";

    public ICommand NouveauCommand { get; }
    public ICommand EnregistrerCommand { get; }
    public ICommand SupprimerCommand { get; }
    public ICommand AffecterCommand { get; }
    public ICommand RetirerCommand { get; }
    public ICommand CreerAnneeCommand { get; }
    public ICommand ActiverAnneeCommand { get; }

    public override async Task ChargerAsync()
    {
        Remplir(Enseignants, await _enseignants.ListerAsync());
        Remplir(Matieres, await _matieres.ListerAsync());
        await ChargerAnneesAsync(null);
        await ChargerClassesAsync(null);
    }

    private async Task ChargerClassesAsync(int? id)
    {
        Remplir(Classes, await _classes.ListerAsync());
        Selection = Classes.FirstOrDefault(c => c.Id == id);
    }

    private async Task ChargerAnneesAsync(int? id)
    {
        Remplir(Annees, await _classes.ListerAnneesAsync());
        AnneeSelectionnee = Annees.FirstOrDefault(a => a.Id == id) ?? Annees.FirstOrDefault(a => a.EstActive);
    }

    private async Task ChargerEnseignementsAsync()
    {
        var (classe, annee) = (Selection, AnneeSelectionnee);
        List<Enseignement> liste = classe is null || annee is null
            ? []
            : await _classes.ListerEnseignementsAsync(classe.Id, annee.Id);
        if (classe == Selection && annee == AnneeSelectionnee) Remplir(Enseignements, liste);
    }

    private async Task EnregistrerAsync()
    {
        Formulaire.Capacite = LireEntier(Capacite, "Capacité");
        await _classes.EnregistrerAsync(Formulaire);
        await ChargerClassesAsync(Formulaire.Id);
        Succes("Classe enregistrée.");
    }

    private async Task SupprimerAsync()
    {
        if (!Confirmer($"Supprimer définitivement la classe {Selection!.Nom} ?")) return;
        await _classes.SupprimerAsync(Selection.Id);
        await ChargerClassesAsync(null);
        Succes("Classe supprimée.");
    }

    private async Task AffecterAsync()
    {
        await _classes.AffecterEnseignantAsync(EnseignantChoisi!.Id, MatiereChoisie!.Id, Selection!.Id,
            AnneeSelectionnee!.Id, LireEntier(VolumeHoraire, "Volume horaire"));
        await ChargerEnseignementsAsync();
        Succes("Enseignant affecté à la classe.");
    }

    private async Task RetirerAsync()
    {
        if (!Confirmer($"Retirer {EnseignementSelectionne!.Libelle} ? Ses séances seront supprimées.")) return;
        await _classes.RetirerEnseignementAsync(EnseignementSelectionne.Id);
        await ChargerEnseignementsAsync();
        Succes("Affectation retirée.");
    }

    private async Task CreerAnneeAsync()
    {
        var annee = new AnneeScolaire { Libelle = NouvelleAnnee };
        await _classes.CreerAnneeAsync(annee);
        NouvelleAnnee = "";
        await ChargerAnneesAsync(annee.Id);
        Succes($"Année {annee.Libelle} créée.");
    }

    private async Task ActiverAnneeAsync()
    {
        var annee = AnneeSelectionnee!;
        await _classes.ActiverAnneeAsync(annee.Id);
        await ChargerAnneesAsync(annee.Id);
        Succes($"L'année {annee.Libelle} est maintenant active.");
    }
}
