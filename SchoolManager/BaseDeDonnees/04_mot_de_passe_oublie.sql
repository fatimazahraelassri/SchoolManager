-- SchoolManager : ajoute « Mot de passe oublié ? » à une base déjà créée.
-- À importer une fois. Ne supprime et ne modifie aucune donnée.
CREATE TABLE IF NOT EXISTS schoolmanager.demande_mot_de_passe (
    id_utilisateur INT PRIMARY KEY,
    date_demande   DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_demande_utilisateur FOREIGN KEY (id_utilisateur)
        REFERENCES schoolmanager.utilisateur (id_utilisateur) ON DELETE CASCADE
) ENGINE = InnoDB;
