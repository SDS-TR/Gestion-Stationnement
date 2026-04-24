-- ============================================================
--  ParkManager — Script SQL de création de la base de données
--  Compatible : MySQL 8.0+
--  Généré depuis : EF Core 9 / Pomelo.EntityFrameworkCore.MySql 9.0.0
--  Date : 2024
-- ============================================================

-- ------------------------------------------------------------
-- 1. Créer et sélectionner la base de données
-- ------------------------------------------------------------
CREATE DATABASE IF NOT EXISTS gestion_stationnement
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE gestion_stationnement;

-- ------------------------------------------------------------
-- 2. Table : vehicules
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `vehicules` (
    `vehicule_id`  INT          NOT NULL AUTO_INCREMENT,
    `marque`       VARCHAR(50)  NOT NULL,
    `modele`       VARCHAR(50)  NOT NULL,
    `couleur`      VARCHAR(30)  NOT NULL,
    `description`  VARCHAR(200) NULL,
    CONSTRAINT `PK_vehicules` PRIMARY KEY (`vehicule_id`)
) CHARACTER SET utf8mb4;

-- ------------------------------------------------------------
-- 3. Table : session_stationnement
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `session_stationnement` (
    `session_id`       INT            NOT NULL AUTO_INCREMENT,
    `vehicule_id`      INT            NOT NULL,
    `heure_entree`     DATETIME(6)    NOT NULL,
    `heure_sortie`     DATETIME(6)    NULL,
    `montant_facture`  DECIMAL(10,2)  NULL,
    `est_terminee`     TINYINT(1)     NOT NULL DEFAULT 0,
    CONSTRAINT `PK_session_stationnement`
        PRIMARY KEY (`session_id`),
    CONSTRAINT `FK_session_stationnement_vehicules_vehicule_id`
        FOREIGN KEY (`vehicule_id`)
        REFERENCES `vehicules` (`vehicule_id`)
        ON DELETE RESTRICT
) CHARACTER SET utf8mb4;

CREATE INDEX `IX_session_stationnement_vehicule_id`
    ON `session_stationnement` (`vehicule_id`);

-- ------------------------------------------------------------
-- 4. Table : audit_modification
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `audit_modification` (
    `audit_id`          INT          NOT NULL AUTO_INCREMENT,
    `session_id`        INT          NOT NULL,
    `champ_modifie`     VARCHAR(100) NOT NULL,
    `ancienne_valeur`   VARCHAR(500) NULL,
    `nouvelle_valeur`   VARCHAR(500) NULL,
    `date_modification` DATETIME(6)  NOT NULL,
    `modifie_par`       VARCHAR(100) NOT NULL,
    CONSTRAINT `PK_audit_modification`
        PRIMARY KEY (`audit_id`),
    CONSTRAINT `FK_audit_modification_session_stationnement_session_id`
        FOREIGN KEY (`session_id`)
        REFERENCES `session_stationnement` (`session_id`)
        ON DELETE CASCADE
) CHARACTER SET utf8mb4;

CREATE INDEX `IX_audit_modification_session_id`
    ON `audit_modification` (`session_id`);

-- ------------------------------------------------------------
-- 5. Table de suivi des migrations EF Core (ne pas modifier)
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
    `MigrationId`    VARCHAR(150) NOT NULL,
    `ProductVersion` VARCHAR(32)  NOT NULL,
    CONSTRAINT `PK___EFMigrationsHistory` PRIMARY KEY (`MigrationId`)
) CHARACTER SET utf8mb4;

INSERT IGNORE INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20260424054220_InitialCreate', '9.0.0');

-- ------------------------------------------------------------
-- 6. Données de test (optionnel — décommentez pour utiliser)
-- ------------------------------------------------------------

/*
INSERT INTO `vehicules` (`marque`, `modele`, `couleur`, `description`) VALUES
    ('Toyota',    'Corolla',  'Blanc',  'Véhicule de service'),
    ('Honda',     'Civic',    'Bleu',   NULL),
    ('Ford',      'F-150',    'Noir',   'Camionnette'),
    ('Chevrolet', 'Malibu',   'Rouge',  NULL),
    ('Hyundai',   'Elantra',  'Gris',   'Voiture de location');

INSERT INTO `session_stationnement`
    (`vehicule_id`, `heure_entree`, `heure_sortie`, `montant_facture`, `est_terminee`)
VALUES
    (1, NOW() - INTERVAL 2 HOUR,  NOW() - INTERVAL 30 MINUTE, 13.00, 1),
    (2, NOW() - INTERVAL 5 HOUR,  NOW() - INTERVAL 1 HOUR,    32.00, 1),
    (3, NOW() - INTERVAL 15 MINUTE, NULL,                      NULL,  0),
    (4, NOW() - INTERVAL 1 HOUR,  NULL,                        NULL,  0);
*/

-- ------------------------------------------------------------
-- 7. Vérification — Afficher les tables créées
-- ------------------------------------------------------------
SHOW TABLES;
