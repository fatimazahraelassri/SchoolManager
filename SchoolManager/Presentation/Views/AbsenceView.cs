namespace SchoolManager.Presentation;

public partial class AbsenceView : UserControl
{
    /// <summary>Utilisé par le concepteur de Visual Studio.</summary>
    public AbsenceView() => InitializeComponent();

    public AbsenceView(AbsenceViewModel vm) : this()
    {
        choixEnseignement.Lier(vm.Enseignements, nameof(Enseignement.Libelle), vm, nameof(vm.EnseignementSelectionne),
            () => vm.EnseignementSelectionne, e => vm.EnseignementSelectionne = e);
        choixEtudiant.Lier(vm.Etudiants, nameof(Etudiant.NomComplet), vm, nameof(vm.EtudiantSelectionne),
            () => vm.EtudiantSelectionne, e => vm.EtudiantSelectionne = e);
        grille.Lier(vm.Absences, vm, nameof(vm.Selection), () => vm.Selection, a => vm.Selection = a);

        champDate.Lier("Value", vm, nameof(vm.Date));
        champHeure.Lier("Text", vm, nameof(vm.Heure));
        champDuree.Lier("Text", vm, nameof(vm.Duree));
        champMotif.Lier("Text", vm, nameof(vm.Motif));

        boutonSaisir.Lier(vm.SaisirCommand);
        boutonModifier.Lier(vm.ModifierCommand);
        boutonJustifier.Lier(vm.JustifierCommand);
        boutonSupprimer.Lier(vm.SupprimerCommand);
    }
}
