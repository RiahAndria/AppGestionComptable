-- -----------------------------------------------------------------------------
--             G�n�ration d'une base de donn�es pour
--                           PostgreSQL
--                        (6/12/2026 18:05:57)
-- -----------------------------------------------------------------------------
--      Nom de la base : MLD-Final
--      Projet : Accueil Win'Design version 7
--      Auteur : Rianala
--      Date de derni�re modification : 6/12/2026 18:05:36
-- -----------------------------------------------------------------------------

DROP INDEX I_PK_LIGNE_FACTURE;

DROP INDEX I_FK_LIGNE_FACTURE_LIGNE_FACTU;

DROP INDEX I_FK_LIGNE_FACTURE_FACTURE;

DROP INDEX I_PK_LETTRAGE;

DROP INDEX I_FK_LETTRAGE_COMPTE_COMPTABLE;

DROP INDEX I_FK_LETTRAGE_UTILISATEUR;

DROP INDEX I_PK_FACTURE;

DROP INDEX I_FK_FACTURE_UTILISATEUR;

DROP INDEX I_FK_FACTURE_CONTRAT_RECURRENT;

DROP INDEX I_FK_FACTURE_DEVIS;

DROP INDEX I_FK_FACTURE_UTILISATEUR1;

DROP INDEX I_FK_FACTURE_TIERS;

DROP INDEX I_FK_FACTURE_ADRESSE_TIERS;

DROP INDEX I_FK_FACTURE_EXERCICE_COMPTABL;

DROP INDEX I_FK_FACTURE_DEVISE;

DROP INDEX I_FK_FACTURE_CONDITION_PAIEMEN;

DROP INDEX I_PK_FOURNISSEUR;

DROP INDEX I_FK_FOURNISSEUR_CONDITION_PAI;

DROP INDEX I_FK_FOURNISSEUR_COMPTE_COMPTA;

DROP INDEX I_PK_UNITE_MESURE;

DROP INDEX I_PK_CONDITION_PAIEMENT;

DROP INDEX I_PK_UTILISATEUR;

DROP INDEX I_PK_DEVIS;

DROP INDEX I_FK_DEVIS_UTILISATEUR;

DROP INDEX I_FK_DEVIS_CONDITION_PAIEMENT;

DROP INDEX I_FK_DEVIS_CLIENT;

DROP INDEX I_FK_DEVIS_DEVISE;

DROP INDEX I_PK_COORDONNEES_BANCAIRE_TIER;

DROP INDEX I_FK_COORDONNEES_BANCAIRE_TIER;

DROP INDEX I_PK_TAXE;

DROP INDEX I_FK_TAXE_COMPTE_COMPTABLE;

DROP INDEX I_FK_TAXE_COMPTE_COMPTABLE1;

DROP INDEX I_PK_CONTRAT_RECURRENT;

DROP INDEX I_FK_CONTRAT_RECURRENT_DEVISE;

DROP INDEX I_FK_CONTRAT_RECURRENT_CONDITI;

DROP INDEX I_FK_CONTRAT_RECURRENT_TIERS;

DROP INDEX I_PK_LIGNE_DOCUMENT;

DROP INDEX I_FK_LIGNE_DOCUMENT_COMPTE_COM;

DROP INDEX I_FK_LIGNE_DOCUMENT_UNITE_MESU;

DROP INDEX I_FK_LIGNE_DOCUMENT_TAXE;

DROP INDEX I_FK_LIGNE_DOCUMENT_ARTICLE;

DROP INDEX I_PK_ADRESSE_TIERS;

DROP INDEX I_FK_ADRESSE_TIERS_TIERS;

DROP INDEX I_PK_ECRITURE;

DROP INDEX I_FK_ECRITURE_EXERCICE_COMPTAB;

DROP INDEX I_FK_ECRITURE_ECRITURE;

DROP INDEX I_FK_ECRITURE_ECRITURE1;

DROP INDEX I_FK_ECRITURE_FACTURE;

DROP INDEX I_FK_ECRITURE_UTILISATEUR;

DROP INDEX I_FK_ECRITURE_UTILISATEUR1;

DROP INDEX I_FK_ECRITURE_REGLEMENT;

DROP INDEX I_FK_ECRITURE_JOURNAL;

DROP INDEX I_FK_ECRITURE_INCIDENT_PAIEMEN;

DROP INDEX I_PK_CONTACT_TIERS;

DROP INDEX I_FK_CONTACT_TIERS_TIERS;

DROP INDEX I_PK_TIERS;

DROP INDEX I_FK_TIERS_DEVISE;

DROP INDEX I_PK_CLASSE_COMPTABLE;

DROP INDEX I_PK_SEQUENCE_NUMEROTATION;

DROP INDEX I_FK_SEQUENCE_NUMEROTATION_EXE;

DROP INDEX I_PK_DEVISE;

DROP INDEX I_PK_PERIODE_COMPTABLE;

DROP INDEX I_FK_PERIODE_COMPTABLE_EXERCIC;

DROP INDEX I_PK_PERMISSION;

DROP INDEX I_PK_STRUCTURE;

DROP INDEX I_FK_STRUCTURE_DEVISE;

DROP INDEX I_PK_LIGNE_CONTRAT;

DROP INDEX I_FK_LIGNE_CONTRAT_CONTRAT_REC;

DROP INDEX I_PK_EDITION_LEGALE;

DROP INDEX I_FK_EDITION_LEGALE_UTILISATEU;

DROP INDEX I_FK_EDITION_LEGALE_EXERCICE_C;

DROP INDEX I_FK_EDITION_LEGALE_JOURNAL;

DROP INDEX I_PK_COMPTE_TRESORERIE;

DROP INDEX I_FK_COMPTE_TRESORERIE_COMPTE_;

DROP INDEX I_FK_COMPTE_TRESORERIE_JOURNAL;

DROP INDEX I_FK_COMPTE_TRESORERIE_DEVISE;

DROP INDEX I_PK_AVOIR;

DROP INDEX I_FK_AVOIR_FACTURE;

DROP INDEX I_PK_CATEGORIE_ARTICLE;

DROP INDEX I_FK_CATEGORIE_ARTICLE_CATEGOR;

DROP INDEX I_PK_CLIENT;

DROP INDEX I_FK_CLIENT_CONDITION_PAIEMENT;

DROP INDEX I_FK_CLIENT_COMPTE_COMPTABLE;

DROP INDEX I_PK_FACTURE_ACOMPTE;

DROP INDEX I_PK_JOURNAL;

DROP INDEX I_PK_COMPTE_COMPTABLE;

DROP INDEX I_FK_COMPTE_COMPTABLE_COMPTE_C;

DROP INDEX I_FK_COMPTE_COMPTABLE_CLASSE_C;

DROP INDEX I_PK_TAUX_CHANGE;

DROP INDEX I_FK_TAUX_CHANGE_DEVISE;

DROP INDEX I_FK_TAUX_CHANGE_DEVISE1;

DROP INDEX I_PK_INCIDENT_PAIEMENT;

DROP INDEX I_FK_INCIDENT_PAIEMENT_UTILISA;

DROP INDEX I_FK_INCIDENT_PAIEMENT_REGLEME;

DROP INDEX I_PK_MODE_PAIEMENT;

DROP INDEX I_PK_ARTICLE;

DROP INDEX I_FK_ARTICLE_CATEGORIE_ARTICLE;

DROP INDEX I_FK_ARTICLE_COMPTE_COMPTABLE;

DROP INDEX I_FK_ARTICLE_COMPTE_COMPTABLE1;

DROP INDEX I_FK_ARTICLE_UNITE_MESURE;

DROP INDEX I_FK_ARTICLE_TAXE;

DROP INDEX I_PK_JOURNAL_AUDIT;

DROP INDEX I_FK_JOURNAL_AUDIT_UTILISATEUR;

DROP INDEX I_PK_ROLE;

DROP INDEX I_PK_LIGNE_DEVIS;

DROP INDEX I_FK_LIGNE_DEVIS_DEVIS;

DROP INDEX I_PK_LIGNE_ECRITURE;

DROP INDEX I_FK_LIGNE_ECRITURE_TAXE;

DROP INDEX I_FK_LIGNE_ECRITURE_COMPTE_COM;

DROP INDEX I_FK_LIGNE_ECRITURE_ECRITURE;

DROP INDEX I_FK_LIGNE_ECRITURE_DEVISE;

DROP INDEX I_FK_LIGNE_ECRITURE_LETTRAGE;

DROP INDEX I_FK_LIGNE_ECRITURE_TIERS;

DROP INDEX I_PK_REGLEMENT;

DROP INDEX I_FK_REGLEMENT_EXERCICE_COMPTA;

DROP INDEX I_FK_REGLEMENT_UTILISATEUR;

DROP INDEX I_FK_REGLEMENT_TIERS;

DROP INDEX I_FK_REGLEMENT_MODE_PAIEMENT;

DROP INDEX I_FK_REGLEMENT_COMPTE_TRESORER;

DROP INDEX I_FK_REGLEMENT_UTILISATEUR1;

DROP INDEX I_FK_REGLEMENT_DEVISE;

DROP INDEX I_PK_EXERCICE_COMPTABLE;

DROP INDEX I_PK_IMPUTER;

DROP INDEX I_FK_IMPUTER_REGLEMENT;

DROP INDEX I_FK_IMPUTER_FACTURE;

DROP INDEX I_PK_COMPENSER;

DROP INDEX I_FK_COMPENSER_AVOIR;

DROP INDEX I_FK_COMPENSER_FACTURE;

DROP INDEX I_PK_VERROUILLER;

DROP INDEX I_FK_VERROUILLER_UTILISATEUR;

DROP INDEX I_FK_VERROUILLER_EXERCICE_COMP;

DROP INDEX I_PK_DEDUIRE_ACOMPTE;

DROP INDEX I_FK_DEDUIRE_ACOMPTE_FACTURE;

DROP INDEX I_FK_DEDUIRE_ACOMPTE_FACTURE_A;

DROP INDEX I_PK_ACCORDER;

DROP INDEX I_FK_ACCORDER_PERMISSION;

DROP INDEX I_FK_ACCORDER_ROLE;

DROP INDEX I_PK_POSSEDER_ROLE;

DROP INDEX I_FK_POSSEDER_ROLE_UTILISATEUR;

DROP INDEX I_FK_POSSEDER_ROLE_ROLE;

-- -----------------------------------------------------------------------------
--       TABLE : LIGNE_FACTURE
-- -----------------------------------------------------------------------------

CREATE TABLE LIGNE_FACTURE
   (
    CODE_LIGNE int8 NOT NULL  ,
    CODE_FACTURE int8 NOT NULL  ,
    CODE_LIGNE_1 int8 NULL  ,
    ORDRE_LIGNE int2 NULL  ,
    DESIGNATION text NULL  ,
    QUANTITE int4 NOT NULL  ,
    PRIX_UNITAIRE_HT money NOT NULL  ,
    REMISE_TAUX int4 NULL  ,
    REMISE_MONTANT money NULL  ,
    TAUX_TVA_APPLIQUE int4 NULL  
   );

-- -----------------------------------------------------------------------------
--       INDEX DE LA TABLE LIGNE_FACTURE
-- -----------------------------------------------------------------------------

CREATE  INDEX I_FK_LIGNE_FACTURE_LIGNE_FACTU
     ON LIGNE_FACTURE (CODE_LIGNE_1)
    ;

CREATE  INDEX I_FK_LIGNE_FACTURE_FACTURE
     ON LIGNE_FACTURE (CODE_FACTURE)
    ;

-- -----------------------------------------------------------------------------
--       TABLE : LETTRAGE
-- -----------------------------------------------------------------------------

CREATE TABLE LETTRAGE
   (
    NUMERO_LETTRAGE int8 NOT NULL  ,
    CODE_COMPTE int4 NOT NULL  ,
    MATRICULE_UTILISATEUR char(32) NOT NULL  ,
    CODE_LETTRAGE varchar(10) NOT NULL  ,
    DATE_LETTRAGE timestamp NULL  ,
    TYPE_LETTRAGE varchar(10) NULL  ,
    EST_ANNULE bool NULL  ,
    DATE_ANNULATION timestamp NULL  
   );

-- -----------------------------------------------------------------------------
--       INDEX DE LA TABLE LETTRAGE
-- -----------------------------------------------------------------------------

CREATE  INDEX I_FK_LETTRAGE_COMPTE_COMPTABLE
     ON LETTRAGE (CODE_COMPTE)
    ;

CREATE  INDEX I_FK_LETTRAGE_UTILISATEUR
     ON LETTRAGE (MATRICULE_UTILISATEUR)
    ;

-- -----------------------------------------------------------------------------
--       TABLE : FACTURE
-- -----------------------------------------------------------------------------

CREATE TABLE FACTURE
   (
    CODE_FACTURE int8 NOT NULL  ,
    MATRICULE_UTILISATEUR char(32) NOT NULL  ,
    NUMERO_CONTRAT int8 NULL  ,
    CODE_DEVIS int8 NULL  ,
    MATRICULE_UTILISATEUR_VALIDER_FA char(32) NULL  ,
    MATRICULE_TIERS int8 NOT NULL  ,
    CODE_ADRESSE int8 NULL  ,
    NUMERO_EXERCICE int4 NOT NULL  ,
    NUMERO_DEVISE int4 NOT NULL  ,
    NUMERO_CONDITION int4 NULL  ,
    NUMERO_FACTURE varchar(30) NOT NULL  ,
    TYPE_FACTURE varchar(10) NOT NULL  ,
    DATE_EMISSION date NOT NULL  ,
    DATE_ECHEANCE date NOT NULL  ,
    DATE_VALIDATION timestamp NOT NULL  ,
    STATUT_FACTURE varchar(20) NOT NULL  ,
    OBJET_FACTURE text NOT NULL  ,
    REFERENCE_TIERS varchar(50) NULL  ,
    DATE_RECEPTION date NULL  ,
    TAUX_CHANGE int4 NULL  ,
    REMISE_GLOBAL_TAUX int4 NULL  ,
    REMISE_GLOBAL_MONTANT money NULL  ,
    MENTIONS_LEGALES text NULL  ,
    MOTIF_ANNULATION text NULL  ,
    DATE_ANNULATION timestamp NULL  ,
    DATE_CREATION timestamp NULL  
   );

-- -----------------------------------------------------------------------------
--       INDEX DE LA TABLE FACTURE
-- -----------------------------------------------------------------------------

CREATE  INDEX I_FK_FACTURE_UTILISATEUR
     ON FACTURE (MATRICULE_UTILISATEUR)
    ;

CREATE  INDEX I_FK_FACTURE_CONTRAT_RECURRENT
     ON FACTURE (NUMERO_CONTRAT)
    ;

CREATE  INDEX I_FK_FACTURE_DEVIS
     ON FACTURE (CODE_DEVIS)
    ;

CREATE  INDEX I_FK_FACTURE_UTILISATEUR1
     ON FACTURE (MATRICULE_UTILISATEUR_VALIDER_FA)
    ;

CREATE  INDEX I_FK_FACTURE_TIERS
     ON FACTURE (MATRICULE_TIERS)
    ;

CREATE  INDEX I_FK_FACTURE_ADRESSE_TIERS
     ON FACTURE (CODE_ADRESSE)
    ;

CREATE  INDEX I_FK_FACTURE_EXERCICE_COMPTABL
     ON FACTURE (NUMERO_EXERCICE)
    ;

CREATE  INDEX I_FK_FACTURE_DEVISE
     ON FACTURE (NUMERO_DEVISE)
    ;

CREATE  INDEX I_FK_FACTURE_CONDITION_PAIEMEN
     ON FACTURE (NUMERO_CONDITION)
    ;

-- -----------------------------------------------------------------------------
--       TABLE : FOURNISSEUR
-- -----------------------------------------------------------------------------

CREATE TABLE FOURNISSEUR
   (
    MATRICULE_TIERS int8 NOT NULL  ,
    NUMERO_CONDITION int4 NULL  ,
    CODE_COMPTE int4 NOT NULL  ,
    DELAIS_LIVRAISON_JOURS int2 NULL  ,
    EST_BLOQUE bool NULL  ,
    MOTIF_BLOCAGE varchar(128) NULL  ,
    CODE_TIERS varchar(20) NOT NULL  ,
    TYPE_PERSONNE char(1) NULL  ,
    NOM_TIERS varchar(128) NOT NULL  ,
    PRENOM_TIERS varchar(128) NULL  ,
    NOM_COMMERCIAL varchar(128) NOT NULL  ,
    FORME_JURIDIQUE varchar(50) NOT NULL  ,
    IDENTIFIANT_FISCAL varchar(50) NOT NULL  ,
    NUMERO_REGISTRE_COMMERCIAL varchar(30) NOT NULL  ,
    REGIME_TVA varchar(12) NOT NULL  ,
    EMAIL_PRINCIPAL varchar(128) NOT NULL  ,
    TELEPHONE_PRINCIPAL varchar(20) NULL  ,
    SITE_WEB varchar(128) NULL  ,
    OBSERVATIONS text NULL  ,
    EST_ACTIF bool NOT NULL  ,
    DATE_CREATION timestamp NOT NULL  ,
    DATE_DESACTIVATION date NULL  
   );

-- -----------------------------------------------------------------------------
--       INDEX DE LA TABLE FOURNISSEUR
-- -----------------------------------------------------------------------------

CREATE  INDEX I_FK_FOURNISSEUR_CONDITION_PAI
     ON FOURNISSEUR (NUMERO_CONDITION)
    ;

CREATE UNIQUE INDEX I_FK_FOURNISSEUR_COMPTE_COMPTA
     ON FOURNISSEUR (CODE_COMPTE)
    ;

-- -----------------------------------------------------------------------------
--       TABLE : UNITE_MESURE
-- -----------------------------------------------------------------------------

CREATE TABLE UNITE_MESURE
   (
    NUMERO_UNITE int4 NOT NULL  ,
    CODE_UNITE varchar(10) NOT NULL  ,
    LIBELLE_UNITE varchar(50) NULL  
   );

-- -----------------------------------------------------------------------------
--       TABLE : CONDITION_PAIEMENT
-- -----------------------------------------------------------------------------

CREATE TABLE CONDITION_PAIEMENT
   (
    NUMERO_CONDITION int4 NOT NULL  ,
    CODE_CONDITION varchar(10) NOT NULL  ,
    LIBELLE_CONDITION varchar(128) NULL  ,
    NOMBRE_JOURS int4 NULL  ,
    EST_FIN_DE_MOIS bool NULL  ,
    JOUR_FIXE int2 NULL  ,
    TAUX_ESCOMPTE int4 NULL  
   );

-- -----------------------------------------------------------------------------
--       TABLE : UTILISATEUR
-- -----------------------------------------------------------------------------

CREATE TABLE UTILISATEUR
   (
    MATRICULE_UTILISATEUR char(32) NOT NULL  ,
    LOGIN char(5) NOT NULL  ,
    MOT_DE_PASSE char(32) NOT NULL  ,
    PRENOM char(32) NULL  ,
    EMAIL varchar(80) NULL  ,
    TELEPHONE varchar(50) NULL  ,
    EST_ACTIF bool NULL  ,
    ND_ECHEC_CONNEXION int2 NULL  ,
    DATE_CREATION timestamp NULL  ,
    DATE_DERNIERE_CONNEXION timestamp NULL  
   );

-- -----------------------------------------------------------------------------
--       TABLE : DEVIS
-- -----------------------------------------------------------------------------

CREATE TABLE DEVIS
   (
    CODE_DEVIS int8 NOT NULL  ,
    MATRICULE_UTILISATEUR char(32) NOT NULL  ,
    NUMERO_CONDITION int4 NULL  ,
    NUMERO_DEVISE int4 NOT NULL  ,
    MATRICULE_TIERS int8 NOT NULL  ,
    NUMERO_DEVIS varchar(30) NOT NULL  ,
    DATE_DEVIS date NULL  ,
    DATE_VALIDITE date NULL  ,
    STATUS_DEVIS varchar(15) NULL  ,
    OBJET_DEVIS text NULL  ,
    RELISE_GLOBAL_TAUX int4 NULL  ,
    REMISE_GLOBAL_MONTANT money NULL  ,
    TAUX_CHANGE int4 NULL  ,
    CONDITIONS_PARTICULIERES text NULL  ,
    DATE_CREATION timestamp NULL  
   );

-- -----------------------------------------------------------------------------
--       INDEX DE LA TABLE DEVIS
-- -----------------------------------------------------------------------------

CREATE  INDEX I_FK_DEVIS_UTILISATEUR
     ON DEVIS (MATRICULE_UTILISATEUR)
    ;

CREATE  INDEX I_FK_DEVIS_CONDITION_PAIEMENT
     ON DEVIS (NUMERO_CONDITION)
    ;

CREATE  INDEX I_FK_DEVIS_CLIENT
     ON DEVIS (MATRICULE_TIERS)
    ;

CREATE  INDEX I_FK_DEVIS_DEVISE
     ON DEVIS (NUMERO_DEVISE)
    ;

-- -----------------------------------------------------------------------------
--       TABLE : COORDONNEES_BANCAIRE_TIERS
-- -----------------------------------------------------------------------------

CREATE TABLE COORDONNEES_BANCAIRE_TIERS
   (
    CODE_COORDONNEE int8 NOT NULL  ,
    MATRICULE_TIERS int8 NOT NULL  ,
    NOM_BANQUE varchar(100) NOT NULL  ,
    TITULAIRE_COMPTE varchar(100) NULL  ,
    NUMERO_COMPTE varchar(34) NULL  ,
    CODE_BIC varchar(11) NULL  ,
    EST_PRINCIPALE bool NULL  
   );

-- -----------------------------------------------------------------------------
--       INDEX DE LA TABLE COORDONNEES_BANCAIRE_TIERS
-- -----------------------------------------------------------------------------

CREATE  INDEX I_FK_COORDONNEES_BANCAIRE_TIER
     ON COORDONNEES_BANCAIRE_TIERS (MATRICULE_TIERS)
    ;

-- -----------------------------------------------------------------------------
--       TABLE : TAXE
-- -----------------------------------------------------------------------------

CREATE TABLE TAXE
   (
    NUMERO_TAXE int4 NOT NULL  ,
    CODE_COMPTE int4 NULL  ,
    CODE_COMPTE_COLLECTER_TVA int4 NULL  ,
    CODE_TAXE varchar(10) NOT NULL  ,
    LIBELLE_TAXE varchar(80) NULL  ,
    TAUX_TAXE int4 NULL  ,
    EST_EXONERATIONN bool NULL  ,
    MOTIF_EXONERATION text NULL  ,
    DATE_DEBUT_VALIDITE date NULL  ,
    DATE_FIN_VALIDITE date NULL  ,
    EST_ACTIVE bool NULL  
   );

-- -----------------------------------------------------------------------------
--       INDEX DE LA TABLE TAXE
-- -----------------------------------------------------------------------------

CREATE  INDEX I_FK_TAXE_COMPTE_COMPTABLE
     ON TAXE (CODE_COMPTE)
    ;

CREATE  INDEX I_FK_TAXE_COMPTE_COMPTABLE1
     ON TAXE (CODE_COMPTE_COLLECTER_TVA)
    ;

-- -----------------------------------------------------------------------------
--       TABLE : CONTRAT_RECURRENT
-- -----------------------------------------------------------------------------

CREATE TABLE CONTRAT_RECURRENT
   (
    NUMERO_CONTRAT int8 NOT NULL  ,
    NUMERO_DEVISE int4 NULL  ,
    NUMERO_CONDITION int4 NULL  ,
    MATRICULE_TIERS int8 NOT NULL  ,
    CODE_CONTRAT varchar(30) NULL  ,
    LIBELLE_CONTRAT varchar(128) NULL  ,
    TYPE_FACTURE varchar(10) NULL  ,
    DATE_DEBUT date NULL  ,
    DATE_FIN date NULL  ,
    PERIODICITE varchar(10) NULL  ,
    JOUR_EMISSION int4 NULL  ,
    PROCHAINE_DATE_EMISSION date NULL  ,
    NOMBRE_OCCURENCES_MAX int2 NULL  ,
    VALIDATION_AUTOMATIQUE bool NULL  ,
    STATUT_CONTRAT varchar(10) NULL  
   );

-- -----------------------------------------------------------------------------
--       INDEX DE LA TABLE CONTRAT_RECURRENT
-- -----------------------------------------------------------------------------

CREATE  INDEX I_FK_CONTRAT_RECURRENT_DEVISE
     ON CONTRAT_RECURRENT (NUMERO_DEVISE)
    ;

CREATE  INDEX I_FK_CONTRAT_RECURRENT_CONDITI
     ON CONTRAT_RECURRENT (NUMERO_CONDITION)
    ;

CREATE  INDEX I_FK_CONTRAT_RECURRENT_TIERS
     ON CONTRAT_RECURRENT (MATRICULE_TIERS)
    ;

-- -----------------------------------------------------------------------------
--       TABLE : LIGNE_DOCUMENT
-- -----------------------------------------------------------------------------

CREATE TABLE LIGNE_DOCUMENT
   (
    CODE_LIGNE int8 NOT NULL  ,
    CODE_COMPTE int4 NOT NULL  ,
    NUMERO_UNITE int4 NULL  ,
    NUMERO_TAXE int4 NOT NULL  ,
    CODE_ARTICLE int8 NULL  ,
    ORDRE_LIGNE int2 NULL  ,
    DESIGNATION text NULL  ,
    QUANTITE int4 NOT NULL  ,
    PRIX_UNITAIRE_HT money NOT NULL  ,
    REMISE_TAUX int4 NULL  ,
    REMISE_MONTANT money NULL  ,
    TAUX_TVA_APPLIQUE int4 NULL  
   );

-- -----------------------------------------------------------------------------
--       INDEX DE LA TABLE LIGNE_DOCUMENT
-- -----------------------------------------------------------------------------

CREATE  INDEX I_FK_LIGNE_DOCUMENT_COMPTE_COM
     ON LIGNE_DOCUMENT (CODE_COMPTE)
    ;

CREATE  INDEX I_FK_LIGNE_DOCUMENT_UNITE_MESU
     ON LIGNE_DOCUMENT (NUMERO_UNITE)
    ;

CREATE  INDEX I_FK_LIGNE_DOCUMENT_TAXE
     ON LIGNE_DOCUMENT (NUMERO_TAXE)
    ;

CREATE  INDEX I_FK_LIGNE_DOCUMENT_ARTICLE
     ON LIGNE_DOCUMENT (CODE_ARTICLE)
    ;

-- -----------------------------------------------------------------------------
--       TABLE : ADRESSE_TIERS
-- -----------------------------------------------------------------------------

CREATE TABLE ADRESSE_TIERS
   (
    CODE_ADRESSE int8 NOT NULL  ,
    MATRICULE_TIERS int8 NOT NULL  ,
    TYPE_ADRESSE varchar(15) NULL  ,
    LIGNE_1 varchar(128) NULL  ,
    LIGNE_2 varchar(128) NULL  ,
    CODE_POSTAL varchar(10) NULL  ,
    VILLE varchar(80) NULL  ,
    REGION varchar(80) NULL  ,
    CODE_PAYS char(2) NULL  ,
    EST_PRINCIPALE bool NULL  ,
    EST_ACTIVE bool NULL  
   );

-- -----------------------------------------------------------------------------
--       INDEX DE LA TABLE ADRESSE_TIERS
-- -----------------------------------------------------------------------------

CREATE  INDEX I_FK_ADRESSE_TIERS_TIERS
     ON ADRESSE_TIERS (MATRICULE_TIERS)
    ;

-- -----------------------------------------------------------------------------
--       TABLE : ECRITURE
-- -----------------------------------------------------------------------------

CREATE TABLE ECRITURE
   (
    CODE_ECRITURE int8 NOT NULL  ,
    NUMERO_EXERCICE int4 NOT NULL  ,
    CODE_ECRITURE_CONTREPASSER int8 NULL  ,
    CODE_ECRITURE_1 int8 NULL  ,
    CODE_FACTURE int8 NULL  ,
    MATRICULE_UTILISATEUR char(32) NOT NULL  ,
    MATRICULE_UTILISATEUR_VALIDER_EC char(32) NULL  ,
    CODE_REGLEMENT int8 NULL  ,
    NUMERO_JOURNAL int4 NOT NULL  ,
    NUMERO_INCIDENT int8 NULL  ,
    NUMERO_ECRITURE varchar(30) NOT NULL  ,
    DATE_ECRITURE date NOT NULL  ,
    REFERENCE_PIECE varchar(50) NOT NULL  ,
    LIBELLE_ECRITURE varchar(128) NULL  ,
    STATUT_ECRITURE varchar(10) NOT NULL  ,
    ORIGINE_ECRITURE varchar(20) NOT NULL  ,
    DATE_SAISIE timestamp NOT NULL  ,
    DATE_VALIDATION timestamp NULL  
   );

-- -----------------------------------------------------------------------------
--       INDEX DE LA TABLE ECRITURE
-- -----------------------------------------------------------------------------

CREATE  INDEX I_FK_ECRITURE_EXERCICE_COMPTAB
     ON ECRITURE (NUMERO_EXERCICE)
    ;

CREATE UNIQUE INDEX I_FK_ECRITURE_ECRITURE
     ON ECRITURE (CODE_ECRITURE_CONTREPASSER)
    ;

CREATE UNIQUE INDEX I_FK_ECRITURE_ECRITURE1
     ON ECRITURE (CODE_ECRITURE_1)
    ;

CREATE  INDEX I_FK_ECRITURE_FACTURE
     ON ECRITURE (CODE_FACTURE)
    ;

CREATE  INDEX I_FK_ECRITURE_UTILISATEUR
     ON ECRITURE (MATRICULE_UTILISATEUR)
    ;

CREATE  INDEX I_FK_ECRITURE_UTILISATEUR1
     ON ECRITURE (MATRICULE_UTILISATEUR_VALIDER_EC)
    ;

CREATE  INDEX I_FK_ECRITURE_REGLEMENT
     ON ECRITURE (CODE_REGLEMENT)
    ;

CREATE  INDEX I_FK_ECRITURE_JOURNAL
     ON ECRITURE (NUMERO_JOURNAL)
    ;

CREATE  INDEX I_FK_ECRITURE_INCIDENT_PAIEMEN
     ON ECRITURE (NUMERO_INCIDENT)
    ;

-- -----------------------------------------------------------------------------
--       TABLE : CONTACT_TIERS
-- -----------------------------------------------------------------------------

CREATE TABLE CONTACT_TIERS
   (
    CODE_CONTACT int8 NOT NULL  ,
    MATRICULE_TIERS int8 NOT NULL  ,
    NOM_CONTACT varchar(80) NOT NULL  ,
    PRENOM_CONTACT varchar(80) NULL  ,
    FONCTION varchar(80) NULL  ,
    EMAIL_CONTACT varchar(128) NULL  ,
    TELEPHONE_CONTACT varchar(20) NULL  ,
    EST_PRINCIPAL bool NULL  
   );

-- -----------------------------------------------------------------------------
--       INDEX DE LA TABLE CONTACT_TIERS
-- -----------------------------------------------------------------------------

CREATE  INDEX I_FK_CONTACT_TIERS_TIERS
     ON CONTACT_TIERS (MATRICULE_TIERS)
    ;

-- -----------------------------------------------------------------------------
--       TABLE : TIERS
-- -----------------------------------------------------------------------------

CREATE TABLE TIERS
   (
    MATRICULE_TIERS int8 NOT NULL  ,
    NUMERO_DEVISE int4 NULL  ,
    CODE_TIERS varchar(20) NOT NULL  ,
    TYPE_PERSONNE char(1) NULL  ,
    NOM_TIERS varchar(128) NOT NULL  ,
    PRENOM_TIERS varchar(128) NULL  ,
    NOM_COMMERCIAL varchar(128) NOT NULL  ,
    FORME_JURIDIQUE varchar(50) NOT NULL  ,
    IDENTIFIANT_FISCAL varchar(50) NOT NULL  ,
    NUMERO_REGISTRE_COMMERCIAL varchar(30) NOT NULL  ,
    REGIME_TVA varchar(12) NOT NULL  ,
    EMAIL_PRINCIPAL varchar(128) NOT NULL  ,
    TELEPHONE_PRINCIPAL varchar(20) NULL  ,
    SITE_WEB varchar(128) NULL  ,
    OBSERVATIONS text NULL  ,
    EST_ACTIF bool NOT NULL  ,
    DATE_CREATION timestamp NOT NULL  ,
    DATE_DESACTIVATION date NULL  
   );

-- -----------------------------------------------------------------------------
--       INDEX DE LA TABLE TIERS
-- -----------------------------------------------------------------------------

CREATE  INDEX I_FK_TIERS_DEVISE
     ON TIERS (NUMERO_DEVISE)
    ;

-- -----------------------------------------------------------------------------
--       TABLE : CLASSE_COMPTABLE
-- -----------------------------------------------------------------------------

CREATE TABLE CLASSE_COMPTABLE
   (
    NUMERO_CLASSE int4 NOT NULL  ,
    LIBELLE_CLASSE varchar(80) NULL  ,
    TYPE_CLASSE varchar(10) NULL  
   );

-- -----------------------------------------------------------------------------
--       TABLE : SEQUENCE_NUMEROTATION
-- -----------------------------------------------------------------------------

CREATE TABLE SEQUENCE_NUMEROTATION
   (
    CODE_SEQUENCE int4 NOT NULL  ,
    NUMERO_EXERCICE int4 NOT NULL  ,
    TYPE_DOCUMENT varchar(25) NOT NULL  ,
    PREFIXE varchar(10) NOT NULL  ,
    NOMBRE_CHIFFRES int2 NULL  ,
    DERNIER_NUMERO int8 NULL  
   );

-- -----------------------------------------------------------------------------
--       INDEX DE LA TABLE SEQUENCE_NUMEROTATION
-- -----------------------------------------------------------------------------

CREATE  INDEX I_FK_SEQUENCE_NUMEROTATION_EXE
     ON SEQUENCE_NUMEROTATION (NUMERO_EXERCICE)
    ;

-- -----------------------------------------------------------------------------
--       TABLE : DEVISE
-- -----------------------------------------------------------------------------

CREATE TABLE DEVISE
   (
    NUMERO_DEVISE int4 NOT NULL  ,
    CODE_ISO_DEVISE char(3) NULL  ,
    LIBELLE_DEVISE varchar(60) NULL  ,
    SYMBOLE varchar(5) NULL  ,
    NOMBRE_DECIMALES int2 NULL  ,
    EST_DEVISE_BASE bool NULL  ,
    EST_ACTIVE bool NULL  
   );

-- -----------------------------------------------------------------------------
--       TABLE : PERIODE_COMPTABLE
-- -----------------------------------------------------------------------------

CREATE TABLE PERIODE_COMPTABLE
   (
    CODE_PERIODE int4 NOT NULL  ,
    NUMERO_EXERCICE int4 NOT NULL  ,
    NUMERO_PERIODE int2 NOT NULL  ,
    DATE_DEBUT date NULL  ,
    DATE_FIN date NULL  ,
    STATUT_PERIODE varchar(10) NULL  
   );

-- -----------------------------------------------------------------------------
--       INDEX DE LA TABLE PERIODE_COMPTABLE
-- -----------------------------------------------------------------------------

CREATE  INDEX I_FK_PERIODE_COMPTABLE_EXERCIC
     ON PERIODE_COMPTABLE (NUMERO_EXERCICE)
    ;

-- -----------------------------------------------------------------------------
--       TABLE : PERMISSION
-- -----------------------------------------------------------------------------

CREATE TABLE PERMISSION
   (
    NUMERO_PERMISSION int4 NOT NULL  ,
    CODE_PERMISSION varchar(50) NOT NULL  ,
    MODULE varchar(50) NOT NULL  ,
    ACTION varchar(20) NOT NULL  ,
    LIBELLE_PERMISSION varchar(100) NOT NULL  
   );

-- -----------------------------------------------------------------------------
--       TABLE : STRUCTURE
-- -----------------------------------------------------------------------------

CREATE TABLE STRUCTURE
   (
    CODE_STRUCTURE int4 NOT NULL  ,
    NUMERO_DEVISE int4 NOT NULL  ,
    RAISON_SOCIALE varchar(128) NOT NULL  ,
    SIGLE varchar(20) NOT NULL  ,
    FORMULE_JURIDIQUE varchar(50) NOT NULL  ,
    IDENTIFIANT_FISCAL varchar(60) NOT NULL  ,
    NUMERO_REGISTRE_COMMERCE varchar(30) NOT NULL  ,
    ADRESSE varchar(128) NOT NULL  ,
    VILLE varchar(80) NOT NULL  ,
    CODE_PAYS char(32) NOT NULL  ,
    TELEPHONE varchar(20) NOT NULL  ,
    EMAIL varchar(128) NULL  ,
    MENTIONS_LEGALES_FACTURE text NULL  
   );

-- -----------------------------------------------------------------------------
--       INDEX DE LA TABLE STRUCTURE
-- -----------------------------------------------------------------------------

CREATE  INDEX I_FK_STRUCTURE_DEVISE
     ON STRUCTURE (NUMERO_DEVISE)
    ;

-- -----------------------------------------------------------------------------
--       TABLE : LIGNE_CONTRAT
-- -----------------------------------------------------------------------------

CREATE TABLE LIGNE_CONTRAT
   (
    CODE_LIGNE int8 NOT NULL  ,
    NUMERO_CONTRAT int8 NOT NULL  ,
    ORDRE_LIGNE int2 NULL  ,
    DESIGNATION text NULL  ,
    QUANTITE int4 NOT NULL  ,
    PRIX_UNITAIRE_HT money NOT NULL  ,
    REMISE_TAUX int4 NULL  ,
    REMISE_MONTANT money NULL  ,
    TAUX_TVA_APPLIQUE int4 NULL  
   );

-- -----------------------------------------------------------------------------
--       INDEX DE LA TABLE LIGNE_CONTRAT
-- -----------------------------------------------------------------------------

CREATE  INDEX I_FK_LIGNE_CONTRAT_CONTRAT_REC
     ON LIGNE_CONTRAT (NUMERO_CONTRAT)
    ;

-- -----------------------------------------------------------------------------
--       TABLE : EDITION_LEGALE
-- -----------------------------------------------------------------------------

CREATE TABLE EDITION_LEGALE
   (
    NUMERO_EDITION int8 NOT NULL  ,
    MATRICULE_UTILISATEUR char(32) NOT NULL  ,
    NUMERO_EXERCICE int4 NOT NULL  ,
    NUMERO_JOURNAL int4 NOT NULL  ,
    TYPE_DOCUMENT varchar(15) NOT NULL  ,
    DATE_DEBUT_PERIODE date NOT NULL  ,
    DATE_FIN_PERIODE date NOT NULL  ,
    FORMAT_EXPORT varchar(10) NULL  ,
    EMPREINTE_SHA256 char(32) NULL  
   );

-- -----------------------------------------------------------------------------
--       INDEX DE LA TABLE EDITION_LEGALE
-- -----------------------------------------------------------------------------

CREATE  INDEX I_FK_EDITION_LEGALE_UTILISATEU
     ON EDITION_LEGALE (MATRICULE_UTILISATEUR)
    ;

CREATE  INDEX I_FK_EDITION_LEGALE_EXERCICE_C
     ON EDITION_LEGALE (NUMERO_EXERCICE)
    ;

CREATE  INDEX I_FK_EDITION_LEGALE_JOURNAL
     ON EDITION_LEGALE (NUMERO_JOURNAL)
    ;

-- -----------------------------------------------------------------------------
--       TABLE : COMPTE_TRESORERIE
-- -----------------------------------------------------------------------------

CREATE TABLE COMPTE_TRESORERIE
   (
    NUMERO_COMPTE_TRESORERIE int4 NOT NULL  ,
    CODE_COMPTE int4 NOT NULL  ,
    NUMERO_JOURNAL int4 NOT NULL  ,
    NUMERO_DEVISE int4 NOT NULL  ,
    CODE_TRESORERIE varchar(20) NOT NULL  ,
    LIBELLE_TRESORERIE varchar(100) NULL  ,
    TYPE_TRESORERIE varchar(25) NULL  ,
    NOM_ORGANISME varchar(100) NULL  ,
    NUMERO_COMPTE_EXTERNE varchar(34) NULL  ,
    CODE_BIC varchar(11) NULL  ,
    DATE_OUVERTURE date NULL  ,
    DATE_FERMETURE date NULL  ,
    EST_ACTIF bool NULL  
   );

-- -----------------------------------------------------------------------------
--       INDEX DE LA TABLE COMPTE_TRESORERIE
-- -----------------------------------------------------------------------------

CREATE UNIQUE INDEX I_FK_COMPTE_TRESORERIE_COMPTE_
     ON COMPTE_TRESORERIE (CODE_COMPTE)
    ;

CREATE  INDEX I_FK_COMPTE_TRESORERIE_JOURNAL
     ON COMPTE_TRESORERIE (NUMERO_JOURNAL)
    ;

CREATE  INDEX I_FK_COMPTE_TRESORERIE_DEVISE
     ON COMPTE_TRESORERIE (NUMERO_DEVISE)
    ;

-- -----------------------------------------------------------------------------
--       TABLE : AVOIR
-- -----------------------------------------------------------------------------

CREATE TABLE AVOIR
   (
    CODE_FACTURE_HERITAGE_FACTURE int8 NOT NULL  ,
    CODE_FACTURE int8 NOT NULL  ,
    TYPE_AVOIR varchar(12810) NULL  ,
    MOTIF_CODE varchar(25) NULL  ,
    MOTIF_DETAIL text NULL  ,
    NUMERO_FACTURE varchar(30) NOT NULL  ,
    TYPE_FACTURE varchar(10) NOT NULL  ,
    DATE_EMISSION date NOT NULL  ,
    DATE_ECHEANCE date NOT NULL  ,
    DATE_VALIDATION timestamp NOT NULL  ,
    STATUT_FACTURE varchar(20) NOT NULL  ,
    OBJET_FACTURE text NOT NULL  ,
    REFERENCE_TIERS varchar(50) NULL  ,
    DATE_RECEPTION date NULL  ,
    TAUX_CHANGE int4 NULL  ,
    REMISE_GLOBAL_TAUX int4 NULL  ,
    REMISE_GLOBAL_MONTANT money NULL  ,
    MENTIONS_LEGALES text NULL  ,
    MOTIF_ANNULATION text NULL  ,
    DATE_ANNULATION timestamp NULL  ,
    DATE_CREATION timestamp NULL  
   );

-- -----------------------------------------------------------------------------
--       INDEX DE LA TABLE AVOIR
-- -----------------------------------------------------------------------------

CREATE  INDEX I_FK_AVOIR_FACTURE
     ON AVOIR (CODE_FACTURE)
    ;

-- -----------------------------------------------------------------------------
--       TABLE : CATEGORIE_ARTICLE
-- -----------------------------------------------------------------------------

CREATE TABLE CATEGORIE_ARTICLE
   (
    NUMERO_CATEGORIE int4 NOT NULL  ,
    NUMERO_CATEGORIE_SE_SUBDIVISER_E int4 NULL  ,
    CODE_CATEGORIE varchar(20) NOT NULL  ,
    LIBELLE_CATEGORIE varchar(100) NULL  
   );

-- -----------------------------------------------------------------------------
--       INDEX DE LA TABLE CATEGORIE_ARTICLE
-- -----------------------------------------------------------------------------

CREATE  INDEX I_FK_CATEGORIE_ARTICLE_CATEGOR
     ON CATEGORIE_ARTICLE (NUMERO_CATEGORIE_SE_SUBDIVISER_E)
    ;

-- -----------------------------------------------------------------------------
--       TABLE : CLIENT
-- -----------------------------------------------------------------------------

CREATE TABLE CLIENT
   (
    MATRICULE_TIERS int8 NOT NULL  ,
    NUMERO_CONDITION int4 NULL  ,
    CODE_COMPTE int4 NOT NULL  ,
    PLAFOND_CREDIT money NULL  ,
    REMISE_HABITUELLE_TAUX int4 NULL  ,
    EST_BLOQUE bool NULL  ,
    MOTIF_BLOCAGE varchar(128) NULL  ,
    CODE_TIERS varchar(20) NOT NULL  ,
    TYPE_PERSONNE char(1) NULL  ,
    NOM_TIERS varchar(128) NOT NULL  ,
    PRENOM_TIERS varchar(128) NULL  ,
    NOM_COMMERCIAL varchar(128) NOT NULL  ,
    FORME_JURIDIQUE varchar(50) NOT NULL  ,
    IDENTIFIANT_FISCAL varchar(50) NOT NULL  ,
    NUMERO_REGISTRE_COMMERCIAL varchar(30) NOT NULL  ,
    REGIME_TVA varchar(12) NOT NULL  ,
    EMAIL_PRINCIPAL varchar(128) NOT NULL  ,
    TELEPHONE_PRINCIPAL varchar(20) NULL  ,
    SITE_WEB varchar(128) NULL  ,
    OBSERVATIONS text NULL  ,
    EST_ACTIF bool NOT NULL  ,
    DATE_CREATION timestamp NOT NULL  ,
    DATE_DESACTIVATION date NULL  
   );

-- -----------------------------------------------------------------------------
--       INDEX DE LA TABLE CLIENT
-- -----------------------------------------------------------------------------

CREATE  INDEX I_FK_CLIENT_CONDITION_PAIEMENT
     ON CLIENT (NUMERO_CONDITION)
    ;

CREATE UNIQUE INDEX I_FK_CLIENT_COMPTE_COMPTABLE
     ON CLIENT (CODE_COMPTE)
    ;

-- -----------------------------------------------------------------------------
--       TABLE : FACTURE_ACOMPTE
-- -----------------------------------------------------------------------------

CREATE TABLE FACTURE_ACOMPTE
   (
    CODE_FACTURE int8 NOT NULL  ,
    TAUX_ACOMPTE int4 NULL  ,
    REFERENCE_COMMANDE varchar(50) NULL  ,
    NUMERO_FACTURE varchar(30) NOT NULL  ,
    TYPE_FACTURE varchar(10) NOT NULL  ,
    DATE_EMISSION date NOT NULL  ,
    DATE_ECHEANCE date NOT NULL  ,
    DATE_VALIDATION timestamp NOT NULL  ,
    STATUT_FACTURE varchar(20) NOT NULL  ,
    OBJET_FACTURE text NOT NULL  ,
    REFERENCE_TIERS varchar(50) NULL  ,
    DATE_RECEPTION date NULL  ,
    TAUX_CHANGE int4 NULL  ,
    REMISE_GLOBAL_TAUX int4 NULL  ,
    REMISE_GLOBAL_MONTANT money NULL  ,
    MENTIONS_LEGALES text NULL  ,
    MOTIF_ANNULATION text NULL  ,
    DATE_ANNULATION timestamp NULL  ,
    DATE_CREATION timestamp NULL  
   );

-- -----------------------------------------------------------------------------
--       TABLE : JOURNAL
-- -----------------------------------------------------------------------------

CREATE TABLE JOURNAL
   (
    NUMERO_JOURNAL int4 NOT NULL  ,
    CODE_JOURNAL varchar(5) NOT NULL  ,
    LIBELLE_JOURNAL varchar(100) NULL  ,
    TYPE_JOURNAL varchar(25) NOT NULL  ,
    EST_ACTIF bool NULL  
   );

-- -----------------------------------------------------------------------------
--       TABLE : COMPTE_COMPTABLE
-- -----------------------------------------------------------------------------

CREATE TABLE COMPTE_COMPTABLE
   (
    CODE_COMPTE int4 NOT NULL  ,
    CODE_COMPTE_SE_DETAILLER_EN int4 NULL  ,
    NUMERO_CLASSE int4 NOT NULL  ,
    NUMERO_COMPTE varchar(15) NOT NULL  ,
    INTITULE_COMPTE varchar(128) NOT NULL  ,
    NATURE_COMPTABLE varchar(15) NULL  ,
    SENS_NORMAL char(32) NULL  ,
    EST_NORMAL bool NULL  ,
    EST_LETTRABLE bool NULL  ,
    EST_COLLECTIF bool NULL  ,
    EST_AUXILLIAIRE bool NULL  ,
    EST_IMPUTABLE bool NULL  ,
    EST_ACTIF bool NULL  ,
    DATE_CREATION date NULL  
   );

-- -----------------------------------------------------------------------------
--       INDEX DE LA TABLE COMPTE_COMPTABLE
-- -----------------------------------------------------------------------------

CREATE  INDEX I_FK_COMPTE_COMPTABLE_COMPTE_C
     ON COMPTE_COMPTABLE (CODE_COMPTE_SE_DETAILLER_EN)
    ;

CREATE  INDEX I_FK_COMPTE_COMPTABLE_CLASSE_C
     ON COMPTE_COMPTABLE (NUMERO_CLASSE)
    ;

-- -----------------------------------------------------------------------------
--       TABLE : TAUX_CHANGE
-- -----------------------------------------------------------------------------

CREATE TABLE TAUX_CHANGE
   (
    NUMERO_TAUX_CHANGE int8 NOT NULL  ,
    NUMERO_DEVISE int4 NOT NULL  ,
    NUMERO_DEVISE_CONVERTIR_DE int4 NOT NULL  ,
    DATE_TAUX date NOT NULL  ,
    TAUX int4 NOT NULL  
   );

-- -----------------------------------------------------------------------------
--       INDEX DE LA TABLE TAUX_CHANGE
-- -----------------------------------------------------------------------------

CREATE  INDEX I_FK_TAUX_CHANGE_DEVISE
     ON TAUX_CHANGE (NUMERO_DEVISE)
    ;

CREATE  INDEX I_FK_TAUX_CHANGE_DEVISE1
     ON TAUX_CHANGE (NUMERO_DEVISE_CONVERTIR_DE)
    ;

-- -----------------------------------------------------------------------------
--       TABLE : INCIDENT_PAIEMENT
-- -----------------------------------------------------------------------------

CREATE TABLE INCIDENT_PAIEMENT
   (
    NUMERO_INCIDENT int8 NOT NULL  ,
    MATRICULE_UTILISATEUR char(32) NOT NULL  ,
    CODE_REGLEMENT int8 NOT NULL  ,
    TYPE_INCIDENT varchar(25) NOT NULL  ,
    DATE_INCIDENT date NOT NULL  ,
    MOTIF_INCIDENT varchar(128) NOT NULL  ,
    FRAIS_INCIDENT money NOT NULL  ,
    DATE_ENREGISTREMENT timestamp NOT NULL  
   );

-- -----------------------------------------------------------------------------
--       INDEX DE LA TABLE INCIDENT_PAIEMENT
-- -----------------------------------------------------------------------------

CREATE  INDEX I_FK_INCIDENT_PAIEMENT_UTILISA
     ON INCIDENT_PAIEMENT (MATRICULE_UTILISATEUR)
    ;

CREATE  INDEX I_FK_INCIDENT_PAIEMENT_REGLEME
     ON INCIDENT_PAIEMENT (CODE_REGLEMENT)
    ;

-- -----------------------------------------------------------------------------
--       TABLE : MODE_PAIEMENT
-- -----------------------------------------------------------------------------

CREATE TABLE MODE_PAIEMENT
   (
    NUMERO_MODE_PAIEMENT int4 NOT NULL  ,
    CODE_MODE varchar(10) NOT NULL  ,
    LIBELLE_MODE varchar(60) NULL  ,
    REFERENCE_OBLIGATOIRE bool NOT NULL  ,
    EST_DIFFERE bool NULL  ,
    EST_ACTIF bool NULL  
   );

-- -----------------------------------------------------------------------------
--       TABLE : ARTICLE
-- -----------------------------------------------------------------------------

CREATE TABLE ARTICLE
   (
    CODE_ARTICLE int8 NOT NULL  ,
    NUMERO_CATEGORIE int4 NULL  ,
    CODE_COMPTE int4 NULL  ,
    CODE_COMPTE_IMPUTER_ACHAT_DEFAUT int4 NULL  ,
    NUMERO_UNITE int4 NOT NULL  ,
    NUMERO_TAXE int4 NOT NULL  ,
    REFERENCE_ARTICLE varchar(30) NOT NULL  ,
    DESIGNATION varchar(128) NOT NULL  ,
    DESCRIPTION_ARTICLE text NULL  ,
    TYPE_ARTICLE varchar(128) NULL  ,
    PRIX_ACAHAT_HT money NULL  ,
    PRIX_VENTE_HT money NULL  ,
    EST_VENDABLE bool NULL  ,
    EST_ACHETABLE char(32) NULL  ,
    EST_ACTIF bool NULL  ,
    DATE_CREATION timestamp NULL  
   );

-- -----------------------------------------------------------------------------
--       INDEX DE LA TABLE ARTICLE
-- -----------------------------------------------------------------------------

CREATE  INDEX I_FK_ARTICLE_CATEGORIE_ARTICLE
     ON ARTICLE (NUMERO_CATEGORIE)
    ;

CREATE  INDEX I_FK_ARTICLE_COMPTE_COMPTABLE
     ON ARTICLE (CODE_COMPTE)
    ;

CREATE  INDEX I_FK_ARTICLE_COMPTE_COMPTABLE1
     ON ARTICLE (CODE_COMPTE_IMPUTER_ACHAT_DEFAUT)
    ;

CREATE  INDEX I_FK_ARTICLE_UNITE_MESURE
     ON ARTICLE (NUMERO_UNITE)
    ;

CREATE  INDEX I_FK_ARTICLE_TAXE
     ON ARTICLE (NUMERO_TAXE)
    ;

-- -----------------------------------------------------------------------------
--       TABLE : JOURNAL_AUDIT
-- -----------------------------------------------------------------------------

CREATE TABLE JOURNAL_AUDIT
   (
    NUMERO_AUDIT int8 NOT NULL  ,
    MATRICULE_UTILISATEUR char(32) NOT NULL  ,
    DATE_ACTION timestamp NOT NULL  ,
    TYPE_ACTION varchar(20) NOT NULL  ,
    NOM_OBJET varchar(50) NULL  ,
    NUMERO_OBJET int8 NULL  ,
    COMMENTAIRE varchar(128) NULL  
   );

-- -----------------------------------------------------------------------------
--       INDEX DE LA TABLE JOURNAL_AUDIT
-- -----------------------------------------------------------------------------

CREATE  INDEX I_FK_JOURNAL_AUDIT_UTILISATEUR
     ON JOURNAL_AUDIT (MATRICULE_UTILISATEUR)
    ;

-- -----------------------------------------------------------------------------
--       TABLE : ROLE
-- -----------------------------------------------------------------------------

CREATE TABLE ROLE
   (
    NUMERO_ROLE int4 NOT NULL  ,
    CODE_ROLE varchar(20) NOT NULL  ,
    LIBELLE_ROLE varchar(60) NULL  ,
    DESCRIPTION_ROLE varchar(128) NULL  
   );

-- -----------------------------------------------------------------------------
--       TABLE : LIGNE_DEVIS
-- -----------------------------------------------------------------------------

CREATE TABLE LIGNE_DEVIS
   (
    CODE_LIGNE int8 NOT NULL  ,
    CODE_DEVIS int8 NOT NULL  ,
    ORDRE_LIGNE int2 NULL  ,
    DESIGNATION text NULL  ,
    QUANTITE int4 NOT NULL  ,
    PRIX_UNITAIRE_HT money NOT NULL  ,
    REMISE_TAUX int4 NULL  ,
    REMISE_MONTANT money NULL  ,
    TAUX_TVA_APPLIQUE int4 NULL  
   );

-- -----------------------------------------------------------------------------
--       INDEX DE LA TABLE LIGNE_DEVIS
-- -----------------------------------------------------------------------------

CREATE  INDEX I_FK_LIGNE_DEVIS_DEVIS
     ON LIGNE_DEVIS (CODE_DEVIS)
    ;

-- -----------------------------------------------------------------------------
--       TABLE : LIGNE_ECRITURE
-- -----------------------------------------------------------------------------

CREATE TABLE LIGNE_ECRITURE
   (
    CODE_LIGNE_ECRITURE int8 NOT NULL  ,
    NUMERO_TAXE int4 NULL  ,
    CODE_COMPTE int4 NOT NULL  ,
    CODE_ECRITURE int8 NOT NULL  ,
    NUMERO_DEVISE int4 NULL  ,
    NUMERO_LETTRAGE int8 NULL  ,
    MATRICULE_TIERS int8 NULL  ,
    NUMERO_LIGNE int4 NOT NULL  ,
    LIBELLE_LIGNE varchar(128) NULL  ,
    SENS char(1) NOT NULL  ,
    MONTANT money NOT NULL  ,
    MONTANT_DEVISE money NULL  ,
    DATE_ECHEANCE date NULL  
   );

-- -----------------------------------------------------------------------------
--       INDEX DE LA TABLE LIGNE_ECRITURE
-- -----------------------------------------------------------------------------

CREATE  INDEX I_FK_LIGNE_ECRITURE_TAXE
     ON LIGNE_ECRITURE (NUMERO_TAXE)
    ;

CREATE  INDEX I_FK_LIGNE_ECRITURE_COMPTE_COM
     ON LIGNE_ECRITURE (CODE_COMPTE)
    ;

CREATE  INDEX I_FK_LIGNE_ECRITURE_ECRITURE
     ON LIGNE_ECRITURE (CODE_ECRITURE)
    ;

CREATE  INDEX I_FK_LIGNE_ECRITURE_DEVISE
     ON LIGNE_ECRITURE (NUMERO_DEVISE)
    ;

CREATE  INDEX I_FK_LIGNE_ECRITURE_LETTRAGE
     ON LIGNE_ECRITURE (NUMERO_LETTRAGE)
    ;

CREATE  INDEX I_FK_LIGNE_ECRITURE_TIERS
     ON LIGNE_ECRITURE (MATRICULE_TIERS)
    ;

-- -----------------------------------------------------------------------------
--       TABLE : REGLEMENT
-- -----------------------------------------------------------------------------

CREATE TABLE REGLEMENT
   (
    CODE_REGLEMENT int8 NOT NULL  ,
    NUMERO_EXERCICE int4 NOT NULL  ,
    MATRICULE_UTILISATEUR char(32) NOT NULL  ,
    MATRICULE_TIERS int8 NOT NULL  ,
    NUMERO_MODE_PAIEMENT int4 NOT NULL  ,
    NUMERO_COMPTE_TRESORERIE int4 NOT NULL  ,
    MATRICULE_UTILISATEUR_VALIDER_RE char(32) NULL  ,
    NUMERO_DEVISE int4 NOT NULL  ,
    NUMERO_REGLEMENT varchar(30) NOT NULL  ,
    SENS_REGLEMENT char(1) NOT NULL  ,
    DATE_OP�RATION date NULL  ,
    DATE_VALEUR date NULL  ,
    MONTANT_TOTAL money NULL  ,
    FRAIS_BANCAIRES money NULL  ,
    TAUX_CHANGE int4 NULL  ,
    REFERENCE_JUSTIFICATIVE varchar(100) NULL  ,
    LIBELLE_REGLEMENT text NULL  ,
    STATUT_REGLEMENT varchar(15) NULL  ,
    DATE_VALIDATION timestamp NULL  ,
    DATE_CREATION date NULL  
   );

-- -----------------------------------------------------------------------------
--       INDEX DE LA TABLE REGLEMENT
-- -----------------------------------------------------------------------------

CREATE  INDEX I_FK_REGLEMENT_EXERCICE_COMPTA
     ON REGLEMENT (NUMERO_EXERCICE)
    ;

CREATE  INDEX I_FK_REGLEMENT_UTILISATEUR
     ON REGLEMENT (MATRICULE_UTILISATEUR)
    ;

CREATE  INDEX I_FK_REGLEMENT_TIERS
     ON REGLEMENT (MATRICULE_TIERS)
    ;

CREATE  INDEX I_FK_REGLEMENT_MODE_PAIEMENT
     ON REGLEMENT (NUMERO_MODE_PAIEMENT)
    ;

CREATE  INDEX I_FK_REGLEMENT_COMPTE_TRESORER
     ON REGLEMENT (NUMERO_COMPTE_TRESORERIE)
    ;

CREATE  INDEX I_FK_REGLEMENT_UTILISATEUR1
     ON REGLEMENT (MATRICULE_UTILISATEUR_VALIDER_RE)
    ;

CREATE  INDEX I_FK_REGLEMENT_DEVISE
     ON REGLEMENT (NUMERO_DEVISE)
    ;

-- -----------------------------------------------------------------------------
--       TABLE : EXERCICE_COMPTABLE
-- -----------------------------------------------------------------------------

CREATE TABLE EXERCICE_COMPTABLE
   (
    NUMERO_EXERCICE int4 NOT NULL  ,
    CODE_EXERCICE varchar(10) NOT NULL  ,
    LIBELLE_EXERCICE varchar(60) NULL  ,
    DATE_OUVERTURE date NULL  ,
    DATE_CLOTURE date NULL  ,
    STATUT_EXERCICE varchar(15) NULL  ,
    DATE_VERROUILLAGE timestamp NULL  
   );

-- -----------------------------------------------------------------------------
--       TABLE : IMPUTER
-- -----------------------------------------------------------------------------

CREATE TABLE IMPUTER
   (
    CODE_REGLEMENT int8 NOT NULL  ,
    CODE_FACTURE int8 NOT NULL  ,
    MONTANT_IMPUTE money NULL  ,
    DATE_IMPUTATION timestamp NULL  ,
    ECART_DE_CHANGE money NULL  
   );

-- -----------------------------------------------------------------------------
--       INDEX DE LA TABLE IMPUTER
-- -----------------------------------------------------------------------------

CREATE  INDEX I_FK_IMPUTER_REGLEMENT
     ON IMPUTER (CODE_REGLEMENT)
    ;

CREATE  INDEX I_FK_IMPUTER_FACTURE
     ON IMPUTER (CODE_FACTURE)
    ;

-- -----------------------------------------------------------------------------
--       TABLE : COMPENSER
-- -----------------------------------------------------------------------------

CREATE TABLE COMPENSER
   (
    CODE_FACTURE_HERITAGE_FACTURE int8 NOT NULL  ,
    CODE_FACTURE int8 NOT NULL  ,
    MONTANT_COMPENSE money NULL  ,
    DATE_COMPENSATION date NULL  
   );

-- -----------------------------------------------------------------------------
--       INDEX DE LA TABLE COMPENSER
-- -----------------------------------------------------------------------------

CREATE  INDEX I_FK_COMPENSER_AVOIR
     ON COMPENSER (CODE_FACTURE_HERITAGE_FACTURE)
    ;

CREATE  INDEX I_FK_COMPENSER_FACTURE
     ON COMPENSER (CODE_FACTURE)
    ;

-- -----------------------------------------------------------------------------
--       TABLE : VERROUILLER
-- -----------------------------------------------------------------------------

CREATE TABLE VERROUILLER
   (
    MATRICULE_UTILISATEUR char(32) NOT NULL  ,
    NUMERO_EXERCICE int4 NOT NULL  
   );

-- -----------------------------------------------------------------------------
--       INDEX DE LA TABLE VERROUILLER
-- -----------------------------------------------------------------------------

CREATE  INDEX I_FK_VERROUILLER_UTILISATEUR
     ON VERROUILLER (MATRICULE_UTILISATEUR)
    ;

CREATE  INDEX I_FK_VERROUILLER_EXERCICE_COMP
     ON VERROUILLER (NUMERO_EXERCICE)
    ;

-- -----------------------------------------------------------------------------
--       TABLE : DEDUIRE_ACOMPTE
-- -----------------------------------------------------------------------------

CREATE TABLE DEDUIRE_ACOMPTE
   (
    CODE_FACTURE int8 NOT NULL  ,
    CODE_FACTURE_1 int8 NOT NULL  ,
    MONTANT_DEDUIT money NULL  ,
    DATE_DEDUCTION date NULL  
   );

-- -----------------------------------------------------------------------------
--       INDEX DE LA TABLE DEDUIRE_ACOMPTE
-- -----------------------------------------------------------------------------

CREATE  INDEX I_FK_DEDUIRE_ACOMPTE_FACTURE
     ON DEDUIRE_ACOMPTE (CODE_FACTURE)
    ;

CREATE  INDEX I_FK_DEDUIRE_ACOMPTE_FACTURE_A
     ON DEDUIRE_ACOMPTE (CODE_FACTURE_1)
    ;

-- -----------------------------------------------------------------------------
--       TABLE : ACCORDER
-- -----------------------------------------------------------------------------

CREATE TABLE ACCORDER
   (
    NUMERO_PERMISSION int4 NOT NULL  ,
    NUMERO_ROLE int4 NOT NULL  
   );

-- -----------------------------------------------------------------------------
--       INDEX DE LA TABLE ACCORDER
-- -----------------------------------------------------------------------------

CREATE  INDEX I_FK_ACCORDER_PERMISSION
     ON ACCORDER (NUMERO_PERMISSION)
    ;

CREATE  INDEX I_FK_ACCORDER_ROLE
     ON ACCORDER (NUMERO_ROLE)
    ;

-- -----------------------------------------------------------------------------
--       TABLE : POSSEDER_ROLE
-- -----------------------------------------------------------------------------

CREATE TABLE POSSEDER_ROLE
   (
    MATRICULE_UTILISATEUR char(32) NOT NULL  ,
    NUMERO_ROLE int4 NOT NULL  ,
    DATE_ATTRIBUTION timestamp NULL  
   );

-- -----------------------------------------------------------------------------
--       INDEX DE LA TABLE POSSEDER_ROLE
-- -----------------------------------------------------------------------------

CREATE  INDEX I_FK_POSSEDER_ROLE_UTILISATEUR
     ON POSSEDER_ROLE (MATRICULE_UTILISATEUR)
    ;

CREATE  INDEX I_FK_POSSEDER_ROLE_ROLE
     ON POSSEDER_ROLE (NUMERO_ROLE)
    ;


-- -----------------------------------------------------------------------------
--       CREATION DES REFERENCES DE TABLE
-- -----------------------------------------------------------------------------


ALTER TABLE LIGNE_FACTURE ADD 
     CONSTRAINT FK_LIGNE_FACTURE_LIGNE_FACTURE
          FOREIGN KEY (CODE_LIGNE_1)
               REFERENCES LIGNE_FACTURE (CODE_LIGNE);

ALTER TABLE LIGNE_FACTURE ADD 
     CONSTRAINT FK_LIGNE_FACTURE_FACTURE
          FOREIGN KEY (CODE_FACTURE)
               REFERENCES FACTURE (CODE_FACTURE);

ALTER TABLE LIGNE_FACTURE ADD 
     CONSTRAINT FK_LIGNE_FACTURE_LIGNE_DOCUMENT
          FOREIGN KEY (CODE_LIGNE)
               REFERENCES LIGNE_DOCUMENT (CODE_LIGNE);

ALTER TABLE LETTRAGE ADD 
     CONSTRAINT FK_LETTRAGE_COMPTE_COMPTABLE
          FOREIGN KEY (CODE_COMPTE)
               REFERENCES COMPTE_COMPTABLE (CODE_COMPTE);

ALTER TABLE LETTRAGE ADD 
     CONSTRAINT FK_LETTRAGE_UTILISATEUR
          FOREIGN KEY (MATRICULE_UTILISATEUR)
               REFERENCES UTILISATEUR (MATRICULE_UTILISATEUR);

ALTER TABLE FACTURE ADD 
     CONSTRAINT FK_FACTURE_UTILISATEUR
          FOREIGN KEY (MATRICULE_UTILISATEUR)
               REFERENCES UTILISATEUR (MATRICULE_UTILISATEUR);

ALTER TABLE FACTURE ADD 
     CONSTRAINT FK_FACTURE_CONTRAT_RECURRENT
          FOREIGN KEY (NUMERO_CONTRAT)
               REFERENCES CONTRAT_RECURRENT (NUMERO_CONTRAT);

ALTER TABLE FACTURE ADD 
     CONSTRAINT FK_FACTURE_DEVIS
          FOREIGN KEY (CODE_DEVIS)
               REFERENCES DEVIS (CODE_DEVIS);

ALTER TABLE FACTURE ADD 
     CONSTRAINT FK_FACTURE_UTILISATEUR1
          FOREIGN KEY (MATRICULE_UTILISATEUR_VALIDER_FA)
               REFERENCES UTILISATEUR (MATRICULE_UTILISATEUR);

ALTER TABLE FACTURE ADD 
     CONSTRAINT FK_FACTURE_TIERS
          FOREIGN KEY (MATRICULE_TIERS)
               REFERENCES TIERS (MATRICULE_TIERS);

ALTER TABLE FACTURE ADD 
     CONSTRAINT FK_FACTURE_ADRESSE_TIERS
          FOREIGN KEY (CODE_ADRESSE)
               REFERENCES ADRESSE_TIERS (CODE_ADRESSE);

ALTER TABLE FACTURE ADD 
     CONSTRAINT FK_FACTURE_EXERCICE_COMPTABLE
          FOREIGN KEY (NUMERO_EXERCICE)
               REFERENCES EXERCICE_COMPTABLE (NUMERO_EXERCICE);

ALTER TABLE FACTURE ADD 
     CONSTRAINT FK_FACTURE_DEVISE
          FOREIGN KEY (NUMERO_DEVISE)
               REFERENCES DEVISE (NUMERO_DEVISE);

ALTER TABLE FACTURE ADD 
     CONSTRAINT FK_FACTURE_CONDITION_PAIEMENT
          FOREIGN KEY (NUMERO_CONDITION)
               REFERENCES CONDITION_PAIEMENT (NUMERO_CONDITION);

ALTER TABLE FOURNISSEUR ADD 
     CONSTRAINT FK_FOURNISSEUR_CONDITION_PAIEMEN
          FOREIGN KEY (NUMERO_CONDITION)
               REFERENCES CONDITION_PAIEMENT (NUMERO_CONDITION);

ALTER TABLE FOURNISSEUR ADD 
     CONSTRAINT FK_FOURNISSEUR_COMPTE_COMPTABLE
          FOREIGN KEY (CODE_COMPTE)
               REFERENCES COMPTE_COMPTABLE (CODE_COMPTE);

ALTER TABLE FOURNISSEUR ADD 
     CONSTRAINT FK_FOURNISSEUR_TIERS
          FOREIGN KEY (MATRICULE_TIERS)
               REFERENCES TIERS (MATRICULE_TIERS);

ALTER TABLE DEVIS ADD 
     CONSTRAINT FK_DEVIS_UTILISATEUR
          FOREIGN KEY (MATRICULE_UTILISATEUR)
               REFERENCES UTILISATEUR (MATRICULE_UTILISATEUR);

ALTER TABLE DEVIS ADD 
     CONSTRAINT FK_DEVIS_CONDITION_PAIEMENT
          FOREIGN KEY (NUMERO_CONDITION)
               REFERENCES CONDITION_PAIEMENT (NUMERO_CONDITION);

ALTER TABLE DEVIS ADD 
     CONSTRAINT FK_DEVIS_CLIENT
          FOREIGN KEY (MATRICULE_TIERS)
               REFERENCES CLIENT (MATRICULE_TIERS);

ALTER TABLE DEVIS ADD 
     CONSTRAINT FK_DEVIS_DEVISE
          FOREIGN KEY (NUMERO_DEVISE)
               REFERENCES DEVISE (NUMERO_DEVISE);

ALTER TABLE COORDONNEES_BANCAIRE_TIERS ADD 
     CONSTRAINT FK_COORDONNEES_BANCAIRE_TIERS_TI
          FOREIGN KEY (MATRICULE_TIERS)
               REFERENCES TIERS (MATRICULE_TIERS);

ALTER TABLE TAXE ADD 
     CONSTRAINT FK_TAXE_COMPTE_COMPTABLE
          FOREIGN KEY (CODE_COMPTE)
               REFERENCES COMPTE_COMPTABLE (CODE_COMPTE);

ALTER TABLE TAXE ADD 
     CONSTRAINT FK_TAXE_COMPTE_COMPTABLE1
          FOREIGN KEY (CODE_COMPTE_COLLECTER_TVA)
               REFERENCES COMPTE_COMPTABLE (CODE_COMPTE);

ALTER TABLE CONTRAT_RECURRENT ADD 
     CONSTRAINT FK_CONTRAT_RECURRENT_DEVISE
          FOREIGN KEY (NUMERO_DEVISE)
               REFERENCES DEVISE (NUMERO_DEVISE);

ALTER TABLE CONTRAT_RECURRENT ADD 
     CONSTRAINT FK_CONTRAT_RECURRENT_CONDITION_P
          FOREIGN KEY (NUMERO_CONDITION)
               REFERENCES CONDITION_PAIEMENT (NUMERO_CONDITION);

ALTER TABLE CONTRAT_RECURRENT ADD 
     CONSTRAINT FK_CONTRAT_RECURRENT_TIERS
          FOREIGN KEY (MATRICULE_TIERS)
               REFERENCES TIERS (MATRICULE_TIERS);

ALTER TABLE LIGNE_DOCUMENT ADD 
     CONSTRAINT FK_LIGNE_DOCUMENT_COMPTE_COMPTAB
          FOREIGN KEY (CODE_COMPTE)
               REFERENCES COMPTE_COMPTABLE (CODE_COMPTE);

ALTER TABLE LIGNE_DOCUMENT ADD 
     CONSTRAINT FK_LIGNE_DOCUMENT_UNITE_MESURE
          FOREIGN KEY (NUMERO_UNITE)
               REFERENCES UNITE_MESURE (NUMERO_UNITE);

ALTER TABLE LIGNE_DOCUMENT ADD 
     CONSTRAINT FK_LIGNE_DOCUMENT_TAXE
          FOREIGN KEY (NUMERO_TAXE)
               REFERENCES TAXE (NUMERO_TAXE);

ALTER TABLE LIGNE_DOCUMENT ADD 
     CONSTRAINT FK_LIGNE_DOCUMENT_ARTICLE
          FOREIGN KEY (CODE_ARTICLE)
               REFERENCES ARTICLE (CODE_ARTICLE);

ALTER TABLE ADRESSE_TIERS ADD 
     CONSTRAINT FK_ADRESSE_TIERS_TIERS
          FOREIGN KEY (MATRICULE_TIERS)
               REFERENCES TIERS (MATRICULE_TIERS);

ALTER TABLE ECRITURE ADD 
     CONSTRAINT FK_ECRITURE_EXERCICE_COMPTABLE
          FOREIGN KEY (NUMERO_EXERCICE)
               REFERENCES EXERCICE_COMPTABLE (NUMERO_EXERCICE);

ALTER TABLE ECRITURE ADD 
     CONSTRAINT FK_ECRITURE_ECRITURE
          FOREIGN KEY (CODE_ECRITURE_CONTREPASSER)
               REFERENCES ECRITURE (CODE_ECRITURE);

ALTER TABLE ECRITURE ADD 
     CONSTRAINT FK_ECRITURE_ECRITURE1
          FOREIGN KEY (CODE_ECRITURE_1)
               REFERENCES ECRITURE (CODE_ECRITURE);

ALTER TABLE ECRITURE ADD 
     CONSTRAINT FK_ECRITURE_FACTURE
          FOREIGN KEY (CODE_FACTURE)
               REFERENCES FACTURE (CODE_FACTURE);

ALTER TABLE ECRITURE ADD 
     CONSTRAINT FK_ECRITURE_UTILISATEUR
          FOREIGN KEY (MATRICULE_UTILISATEUR)
               REFERENCES UTILISATEUR (MATRICULE_UTILISATEUR);

ALTER TABLE ECRITURE ADD 
     CONSTRAINT FK_ECRITURE_UTILISATEUR1
          FOREIGN KEY (MATRICULE_UTILISATEUR_VALIDER_EC)
               REFERENCES UTILISATEUR (MATRICULE_UTILISATEUR);

ALTER TABLE ECRITURE ADD 
     CONSTRAINT FK_ECRITURE_REGLEMENT
          FOREIGN KEY (CODE_REGLEMENT)
               REFERENCES REGLEMENT (CODE_REGLEMENT);

ALTER TABLE ECRITURE ADD 
     CONSTRAINT FK_ECRITURE_JOURNAL
          FOREIGN KEY (NUMERO_JOURNAL)
               REFERENCES JOURNAL (NUMERO_JOURNAL);

ALTER TABLE ECRITURE ADD 
     CONSTRAINT FK_ECRITURE_INCIDENT_PAIEMENT
          FOREIGN KEY (NUMERO_INCIDENT)
               REFERENCES INCIDENT_PAIEMENT (NUMERO_INCIDENT);

ALTER TABLE CONTACT_TIERS ADD 
     CONSTRAINT FK_CONTACT_TIERS_TIERS
          FOREIGN KEY (MATRICULE_TIERS)
               REFERENCES TIERS (MATRICULE_TIERS);

ALTER TABLE TIERS ADD 
     CONSTRAINT FK_TIERS_DEVISE
          FOREIGN KEY (NUMERO_DEVISE)
               REFERENCES DEVISE (NUMERO_DEVISE);

ALTER TABLE SEQUENCE_NUMEROTATION ADD 
     CONSTRAINT FK_SEQUENCE_NUMEROTATION_EXERCIC
          FOREIGN KEY (NUMERO_EXERCICE)
               REFERENCES EXERCICE_COMPTABLE (NUMERO_EXERCICE);

ALTER TABLE PERIODE_COMPTABLE ADD 
     CONSTRAINT FK_PERIODE_COMPTABLE_EXERCICE_CO
          FOREIGN KEY (NUMERO_EXERCICE)
               REFERENCES EXERCICE_COMPTABLE (NUMERO_EXERCICE);

ALTER TABLE STRUCTURE ADD 
     CONSTRAINT FK_STRUCTURE_DEVISE
          FOREIGN KEY (NUMERO_DEVISE)
               REFERENCES DEVISE (NUMERO_DEVISE);

ALTER TABLE LIGNE_CONTRAT ADD 
     CONSTRAINT FK_LIGNE_CONTRAT_CONTRAT_RECURRE
          FOREIGN KEY (NUMERO_CONTRAT)
               REFERENCES CONTRAT_RECURRENT (NUMERO_CONTRAT);

ALTER TABLE LIGNE_CONTRAT ADD 
     CONSTRAINT FK_LIGNE_CONTRAT_LIGNE_DOCUMENT
          FOREIGN KEY (CODE_LIGNE)
               REFERENCES LIGNE_DOCUMENT (CODE_LIGNE);

ALTER TABLE EDITION_LEGALE ADD 
     CONSTRAINT FK_EDITION_LEGALE_UTILISATEUR
          FOREIGN KEY (MATRICULE_UTILISATEUR)
               REFERENCES UTILISATEUR (MATRICULE_UTILISATEUR);

ALTER TABLE EDITION_LEGALE ADD 
     CONSTRAINT FK_EDITION_LEGALE_EXERCICE_COMPT
          FOREIGN KEY (NUMERO_EXERCICE)
               REFERENCES EXERCICE_COMPTABLE (NUMERO_EXERCICE);

ALTER TABLE EDITION_LEGALE ADD 
     CONSTRAINT FK_EDITION_LEGALE_JOURNAL
          FOREIGN KEY (NUMERO_JOURNAL)
               REFERENCES JOURNAL (NUMERO_JOURNAL);

ALTER TABLE COMPTE_TRESORERIE ADD 
     CONSTRAINT FK_COMPTE_TRESORERIE_COMPTE_COMP
          FOREIGN KEY (CODE_COMPTE)
               REFERENCES COMPTE_COMPTABLE (CODE_COMPTE);

ALTER TABLE COMPTE_TRESORERIE ADD 
     CONSTRAINT FK_COMPTE_TRESORERIE_JOURNAL
          FOREIGN KEY (NUMERO_JOURNAL)
               REFERENCES JOURNAL (NUMERO_JOURNAL);

ALTER TABLE COMPTE_TRESORERIE ADD 
     CONSTRAINT FK_COMPTE_TRESORERIE_DEVISE
          FOREIGN KEY (NUMERO_DEVISE)
               REFERENCES DEVISE (NUMERO_DEVISE);

ALTER TABLE AVOIR ADD 
     CONSTRAINT FK_AVOIR_FACTURE
          FOREIGN KEY (CODE_FACTURE)
               REFERENCES FACTURE (CODE_FACTURE);

ALTER TABLE AVOIR ADD 
     CONSTRAINT FK_AVOIR_FACTURE1
          FOREIGN KEY (CODE_FACTURE_HERITAGE_FACTURE)
               REFERENCES FACTURE (CODE_FACTURE);

ALTER TABLE CATEGORIE_ARTICLE ADD 
     CONSTRAINT FK_CATEGORIE_ARTICLE_CATEGORIE_A
          FOREIGN KEY (NUMERO_CATEGORIE_SE_SUBDIVISER_E)
               REFERENCES CATEGORIE_ARTICLE (NUMERO_CATEGORIE);

ALTER TABLE CLIENT ADD 
     CONSTRAINT FK_CLIENT_CONDITION_PAIEMENT
          FOREIGN KEY (NUMERO_CONDITION)
               REFERENCES CONDITION_PAIEMENT (NUMERO_CONDITION);

ALTER TABLE CLIENT ADD 
     CONSTRAINT FK_CLIENT_COMPTE_COMPTABLE
          FOREIGN KEY (CODE_COMPTE)
               REFERENCES COMPTE_COMPTABLE (CODE_COMPTE);

ALTER TABLE CLIENT ADD 
     CONSTRAINT FK_CLIENT_TIERS
          FOREIGN KEY (MATRICULE_TIERS)
               REFERENCES TIERS (MATRICULE_TIERS);

ALTER TABLE FACTURE_ACOMPTE ADD 
     CONSTRAINT FK_FACTURE_ACOMPTE_FACTURE
          FOREIGN KEY (CODE_FACTURE)
               REFERENCES FACTURE (CODE_FACTURE);

ALTER TABLE COMPTE_COMPTABLE ADD 
     CONSTRAINT FK_COMPTE_COMPTABLE_COMPTE_COMPT
          FOREIGN KEY (CODE_COMPTE_SE_DETAILLER_EN)
               REFERENCES COMPTE_COMPTABLE (CODE_COMPTE);

ALTER TABLE COMPTE_COMPTABLE ADD 
     CONSTRAINT FK_COMPTE_COMPTABLE_CLASSE_COMPT
          FOREIGN KEY (NUMERO_CLASSE)
               REFERENCES CLASSE_COMPTABLE (NUMERO_CLASSE);

ALTER TABLE TAUX_CHANGE ADD 
     CONSTRAINT FK_TAUX_CHANGE_DEVISE
          FOREIGN KEY (NUMERO_DEVISE)
               REFERENCES DEVISE (NUMERO_DEVISE);

ALTER TABLE TAUX_CHANGE ADD 
     CONSTRAINT FK_TAUX_CHANGE_DEVISE1
          FOREIGN KEY (NUMERO_DEVISE_CONVERTIR_DE)
               REFERENCES DEVISE (NUMERO_DEVISE);

ALTER TABLE INCIDENT_PAIEMENT ADD 
     CONSTRAINT FK_INCIDENT_PAIEMENT_UTILISATEUR
          FOREIGN KEY (MATRICULE_UTILISATEUR)
               REFERENCES UTILISATEUR (MATRICULE_UTILISATEUR);

ALTER TABLE INCIDENT_PAIEMENT ADD 
     CONSTRAINT FK_INCIDENT_PAIEMENT_REGLEMENT
          FOREIGN KEY (CODE_REGLEMENT)
               REFERENCES REGLEMENT (CODE_REGLEMENT);

ALTER TABLE ARTICLE ADD 
     CONSTRAINT FK_ARTICLE_CATEGORIE_ARTICLE
          FOREIGN KEY (NUMERO_CATEGORIE)
               REFERENCES CATEGORIE_ARTICLE (NUMERO_CATEGORIE);

ALTER TABLE ARTICLE ADD 
     CONSTRAINT FK_ARTICLE_COMPTE_COMPTABLE
          FOREIGN KEY (CODE_COMPTE)
               REFERENCES COMPTE_COMPTABLE (CODE_COMPTE);

ALTER TABLE ARTICLE ADD 
     CONSTRAINT FK_ARTICLE_COMPTE_COMPTABLE1
          FOREIGN KEY (CODE_COMPTE_IMPUTER_ACHAT_DEFAUT)
               REFERENCES COMPTE_COMPTABLE (CODE_COMPTE);

ALTER TABLE ARTICLE ADD 
     CONSTRAINT FK_ARTICLE_UNITE_MESURE
          FOREIGN KEY (NUMERO_UNITE)
               REFERENCES UNITE_MESURE (NUMERO_UNITE);

ALTER TABLE ARTICLE ADD 
     CONSTRAINT FK_ARTICLE_TAXE
          FOREIGN KEY (NUMERO_TAXE)
               REFERENCES TAXE (NUMERO_TAXE);

ALTER TABLE JOURNAL_AUDIT ADD 
     CONSTRAINT FK_JOURNAL_AUDIT_UTILISATEUR
          FOREIGN KEY (MATRICULE_UTILISATEUR)
               REFERENCES UTILISATEUR (MATRICULE_UTILISATEUR);

ALTER TABLE LIGNE_DEVIS ADD 
     CONSTRAINT FK_LIGNE_DEVIS_DEVIS
          FOREIGN KEY (CODE_DEVIS)
               REFERENCES DEVIS (CODE_DEVIS);

ALTER TABLE LIGNE_DEVIS ADD 
     CONSTRAINT FK_LIGNE_DEVIS_LIGNE_DOCUMENT
          FOREIGN KEY (CODE_LIGNE)
               REFERENCES LIGNE_DOCUMENT (CODE_LIGNE);

ALTER TABLE LIGNE_ECRITURE ADD 
     CONSTRAINT FK_LIGNE_ECRITURE_TAXE
          FOREIGN KEY (NUMERO_TAXE)
               REFERENCES TAXE (NUMERO_TAXE);

ALTER TABLE LIGNE_ECRITURE ADD 
     CONSTRAINT FK_LIGNE_ECRITURE_COMPTE_COMPTAB
          FOREIGN KEY (CODE_COMPTE)
               REFERENCES COMPTE_COMPTABLE (CODE_COMPTE);

ALTER TABLE LIGNE_ECRITURE ADD 
     CONSTRAINT FK_LIGNE_ECRITURE_ECRITURE
          FOREIGN KEY (CODE_ECRITURE)
               REFERENCES ECRITURE (CODE_ECRITURE);

ALTER TABLE LIGNE_ECRITURE ADD 
     CONSTRAINT FK_LIGNE_ECRITURE_DEVISE
          FOREIGN KEY (NUMERO_DEVISE)
               REFERENCES DEVISE (NUMERO_DEVISE);

ALTER TABLE LIGNE_ECRITURE ADD 
     CONSTRAINT FK_LIGNE_ECRITURE_LETTRAGE
          FOREIGN KEY (NUMERO_LETTRAGE)
               REFERENCES LETTRAGE (NUMERO_LETTRAGE);

ALTER TABLE LIGNE_ECRITURE ADD 
     CONSTRAINT FK_LIGNE_ECRITURE_TIERS
          FOREIGN KEY (MATRICULE_TIERS)
               REFERENCES TIERS (MATRICULE_TIERS);

ALTER TABLE REGLEMENT ADD 
     CONSTRAINT FK_REGLEMENT_EXERCICE_COMPTABLE
          FOREIGN KEY (NUMERO_EXERCICE)
               REFERENCES EXERCICE_COMPTABLE (NUMERO_EXERCICE);

ALTER TABLE REGLEMENT ADD 
     CONSTRAINT FK_REGLEMENT_UTILISATEUR
          FOREIGN KEY (MATRICULE_UTILISATEUR)
               REFERENCES UTILISATEUR (MATRICULE_UTILISATEUR);

ALTER TABLE REGLEMENT ADD 
     CONSTRAINT FK_REGLEMENT_TIERS
          FOREIGN KEY (MATRICULE_TIERS)
               REFERENCES TIERS (MATRICULE_TIERS);

ALTER TABLE REGLEMENT ADD 
     CONSTRAINT FK_REGLEMENT_MODE_PAIEMENT
          FOREIGN KEY (NUMERO_MODE_PAIEMENT)
               REFERENCES MODE_PAIEMENT (NUMERO_MODE_PAIEMENT);

ALTER TABLE REGLEMENT ADD 
     CONSTRAINT FK_REGLEMENT_COMPTE_TRESORERIE
          FOREIGN KEY (NUMERO_COMPTE_TRESORERIE)
               REFERENCES COMPTE_TRESORERIE (NUMERO_COMPTE_TRESORERIE);

ALTER TABLE REGLEMENT ADD 
     CONSTRAINT FK_REGLEMENT_UTILISATEUR1
          FOREIGN KEY (MATRICULE_UTILISATEUR_VALIDER_RE)
               REFERENCES UTILISATEUR (MATRICULE_UTILISATEUR);

ALTER TABLE REGLEMENT ADD 
     CONSTRAINT FK_REGLEMENT_DEVISE
          FOREIGN KEY (NUMERO_DEVISE)
               REFERENCES DEVISE (NUMERO_DEVISE);

ALTER TABLE IMPUTER ADD 
     CONSTRAINT FK_IMPUTER_REGLEMENT
          FOREIGN KEY (CODE_REGLEMENT)
               REFERENCES REGLEMENT (CODE_REGLEMENT);

ALTER TABLE IMPUTER ADD 
     CONSTRAINT FK_IMPUTER_FACTURE
          FOREIGN KEY (CODE_FACTURE)
               REFERENCES FACTURE (CODE_FACTURE);

ALTER TABLE COMPENSER ADD 
     CONSTRAINT FK_COMPENSER_AVOIR
          FOREIGN KEY (CODE_FACTURE_HERITAGE_FACTURE)
               REFERENCES AVOIR (CODE_FACTURE_HERITAGE_FACTURE);

ALTER TABLE COMPENSER ADD 
     CONSTRAINT FK_COMPENSER_FACTURE
          FOREIGN KEY (CODE_FACTURE)
               REFERENCES FACTURE (CODE_FACTURE);

ALTER TABLE VERROUILLER ADD 
     CONSTRAINT FK_VERROUILLER_UTILISATEUR
          FOREIGN KEY (MATRICULE_UTILISATEUR)
               REFERENCES UTILISATEUR (MATRICULE_UTILISATEUR);

ALTER TABLE VERROUILLER ADD 
     CONSTRAINT FK_VERROUILLER_EXERCICE_COMPTABL
          FOREIGN KEY (NUMERO_EXERCICE)
               REFERENCES EXERCICE_COMPTABLE (NUMERO_EXERCICE);

ALTER TABLE DEDUIRE_ACOMPTE ADD 
     CONSTRAINT FK_DEDUIRE_ACOMPTE_FACTURE
          FOREIGN KEY (CODE_FACTURE)
               REFERENCES FACTURE (CODE_FACTURE);

ALTER TABLE DEDUIRE_ACOMPTE ADD 
     CONSTRAINT FK_DEDUIRE_ACOMPTE_FACTURE_ACOMP
          FOREIGN KEY (CODE_FACTURE_1)
               REFERENCES FACTURE_ACOMPTE (CODE_FACTURE);

ALTER TABLE ACCORDER ADD 
     CONSTRAINT FK_ACCORDER_PERMISSION
          FOREIGN KEY (NUMERO_PERMISSION)
               REFERENCES PERMISSION (NUMERO_PERMISSION);

ALTER TABLE ACCORDER ADD 
     CONSTRAINT FK_ACCORDER_ROLE
          FOREIGN KEY (NUMERO_ROLE)
               REFERENCES ROLE (NUMERO_ROLE);

ALTER TABLE POSSEDER_ROLE ADD 
     CONSTRAINT FK_POSSEDER_ROLE_UTILISATEUR
          FOREIGN KEY (MATRICULE_UTILISATEUR)
               REFERENCES UTILISATEUR (MATRICULE_UTILISATEUR);

ALTER TABLE POSSEDER_ROLE ADD 
     CONSTRAINT FK_POSSEDER_ROLE_ROLE
          FOREIGN KEY (NUMERO_ROLE)
               REFERENCES ROLE (NUMERO_ROLE);


-- -----------------------------------------------------------------------------
--                FIN DE GENERATION
-- -----------------------------------------------------------------------------