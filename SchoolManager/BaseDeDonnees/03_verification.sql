-- SchoolManager : vérification de la base (à importer en dernier, ne modifie rien)
USE schoolmanager;

-- 1. Nombre de tables : 13 attendues
SELECT COUNT(*) AS nombre_de_tables
FROM information_schema.tables
WHERE table_schema = 'schoolmanager';

-- 2. Il doit y avoir une seule année active
SELECT COUNT(*) AS annees_actives FROM schoolmanager.annee_scolaire WHERE est_active = 1;

-- 3. Effectif de chaque classe pour l'année active (à comparer à la capacité)
SELECT c.nom, c.capacite, COUNT(i.id_inscription) AS effectif
FROM schoolmanager.classe c
LEFT JOIN (schoolmanager.inscription i JOIN schoolmanager.annee_scolaire a ON a.id_annee = i.id_annee AND a.est_active = 1)
       ON i.id_classe = c.id_classe
GROUP BY c.id_classe, c.nom, c.capacite;

-- 4. Notes d'étudiants non inscrits dans la classe évaluée : aucune ligne attendue
SELECT n.id_note
FROM schoolmanager.note n
JOIN schoolmanager.evaluation ev ON ev.id_evaluation = n.id_evaluation
JOIN schoolmanager.enseignement en ON en.id_enseignement = ev.id_enseignement
LEFT JOIN schoolmanager.inscription i ON i.id_etudiant = n.id_etudiant
                       AND i.id_classe = en.id_classe AND i.id_annee = en.id_annee
WHERE i.id_inscription IS NULL;
