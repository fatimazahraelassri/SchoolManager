using System.ComponentModel;
using System.Windows.Input;

namespace SchoolManager.Presentation;

public class AbsenceViewModel : ViewModelBase
{
    private readonly IAbsenceService _absences;
    private readonly IClasseService _classes;
    private readonly IEtudiantService _etudiants;
    private Enseignement? _enseignement;
    private Etudiant? _etudiant;
    private Absence? _selection;
    private DateTime _date = DateTime.Today;
    private string _heure = "08:00";
    private string _duree = "60";
    private string _motif = "";

    public AbsenceViewModel(IAbsenceService absences, IClasseService classes, IEtudiantService etudiants)
    {
        (_absences, _classes, _etudiants) = (absences, classes, etudiants);
        SaisirCommand = Commande(SaisirAsync,
            () => EnseignementSelectionne is not null && EtudiantSelectionne is not null);
        ModifierCommand = Commande(ModifierAsync, () => Selection is not null);
        JustifierCommand = Commande(JustifierAsync, () => Selection is { Justifiee: false });
        SupprimerCommand = Commande(SupprimerAsync, () => Selection is not null);
    }

    public BindingList<Enseignement> Enseignements { get; } = [];
    public BindingList<Etudiant> Etudiants { get; } = [];
    public BindingList<Absence> Absences { get; } = [];

    public DateTime Date { get => _date; set => Modifier(ref _date, value); }
    public string Heure { get => _heure; set => Modifier(ref _heure, value); }
    public string Duree { get => _duree; set => Modifier(ref _duree, value); }
    public string Motif { get => _motif; set => Modifier(ref _motif, value); }

    public Enseignement? EnseignementSelectionne
    {
        get => _enseignement;
        set
        {
            Modifier(ref _enseignement, value);
            EtudiantSelectionne = null;
            Etudiants.Clear();
            if (value is not null) _ = ExecuterAsync(() => ChargerEtudiantsAsync(value));
        }
    }

    public Etudiant? EtudiantSelectionne
    {
        get => _etudiant;
        set
        {
            Modifier(ref _etudiant, value);
            Absences.Clear();
            if (value is not null) _ = ExecuterAsync(() => ChargerAbsencesAsync(value));
        }
    }

    /// <summary>Sélectionner une absence recopie ses valeurs dans le formulaire.</summary>
    public Absence? Selection
    {
        get => _selection;
        set
        {
            Modifier(ref _selection, value);
            if (value is null) return;
            Date = value.Date;
            Heure = value.HeureDebut.ToString(@"hh\:mm");
            Duree = value.DureeMinutes.ToString();
            Motif = value.Motif;
        }
    }

    public ICommand SaisirCommand { get; }
    public ICommand ModifierCommand { get; }
    public ICommand JustifierCommand { get; }
    public ICommand SupprimerCommand { get; }

    public override async Task ChargerAsync()
    {
        var annee = await _classes.GetAnneeActiveAsync();
        Remplir(Enseignements, await _classes.ListerEnseignementsAccessiblesAsync(annee.Id));
    }

    private async Task ChargerEtudiantsAsync(Enseignement enseignement)
    {
        var liste = await _etudiants.ListerParClasseAsync(enseignement.ClasseId, enseignement.AnneeId);
        if (EnseignementSelectionne == enseignement) Remplir(Etudiants, liste);
    }

    private async Task ChargerAbsencesAsync(Etudiant etudiant)
    {
        var liste = await _absences.ListerParEtudiantAsync(etudiant.Id);
        if (EtudiantSelectionne == etudiant) Remplir(Absences, liste);
    }

    private async Task SaisirAsync()
    {
        var absence = LireFormulaire();
        absence.EtudiantId = EtudiantSelectionne!.Id;
        absence.EnseignementId = EnseignementSelectionne!.Id;
        await _absences.SaisirAsync(absence);
        await ChargerAbsencesAsync(EtudiantSelectionne);
        Motif = "";
        Succes("Absence enregistrée.");
    }

    private async Task ModifierAsync()
    {
        var absence = LireFormulaire();
        absence.Id = Selection!.Id;
        await _absences.ModifierAsync(absence);
        await ChargerAbsencesAsync(EtudiantSelectionne!);
        Succes("Absence modifiée.");
    }

    private async Task JustifierAsync()
    {
        await _absences.JustifierAsync(Selection!.Id, Motif);
        await ChargerAbsencesAsync(EtudiantSelectionne!);
        Succes("Absence justifiée.");
    }

    private async Task SupprimerAsync()
    {
        if (!Confirmer($"Supprimer l'absence du {Selection!.Date:dd/MM/yyyy} ?")) return;
        await _absences.SupprimerAsync(Selection.Id);
        await ChargerAbsencesAsync(EtudiantSelectionne!);
        Succes("Absence supprimée.");
    }

    private Absence LireFormulaire() => new()
    {
        Date = Date,
        HeureDebut = LireHeure(Heure, "Heure de début"),
        DureeMinutes = LireEntier(Duree, "Durée"),
        Motif = Motif.Trim()
    };
}
