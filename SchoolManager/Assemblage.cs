using SchoolManager.Presentation;

namespace SchoolManager;

/// <summary>
/// Crée les objets et les relie : repositories, puis services, puis ViewModels.
/// C'est le seul endroit qui connaît les classes concrètes (injection de dépendances).
/// </summary>
public static class Assemblage
{
    public static MainViewModel Creer(IDbConnectionFactory fabrique)
    {
        // Données
        var etudiantRepo = new EtudiantRepository(fabrique);
        var inscriptionRepo = new InscriptionRepository(fabrique);
        var evaluationRepo = new EvaluationRepository(fabrique);
        var classeRepo = new ClasseRepository(fabrique);
        var enseignementRepo = new EnseignementRepository(fabrique);
        var utilisateurRepo = new UtilisateurRepository(fabrique);
        var hasher = new PasswordHasher();

        // Services
        var auth = new AuthService(utilisateurRepo, hasher);
        var etudiants = new EtudiantService(etudiantRepo, inscriptionRepo, classeRepo, auth);
        var notes = new NoteService(evaluationRepo, enseignementRepo, inscriptionRepo, auth);
        var statistiques = new StatistiqueService(new StatistiqueRepository(fabrique), auth);
        var enseignants = new EnseignantService(new EnseignantRepository(fabrique), auth);
        var matieres = new MatiereService(new MatiereRepository(fabrique), auth);
        var utilisateurs = new UtilisateurService(utilisateurRepo, hasher, auth);
        var emploiDuTemps = new EmploiDuTempsService(new CreneauRepository(fabrique), auth);
        var classes = new ClasseService(classeRepo, new AnneeScolaireRepository(fabrique), enseignementRepo, auth);
        var absences = new AbsenceService(new AbsenceRepository(fabrique), enseignementRepo, inscriptionRepo, auth);

        // Menu : titre, écran, rôles autorisés
        const Role admin = Role.Administrateur, secretaire = Role.Secretaire, enseignant = Role.Enseignant;
        PageMenu[] pages =
        [
            new("Mes classes", () => new MesClassesViewModel(classes, etudiants), enseignant),
            new("Étudiants", () => new EtudiantViewModel(etudiants, classes, notes, absences), admin, secretaire),
            new("Enseignants", () => new EnseignantViewModel(enseignants), admin),
            new("Matières", () => new MatiereViewModel(matieres), admin),
            new("Classes", () => new ClasseViewModel(classes, enseignants, matieres), admin),
            new("Emploi du temps", () => new EmploiDuTempsViewModel(emploiDuTemps, classes), admin, secretaire, enseignant),
            new("Notes", () => new NoteViewModel(notes, classes), admin, enseignant),
            new("Absences", () => new AbsenceViewModel(absences, classes, etudiants), admin, secretaire, enseignant),
            new("Statistiques", () => new StatistiqueViewModel(statistiques, classes), admin, secretaire),
            new("Utilisateurs", () => new UtilisateurViewModel(utilisateurs, enseignants), admin)
        ];

        return new MainViewModel(auth, pages);
    }
}
