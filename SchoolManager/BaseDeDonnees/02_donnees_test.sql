-- SchoolManager : données de test (à importer après 01_creation_tables.sql)
-- Personnes fictives. Comptes de démonstration, à ne pas utiliser en situation réelle :
--   admin      / Admin2026!    (Administrateur)
--   secretaire / Secret2026!   (Personnel administratif)
--   prof       / Prof2026!     (Enseignant : Karim Alaoui)

SET NAMES utf8mb4;
USE schoolmanager;

INSERT INTO annee_scolaire (id_annee, libelle, est_active) VALUES
    (1, '2025-2026', 0),
    (2, '2026-2027', 1);

INSERT INTO classe (id_classe, nom, niveau, capacite) VALUES
    (1, '1A', 'Première année', 30),
    (2, '1B', 'Première année', 30),
    (3, '2A', 'Deuxième année', 3);

INSERT INTO matiere (id_matiere, code, nom, coefficient) VALUES
    (1, 'MATH', 'Mathématiques', 4),
    (2, 'FR', 'Français', 3),
    (3, 'PHY', 'Physique', 3),
    (4, 'INFO', 'Informatique', 2);

INSERT INTO enseignant (id_enseignant, nom, prenom, date_naissance, telephone, email, specialite, date_embauche) VALUES
    (1, 'Alaoui', 'Karim', '1980-04-12', '0600000001', 'k.alaoui@example.com', 'Mathématiques', '2008-09-01'),
    (2, 'Bennani', 'Salma', '1985-11-03', '0600000002', 's.bennani@example.com', 'Français', '2012-09-01'),
    (3, 'Tazi', 'Omar', '1978-02-20', '0600000003', 'o.tazi@example.com', 'Physique', '2005-09-01');

INSERT INTO utilisateur (login, mot_de_passe_hash, role, actif, id_enseignant) VALUES
    ('admin', '210000.Pot0QN1UOb4irtKoEAcE9g==.p88doHS/DHrd3nNkwPVEXR46as0ewpTmLb98GdqjmWk=', 'Administrateur', 1, NULL),
    ('secretaire', '210000.kOlkwI12RRTucALF1sSPcg==.eypsye5wN8y4Z1uzXSTipUQpJafCNtEdnlmPDwLEdRc=', 'Secretaire', 1, NULL),
    ('prof', '210000.sFbC2d4aarwKPo3AzkeWMw==.M3amV8P5XvZ3J995YyuTS2VnUbAryMLZUNdaykEkPFw=', 'Enseignant', 1, 1);

INSERT INTO etudiant (id_etudiant, matricule, nom, prenom, date_naissance, telephone, email, adresse) VALUES
    (1, 'E001', 'Amrani', 'Yasmine', '2010-03-15', '0610000001', 'yasmine@example.com', '12 rue des Fleurs'),
    (2, 'E002', 'Berrada', 'Adam', '2010-07-22', '0610000002', 'adam@example.com', '5 avenue du Parc'),
    (3, 'E003', 'Chraibi', 'Lina', '2010-01-09', '0610000003', 'lina@example.com', '8 rue du Marché'),
    (4, 'E004', 'Daoudi', 'Ilyas', '2010-10-30', '0610000004', 'ilyas@example.com', '21 rue de la Gare'),
    (5, 'E005', 'El Fassi', 'Nour', '2009-05-18', '0610000005', 'nour@example.com', '3 place Centrale'),
    (6, 'E006', 'Filali', 'Rayan', '2009-12-02', '0610000006', 'rayan@example.com', '14 rue des Écoles');

-- E006 n'est pas inscrit : il sert à essayer l'inscription
INSERT INTO inscription (date_inscription, id_etudiant, id_classe, id_annee) VALUES
    ('2026-09-01', 1, 1, 2),
    ('2026-09-01', 2, 1, 2),
    ('2026-09-01', 3, 1, 2),
    ('2026-09-02', 4, 2, 2),
    ('2026-09-02', 5, 3, 2);

INSERT INTO enseignement (id_enseignement, volume_horaire, id_enseignant, id_matiere, id_classe, id_annee) VALUES
    (1, 120, 1, 1, 1, 2),
    (2, 90, 2, 2, 1, 2),
    (3, 90, 3, 3, 1, 2),
    (4, 120, 1, 1, 2, 2),
    (5, 90, 3, 3, 3, 2);

INSERT INTO evaluation (id_evaluation, titre, periode, date_evaluation, id_enseignement) VALUES
    (1, 'Contrôle 1', 1, '2026-10-05', 1),
    (2, 'Contrôle 2', 1, '2026-11-09', 1),
    (3, 'Dictée', 1, '2026-10-12', 2);

INSERT INTO note (valeur, id_evaluation, id_etudiant) VALUES
    (14, 1, 1), (16, 2, 1), (12, 3, 1),
    (9.5, 1, 2), (11, 2, 2),
    (17, 1, 3), (13.5, 3, 3);

INSERT INTO absence (date_absence, heure_debut, duree_minutes, justifiee, motif, id_etudiant, id_enseignement) VALUES
    ('2026-10-06', '08:00', 120, 1, 'Certificat médical', 1, 1),
    ('2026-11-10', '10:00', 60, 0, '', 2, 2),
    ('2026-11-17', '08:00', 120, 0, '', 2, 1);

INSERT INTO creneau (jour, heure_debut, heure_fin, salle, id_enseignement) VALUES
    (1, '08:00', '10:00', 'S1', 1),
    (1, '10:00', '12:00', 'S1', 2),
    (2, '08:00', '10:00', 'Labo', 3),
    (2, '10:00', '12:00', 'S2', 4),
    (3, '14:00', '16:00', 'Labo', 5);
