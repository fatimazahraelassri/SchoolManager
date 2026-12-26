namespace SchoolManager.Donnees;

public class InscriptionRepository(IDbConnectionFactory fabrique) : RepositoryBase(fabrique), IInscriptionRepository
{
    public async Task AjouterAsync(Inscription i) =>
        i.Id = await InsererAsync("""
            INSERT INTO inscription (date_inscription, id_etudiant, id_classe, id_annee)
            VALUES (@date, @etudiant, @classe, @annee)
            """,
            ("@date", i.DateInscription.Date), ("@etudiant", i.EtudiantId),
            ("@classe", i.ClasseId), ("@annee", i.AnneeId));

    public async Task<bool> ExisteAsync(int etudiantId, int anneeId) =>
        await CompterAsync(
            "SELECT COUNT(*) FROM inscription WHERE id_etudiant = @etudiant AND id_annee = @annee",
            ("@etudiant", etudiantId), ("@annee", anneeId)) > 0;

    public async Task<bool> EstInscritAsync(int etudiantId, int classeId, int anneeId) =>
        await CompterAsync("""
            SELECT COUNT(*) FROM inscription
            WHERE id_etudiant = @etudiant AND id_classe = @classe AND id_annee = @annee
            """,
            ("@etudiant", etudiantId), ("@classe", classeId), ("@annee", anneeId)) > 0;
}