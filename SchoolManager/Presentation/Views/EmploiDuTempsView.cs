namespace SchoolManager.Presentation;

public partial class EmploiDuTempsView : UserControl
{
    /// <summary>Utilisé par le concepteur de Visual Studio.</summary>
    public EmploiDuTempsView() => InitializeComponent();

    public EmploiDuTempsView(EmploiDuTempsViewModel vm) : this()
    {
        grille.Lier(vm.Creneaux, vm, nameof(vm.Selection), () => vm.Selection, c => vm.Selection = c);

        // Un enseignant consulte son emploi du temps sans pouvoir le modifier.
        panneauDroite.Visible = vm.PeutModifier;

        choixEnseignement.Lier(vm.Enseignements, nameof(Enseignement.Libelle), vm, nameof(vm.EnseignementChoisi),
            () => vm.EnseignementChoisi, e => vm.EnseignementChoisi = e);
        choixJour.Lier(vm.Jours, vm.Jours[vm.IndexJour], jour => vm.IndexJour = Array.IndexOf(vm.Jours, jour));
        champDebut.Lier("Text", vm, nameof(vm.HeureDebut));
        champFin.Lier("Text", vm, nameof(vm.HeureFin));
        champSalle.Lier("Text", vm, nameof(vm.Salle));

        boutonAjouter.Lier(vm.AjouterCommand);
        boutonSupprimer.Lier(vm.SupprimerCommand);
    }
}
