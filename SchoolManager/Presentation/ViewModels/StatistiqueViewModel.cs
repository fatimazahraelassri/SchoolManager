using System.ComponentModel;

namespace SchoolManager.Presentation;

public class StatistiqueViewModel(IStatistiqueService statistiques, IClasseService classes) : ViewModelBase
{
    private string _resume = "";

    public BindingList<StatistiqueAbsence> ParClasse { get; } = [];
    public BindingList<StatistiqueAbsence> ParEtudiant { get; } = [];
    public string Resume { get => _resume; private set => Modifier(ref _resume, value); }

    public override async Task ChargerAsync()
    {
        var annee = await classes.GetAnneeActiveAsync();
        Remplir(ParClasse, await statistiques.AbsencesParClasseAsync(annee.Id));
        Remplir(ParEtudiant, await statistiques.AbsencesParEtudiantAsync(annee.Id));
        Resume = $"Année {annee.Libelle} : {ParClasse.Sum(s => s.Total)} absence(s), " +
                 $"dont {ParClasse.Sum(s => s.NonJustifiees)} non justifiée(s).";
    }
}
