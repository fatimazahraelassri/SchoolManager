namespace SchoolManager.Presentation;

public partial class EtudiantView : UserControl
{
    /// <summary>Utilisé par le concepteur de Visual Studio.</summary>
    public EtudiantView() => InitializeComponent();

    public EtudiantView(EtudiantViewModel vm) : this()
    {
        var formulaire = Liaisons.CreerSource(vm, nameof(vm.Formulaire), () => vm.Formulaire);
        champMatricule.Lier("Text", formulaire, nameof(Etudiant.Matricule));
        champNom.Lier("Text", formulaire, nameof(Etudiant.Nom));
        champPrenom.Lier("Text", formulaire, nameof(Etudiant.Prenom));
        champNaissance.Lier("Value", formulaire, nameof(Etudiant.DateNaissance));
        champTelephone.Lier("Text", formulaire, nameof(Etudiant.Telephone));
        champEmail.Lier("Text", formulaire, nameof(Etudiant.Email));
        champAdresse.Lier("Text", formulaire, nameof(Etudiant.Adresse));

        grille.Lier(vm.Etudiants, vm, nameof(vm.Selection), () => vm.Selection, e => vm.Selection = e);
        choixClasse.Lier(vm.Classes, nameof(Classe.Nom), vm, nameof(vm.ClasseInscription),
            () => vm.ClasseInscription, c => vm.ClasseInscription = c);
        champCritere.Lier("Text", vm, nameof(vm.Critere));
        etiquetteDossier.Afficher("Text", vm, nameof(vm.Dossier));

        boutonRechercher.Lier(vm.RechercherCommand);
        boutonEnregistrer.Lier(vm.EnregistrerCommand);
        boutonNouveau.Lier(vm.NouveauCommand);
        boutonSupprimer.Lier(vm.SupprimerCommand);
        boutonInscrire.Lier(vm.InscrireCommand);

        // La touche Entrée lance la recherche.
        Load += (_, _) => ParentForm!.AcceptButton = boutonRechercher;
    }
}
