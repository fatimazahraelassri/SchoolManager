namespace SchoolManager.Presentation;

public partial class MatiereView : UserControl
{
    /// <summary>Utilisé par le concepteur de Visual Studio.</summary>
    public MatiereView() => InitializeComponent();

    public MatiereView(MatiereViewModel vm) : this()
    {
        var formulaire = Liaisons.CreerSource(vm, nameof(vm.Formulaire), () => vm.Formulaire);
        champCode.Lier("Text", formulaire, nameof(Matiere.Code));
        champNom.Lier("Text", formulaire, nameof(Matiere.Nom));
        champCoefficient.Lier("Text", vm, nameof(vm.Coefficient));

        grille.Lier(vm.Matieres, vm, nameof(vm.Selection), () => vm.Selection, m => vm.Selection = m);

        boutonEnregistrer.Lier(vm.EnregistrerCommand);
        boutonNouveau.Lier(vm.NouveauCommand);
        boutonSupprimer.Lier(vm.SupprimerCommand);
    }
}
