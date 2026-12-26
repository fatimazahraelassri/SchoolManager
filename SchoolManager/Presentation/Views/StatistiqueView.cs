namespace SchoolManager.Presentation;

public partial class StatistiqueView : UserControl
{
    /// <summary>Utilisé par le concepteur de Visual Studio.</summary>
    public StatistiqueView() => InitializeComponent();

    public StatistiqueView(StatistiqueViewModel vm) : this()
    {
        etiquetteResume.Afficher("Text", vm, nameof(vm.Resume));
        grilleClasses.Lier(vm.ParClasse);
        grilleEtudiants.Lier(vm.ParEtudiant);
    }
}