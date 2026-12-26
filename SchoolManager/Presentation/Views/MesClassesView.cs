namespace SchoolManager.Presentation;

public partial class MesClassesView : UserControl
{
    /// <summary>Utilisé par le concepteur de Visual Studio.</summary>
    public MesClassesView() => InitializeComponent();

    public MesClassesView(MesClassesViewModel vm) : this()
    {
        grilleEnseignements.Lier(vm.Enseignements, vm, nameof(vm.Selection), () => vm.Selection, e => vm.Selection = e);
        grilleEtudiants.Lier(vm.Etudiants);
    }
}
