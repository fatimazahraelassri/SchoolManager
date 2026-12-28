-- SchoolManager : création de la base et des tables (MySQL 8)
-- À importer en premier.

CREATE DATABASE IF NOT EXISTS schoolmanager
    CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE schoolmanager;

CREATE TABLE enseignant (
    id_enseignant  INT AUTO_INCREMENT PRIMARY KEY,
    nom            VARCHAR(80)  NOT NULL,
    prenom         VARCHAR(80)  NOT NULL,
    date_naissance DATE         NOT NULL,
    telephone      VARCHAR(20)  NOT NULL DEFAULT '',
    email          VARCHAR(120) NOT NULL DEFAULT '',
    specialite     VARCHAR(80)  NOT NULL DEFAULT '',
    date_embauche  DATE         NOT NULL
) ENGINE = InnoDB;

-- POSSEDER (0,1 - 0,1) : un compte peut être lié à un enseignant, et un seul
CREATE TABLE utilisateur (
    id_utilisateur    INT AUTO_INCREMENT PRIMARY KEY,
    login             VARCHAR(50)  NOT NULL UNIQUE,
    mot_de_passe_hash VARCHAR(255) NOT NULL,
    role              ENUM ('Administrateur', 'Secretaire', 'Enseignant') NOT NULL,
    actif             TINYINT(1)   NOT NULL DEFAULT 1,
    id_enseignant     INT NULL UNIQUE,
    CONSTRAINT fk_utilisateur_enseignant FOREIGN KEY (id_enseignant) REFERENCES enseignant (id_enseignant)
) ENGINE = InnoDB;

-- Demandes « Mot de passe oublié ? » en attente (une seule par compte)
CREATE TABLE demande_mot_de_passe (
    id_utilisateur INT PRIMARY KEY,
    date_demande   DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_demande_utilisateur FOREIGN KEY (id_utilisateur)
        REFERENCES utilisateur (id_utilisateur) ON DELETE CASCADE
) ENGINE = InnoDB;

CREATE TABLE etudiant (
    id_etudiant    INT AUTO_INCREMENT PRIMARY KEY,
    matricule      VARCHAR(20)  NOT NULL UNIQUE,
    nom            VARCHAR(80)  NOT NULL,
    prenom         VARCHAR(80)  NOT NULL,
    date_naissance DATE         NOT NULL,
    telephone      VARCHAR(20)  NOT NULL DEFAULT '',
    email          VARCHAR(120) NOT NULL DEFAULT '',
    adresse        VARCHAR(255) NOT NULL DEFAULT ''
) ENGINE = InnoDB;

CREATE TABLE matiere (
    id_matiere  INT AUTO_INCREMENT PRIMARY KEY,
    code        VARCHAR(20)   NOT NULL UNIQUE,
    nom         VARCHAR(80)   NOT NULL,
    coefficient DECIMAL(4, 2) NOT NULL,
    CONSTRAINT ck_matiere_coefficient CHECK (coefficient > 0)
) ENGINE = InnoDB;

CREATE TABLE annee_scolaire (
    id_annee   INT AUTO_INCREMENT PRIMARY KEY,
    libelle    VARCHAR(20) NOT NULL UNIQUE,
    est_active TINYINT(1)  NOT NULL DEFAULT 0
) ENGINE = InnoDB;

CREATE TABLE classe (
    id_classe INT AUTO_INCREMENT PRIMARY KEY,
    nom       VARCHAR(50) NOT NULL UNIQUE,
    niveau    VARCHAR(50) NOT NULL,
    capacite  INT         NOT NULL,
    CONSTRAINT ck_classe_capacite CHECK (capacite > 0)
) ENGINE = InnoDB;

-- Un étudiant ne s'inscrit qu'une fois par année
CREATE TABLE inscription (
    id_inscription   INT AUTO_INCREMENT PRIMARY KEY,
    date_inscription DATE NOT NULL,
    id_etudiant      INT  NOT NULL,
    id_classe        INT  NOT NULL,
    id_annee         INT  NOT NULL,
    CONSTRAINT uq_inscription UNIQUE (id_etudiant, id_annee),
    CONSTRAINT fk_inscription_etudiant FOREIGN KEY (id_etudiant) REFERENCES etudiant (id_etudiant) ON DELETE CASCADE,
    CONSTRAINT fk_inscription_classe FOREIGN KEY (id_classe) REFERENCES classe (id_classe),
    CONSTRAINT fk_inscription_annee FOREIGN KEY (id_annee) REFERENCES annee_scolaire (id_annee)
) ENGINE = InnoDB;

-- Une matière a un seul enseignant par classe et par année
CREATE TABLE enseignement (
    id_enseignement INT AUTO_INCREMENT PRIMARY KEY,
    volume_horaire  INT NOT NULL,
    id_enseignant   INT NOT NULL,
    id_matiere      INT NOT NULL,
    id_classe       INT NOT NULL,
    id_annee        INT NOT NULL,
    CONSTRAINT uq_enseignement UNIQUE (id_matiere, id_classe, id_annee),
    CONSTRAINT fk_enseignement_enseignant FOREIGN KEY (id_enseignant) REFERENCES enseignant (id_enseignant),
    CONSTRAINT fk_enseignement_matiere FOREIGN KEY (id_matiere) REFERENCES matiere (id_matiere),
    CONSTRAINT fk_enseignement_classe FOREIGN KEY (id_classe) REFERENCES classe (id_classe),
    CONSTRAINT fk_enseignement_annee FOREIGN KEY (id_annee) REFERENCES annee_scolaire (id_annee)
) ENGINE = InnoDB;

CREATE TABLE absence (
    id_absence      INT AUTO_INCREMENT PRIMARY KEY,
    date_absence    DATE         NOT NULL,
    heure_debut     TIME         NOT NULL,
    duree_minutes   INT          NOT NULL,
    justifiee       TINYINT(1)   NOT NULL DEFAULT 0,
    motif           VARCHAR(255) NOT NULL DEFAULT '',
    id_etudiant     INT          NOT NULL,
    id_enseignement INT          NOT NULL,
    CONSTRAINT uq_absence UNIQUE (id_etudiant, date_absence, heure_debut),
    CONSTRAINT ck_absence_duree CHECK (duree_minutes > 0),
    CONSTRAINT fk_absence_etudiant FOREIGN KEY (id_etudiant) REFERENCES etudiant (id_etudiant),
    CONSTRAINT fk_absence_enseignement FOREIGN KEY (id_enseignement) REFERENCES enseignement (id_enseignement)
) ENGINE = InnoDB;

CREATE TABLE evaluation (
    id_evaluation   INT AUTO_INCREMENT PRIMARY KEY,
    titre           VARCHAR(100) NOT NULL,
    periode         INT          NOT NULL,
    date_evaluation DATE         NOT NULL,
    id_enseignement INT          NOT NULL,
    CONSTRAINT ck_evaluation_periode CHECK (periode BETWEEN 1 AND 3),
    CONSTRAINT fk_evaluation_enseignement FOREIGN KEY (id_enseignement) REFERENCES enseignement (id_enseignement)
) ENGINE = InnoDB;

-- Une seule note par étudiant et par évaluation
CREATE TABLE note (
    id_note       INT AUTO_INCREMENT PRIMARY KEY,
    valeur        DECIMAL(4, 2) NOT NULL,
    id_evaluation INT           NOT NULL,
    id_etudiant   INT           NOT NULL,
    CONSTRAINT uq_note UNIQUE (id_evaluation, id_etudiant),
    CONSTRAINT ck_note_valeur CHECK (valeur BETWEEN 0 AND 20),
    CONSTRAINT fk_note_evaluation FOREIGN KEY (id_evaluation) REFERENCES evaluation (id_evaluation),
    CONSTRAINT fk_note_etudiant FOREIGN KEY (id_etudiant) REFERENCES etudiant (id_etudiant)
) ENGINE = InnoDB;

-- Table ajoutée au MCD pour l'emploi du temps (jour : 1 = lundi ... 6 = samedi)
CREATE TABLE creneau (
    id_creneau      INT AUTO_INCREMENT PRIMARY KEY,
    jour            INT         NOT NULL,
    heure_debut     TIME        NOT NULL,
    heure_fin       TIME        NOT NULL,
    salle           VARCHAR(30) NOT NULL DEFAULT '',
    id_enseignement INT         NOT NULL,
    CONSTRAINT ck_creneau_jour CHECK (jour BETWEEN 1 AND 6),
    CONSTRAINT ck_creneau_heures CHECK (heure_fin > heure_debut),
    CONSTRAINT fk_creneau_enseignement FOREIGN KEY (id_enseignement) REFERENCES enseignement (id_enseignement) ON DELETE CASCADE
) ENGINE = InnoDB;
