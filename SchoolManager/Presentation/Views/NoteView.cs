namespace SchoolManager.Presentation;

public partial class NoteView : UserControl
{
    /// <summary>Utilisé par le concepteur de Visual Studio.</summary>
    public NoteView() => InitializeComponent();

    public NoteView(NoteViewModel vm) : this()
    {
        choixEnseignement.Lier(vm.Enseignements, nameof(Enseignement.Libelle), vm, nameof(vm.EnseignementSelectionne),
            () => vm.EnseignementSelectionne, e => vm.EnseignementSelectionne = e);
        choixEvaluation.Lier(vm.Evaluations, nameof(Evaluation.Libelle), vm, nameof(vm.EvaluationSelectionnee),
            () => vm.EvaluationSelectionnee, e => vm.EvaluationSelectionnee = e);
        grille.Lier(vm.Notes, vm, nameof(vm.Selection), () => vm.Selection, l => vm.Selection = l);
        etiquetteMoyenne.Afficher("Text", vm, nameof(vm.Moyenne));

        champTitre.Lier("Text", vm, nameof(vm.Titre));
        choixPeriode.Lier(vm.Periodes, vm.Periode, p => vm.Periode = p);
        champDate.Lier("Value", vm, nameof(vm.Date));

        boutonCreer.Lier(vm.CreerEvaluationCommand);
        boutonSaisir.Lier(vm.SaisirNoteCommand);
        boutonSupprimer.Lier(vm.SupprimerNoteCommand);

        // Chaque caractère saisi est transmis tout de suite au ViewModel.
        grille.CurrentCellDirtyStateChanged += (_, _) =>
        {
            if (grille.IsCurrentCellDirty) grille.CommitEdit(DataGridViewDataErrorContexts.Commit);
        };
    }
}
