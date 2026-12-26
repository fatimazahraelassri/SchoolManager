using System.ComponentModel;
using System.Windows.Input;

namespace SchoolManager.Presentation;

/// <summary>Une ligne de la grille : un étudiant et le texte saisi pour sa note.</summary>
public class LigneNote(Note note)
{
    public Note Note { get; } = note;
    public string NomEtudiant => Note.NomEtudiant;
    public string Saisie { get; set; } = note.Valeur is { } valeur ? ViewModelBase.EcrireDecimal(valeur) : "";
}

public class NoteViewModel : ViewModelBase
{
    private readonly INoteService _notes;
    private readonly IClasseService _classes;
    private Enseignement? _enseignement;
    private Evaluation? _evaluation;
    private LigneNote? _selection;
    private string _titre = "";
    private string _moyenne = "";

    public NoteViewModel(INoteService notes, IClasseService classes)
    {
        (_notes, _classes) = (notes, classes);
        CreerEvaluationCommand = Commande(CreerEvaluationAsync, () => EnseignementSelectionne is not null);
        SaisirNoteCommand = Commande(SaisirNotesAsync, () => EvaluationSelectionnee is not null);
        SupprimerNoteCommand = Commande(SupprimerNoteAsync, () => Selection?.Note.Valeur is not null);
    }

    public BindingList<Enseignement> Enseignements { get; } = [];
    public BindingList<Evaluation> Evaluations { get; } = [];
    public BindingList<LigneNote> Notes { get; } = [];
    public int[] Periodes { get; } = [1, 2, 3];

    public string Titre { get => _titre; set => Modifier(ref _titre, value); }
    public int Periode { get; set; } = 1;
    public DateTime Date { get; set; } = DateTime.Today;
    public string Moyenne { get => _moyenne; private set => Modifier(ref _moyenne, value); }

    public Enseignement? EnseignementSelectionne
    {
        get => _enseignement;
        set
        {
            Modifier(ref _enseignement, value);
            EvaluationSelectionnee = null;
            Evaluations.Clear();
            if (value is not null) _ = ExecuterAsync(() => ChargerEvaluationsAsync(value));
        }
    }

    public Evaluation? EvaluationSelectionnee
    {
        get => _evaluation;
        set
        {
            Modifier(ref _evaluation, value);
            Notes.Clear();
            if (value is not null) _ = ExecuterAsync(() => ChargerNotesAsync(value));
        }
    }

    public LigneNote? Selection
    {
        get => _selection;
        set
        {
            Modifier(ref _selection, value);
            Moyenne = "";
            if (value is not null) _ = ExecuterAsync(() => ChargerMoyenneAsync(value));
        }
    }

    public ICommand CreerEvaluationCommand { get; }
    public ICommand SaisirNoteCommand { get; }
    public ICommand SupprimerNoteCommand { get; }

    public override async Task ChargerAsync()
    {
        var annee = await _classes.GetAnneeActiveAsync();
        Remplir(Enseignements, await _classes.ListerEnseignementsAccessiblesAsync(annee.Id));
    }

    private async Task ChargerEvaluationsAsync(Enseignement enseignement)
    {
        var liste = await _notes.ListerEvaluationsAsync(enseignement.Id);
        if (EnseignementSelectionne == enseignement) Remplir(Evaluations, liste);
    }

    private async Task ChargerNotesAsync(Evaluation evaluation)
    {
        var liste = await _notes.ListerNotesAsync(evaluation.Id);
        if (EvaluationSelectionnee == evaluation) Remplir(Notes, liste.Select(n => new LigneNote(n)));
    }

    private async Task ChargerMoyenneAsync(LigneNote ligne)
    {
        var annee = await _classes.GetAnneeActiveAsync();
        var moyenne = await _notes.CalculerMoyenneAsync(ligne.Note.EtudiantId, annee.Id);
        if (Selection == ligne)
            Moyenne = $"Moyenne générale de {ligne.Note.NomEtudiant} : " +
                      (moyenne is null ? "aucune note" : $"{moyenne:0.00} / 20");
    }

    private async Task CreerEvaluationAsync()
    {
        var evaluation = new Evaluation
        {
            Titre = Titre.Trim(), Periode = Periode, Date = Date, EnseignementId = EnseignementSelectionne!.Id
        };
        await _notes.CreerEvaluationAsync(evaluation);
        await ChargerEvaluationsAsync(EnseignementSelectionne);
        EvaluationSelectionnee = Evaluations.FirstOrDefault(e => e.Id == evaluation.Id);
        Titre = "";
        Succes("Évaluation créée : vous pouvez saisir les notes.");
    }

    private async Task SaisirNotesAsync()
    {
        // On lit toutes les saisies d'abord : une erreur empêche tout enregistrement.
        var saisies = Notes
            .Where(l => !string.IsNullOrWhiteSpace(l.Saisie))
            .Select(l => (l.Note.EtudiantId, Valeur: LireNote(l)))
            .ToList();

        var evaluation = EvaluationSelectionnee!;
        foreach (var (etudiantId, valeur) in saisies)
            await _notes.SaisirNoteAsync(evaluation.Id, etudiantId, valeur);

        await ChargerNotesAsync(evaluation);
        Succes($"{saisies.Count} note(s) enregistrée(s).");
    }

    private static decimal LireNote(LigneNote ligne)
    {
        var valeur = LireDecimal(ligne.Saisie, $"Note de {ligne.Note.NomEtudiant}");
        return valeur is >= 0 and <= 20
            ? valeur
            : throw new MetierException($"Note de {ligne.Note.NomEtudiant} : elle doit être comprise entre 0 et 20.");
    }

    private async Task SupprimerNoteAsync()
    {
        var note = Selection!.Note;
        if (!Confirmer($"Supprimer la note de {note.NomEtudiant} ?")) return;
        await _notes.SupprimerNoteAsync(note.EvaluationId, note.EtudiantId);
        await ChargerNotesAsync(EvaluationSelectionnee!);
        Succes("Note supprimée.");
    }
}
