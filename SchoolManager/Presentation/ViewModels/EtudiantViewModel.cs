using System.ComponentModel;
using System.Windows.Input;

namespace SchoolManager.Presentation;

public class EtudiantViewModel : ViewModelBase
{
    private readonly IEtudiantService _etudiants;
    private readonly IClasseService _classes;
    private readonly INoteService _notes;
    private readonly IAbsenceService _absences;
    private Etudiant? _selection;
    private Etudiant _formulaire = Nouveau();
    private Classe? _classeInscription;
    private string _critere = "";
    private string _dossier = "";

    public EtudiantViewModel(IEtudiantService etudiants, IClasseService classes,
        INoteService notes, IAbsenceService absences)
    {
        (_etudiants, _classes, _notes, _absences) = (etudiants, classes, notes, absences);
        RechercherCommand = Commande(RechercherAsync);
        NouveauCommand = Commande(() => { Selection = null; return Task.CompletedTask; });
        EnregistrerCommand = Commande(EnregistrerAsync);
        InscrireCommand = Commande(InscrireAsync, () => Selection is not null && ClasseInscription is not null);
        SupprimerCommand = Commande(SupprimerAsync, () => Selection is not null);
    }

    public BindingList<Etudiant> Etudiants { get; } = [];
    public BindingList<Classe> Classes { get; } = [];

    public string Critere { get => _critere; set => Modifier(ref _critere, value); }
    public Classe? ClasseInscription { get => _classeInscription; set => Modifier(ref _classeInscription, value); }

    /// <summary>Copie modifiable : la liste ne change qu'après l'enregistrement.</summary>
    public Etudiant Formulaire { get => _formulaire; private set => Modifier(ref _formulaire, value); }

    /// <summary>Résumé du dossier : classe, moyenne, absences.</summary>
    public string Dossier { get => _dossier; private set => Modifier(ref _dossier, value); }

    public Etudiant? Selection
    {
        get => _selection;
        set
        {
            Modifier(ref _selection, value);
            Formulaire = value?.Copier() ?? Nouveau();
            Dossier = "";
            if (value is not null) _ = ExecuterAsync(() => ChargerDossierAsync(value));
        }
    }

    public ICommand RechercherCommand { get; }
    public ICommand NouveauCommand { get; }
    public ICommand EnregistrerCommand { get; }
    public ICommand InscrireCommand { get; }
    public ICommand SupprimerCommand { get; }

    public override async Task ChargerAsync()
    {
        Remplir(Classes, await _classes.ListerAsync());
        await RechercherAsync();
    }

    private async Task RechercherAsync() => Remplir(Etudiants, await _etudiants.RechercherAsync(Critere));

    private async Task ChargerDossierAsync(Etudiant etudiant)
    {
        var annee = await _classes.GetAnneeActiveAsync();
        var moyenne = await _notes.CalculerMoyenneAsync(etudiant.Id, annee.Id);
        var absences = await _absences.ListerParEtudiantAsync(etudiant.Id);
        if (Selection != etudiant) return; // la sélection a changé pendant le chargement

        Dossier = $"Classe : {(etudiant.ClasseActuelle == "" ? "non inscrit" : etudiant.ClasseActuelle)}\n" +
                  $"Moyenne générale : {(moyenne is null ? "aucune note" : $"{moyenne:0.00} / 20")}\n" +
                  $"Absences : {absences.Count} (non justifiées : {absences.Count(a => !a.Justifiee)})";
    }

    private async Task EnregistrerAsync()
    {
        await _etudiants.EnregistrerAsync(Formulaire);
        await ActualiserAsync(Formulaire.Id);
        Succes("Étudiant enregistré.");
    }

    private async Task InscrireAsync()
    {
        var annee = await _classes.GetAnneeActiveAsync();
        var id = Selection!.Id;
        await _etudiants.InscrireAsync(id, ClasseInscription!.Id, annee.Id);
        await ActualiserAsync(id);
        Succes($"Étudiant inscrit pour l'année {annee.Libelle}.");
    }

    private async Task SupprimerAsync()
    {
        if (!Confirmer($"Supprimer définitivement {Selection!.NomComplet} ?")) return;
        await _etudiants.SupprimerAsync(Selection.Id);
        await ActualiserAsync(null);
        Succes("Étudiant supprimé.");
    }

    private async Task ActualiserAsync(int? id)
    {
        await RechercherAsync();
        Selection = Etudiants.FirstOrDefault(e => e.Id == id);
    }

    private static Etudiant Nouveau() => new() { DateNaissance = DateTime.Today.AddYears(-15) };
}
