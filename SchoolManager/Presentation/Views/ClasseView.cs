namespace SchoolManager.Presentation;

public partial class ClasseView : UserControl
{
    /// <summary>Utilisé par le concepteur de Visual Studio.</summary>
    public ClasseView() => InitializeComponent();

    public ClasseView(ClasseViewModel vm) : this()
    {
        // Classe
        var formulaire = Liaisons.CreerSource(vm, nameof(vm.Formulaire), () => vm.Formulaire);
        champNom.Lier("Text", formulaire, nameof(Classe.Nom));
        champNiveau.Lier("Text", formulaire, nameof(Classe.Niveau));
        champCapacite.Lier("Text", vm, nameof(vm.Capacite));
        grilleClasses.Lier(vm.Classes, vm, nameof(vm.Selection), () => vm.Selection, c => vm.Selection = c);
        boutonEnregistrer.Lier(vm.EnregistrerCommand);
        boutonNouveau.Lier(vm.NouveauCommand);
        boutonSupprimer.Lier(vm.SupprimerCommand);

        // Année scolaire
        choixAnnee.Lier(vm.Annees, nameof(AnneeScolaire.Libelle), vm, nameof(vm.AnneeSelectionnee),
            () => vm.AnneeSelectionnee, a => vm.AnneeSelectionnee = a);
        champNouvelleAnnee.Lier("Text", vm, nameof(vm.NouvelleAnnee));
        boutonActiver.Lier(vm.ActiverAnneeCommand);
        boutonCreerAnnee.Lier(vm.CreerAnneeCommand);

        // Affectation des enseignants
        grilleEnseignements.Lier(vm.Enseignements, vm, nameof(vm.EnseignementSelectionne),
            () => vm.EnseignementSelectionne, e => vm.EnseignementSelectionne = e);
        choixEnseignant.Lier(vm.Enseignants, nameof(Enseignant.NomComplet), vm, nameof(vm.EnseignantChoisi),
            () => vm.EnseignantChoisi, e => vm.EnseignantChoisi = e);
        choixMatiere.Lier(vm.Matieres, nameof(Matiere.Nom), vm, nameof(vm.MatiereChoisie),
            () => vm.MatiereChoisie, m => vm.MatiereChoisie = m);
        champVolume.Lier("Text", vm, nameof(vm.VolumeHoraire));
        boutonAffecter.Lier(vm.AffecterCommand);
        boutonRetirer.Lier(vm.RetirerCommand);
    }
}
