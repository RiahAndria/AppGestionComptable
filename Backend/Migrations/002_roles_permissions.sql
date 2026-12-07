BEGIN;

INSERT INTO ROLE (CODE_ROLE, LIBELLE_ROLE, DESCRIPTION_ROLE)
VALUES
    ('ADMIN', 'Administrateur', 'Accès complet à la gestion des comptes et des rôles'),
    ('CHEF_COMPTABLE', 'Chef comptable', 'Gestion comptable et supervision financière'),
    ('COMPTABLE', 'Comptable', 'Gestion comptable et suivi des opérations'),
    ('AGENT_FACTURATION', 'Agent de facturation', 'Gestion des tiers et de la facturation'),
    ('TRESORIER', 'Trésorier', 'Gestion de la trésorerie et des règlements'),
    ('DIRECTION', 'Direction', 'Consultation des indicateurs et états de gestion'),
    ('AUDITEUR', 'Auditeur', 'Consultation des données et du journal d’audit')
ON CONFLICT (CODE_ROLE) DO UPDATE
SET LIBELLE_ROLE = EXCLUDED.LIBELLE_ROLE,
    DESCRIPTION_ROLE = EXCLUDED.DESCRIPTION_ROLE;

WITH features (code, module, label) AS (
    VALUES
        ('DASHBOARD', 'DASHBOARD', 'Tableau de bord'),
        ('STRUCTURE', 'REFERENTIEL', 'Paramètres de la structure'),
        ('USERS_ROLES', 'SECURITE', 'Utilisateurs et rôles'),
        ('AUDIT', 'SECURITE', 'Journal d’audit'),
        ('FISCAL_PERIODS', 'COMPTA', 'Exercices et périodes'),
        ('NUMBERING', 'FACTURATION', 'Séquences de numérotation'),
        ('CURRENCIES', 'REFERENTIEL', 'Devises et taux de change'),
        ('TAXES', 'REFERENTIEL', 'Taxes'),
        ('PAYMENT_METHODS', 'PAIEMENT', 'Modes et conditions de paiement'),
        ('CLIENTS_SUPPLIERS', 'REFERENTIEL', 'Clients et fournisseurs'),
        ('CATALOGUE', 'REFERENTIEL', 'Catalogue articles et services'),
        ('INVOICES', 'FACTURATION', 'Factures'),
        ('CREDIT_NOTES', 'FACTURATION', 'Avoirs et acomptes'),
        ('QUOTES', 'FACTURATION', 'Devis et contrats récurrents'),
        ('TREASURY_ACCOUNTS', 'PAIEMENT', 'Comptes de trésorerie'),
        ('PAYMENTS', 'PAIEMENT', 'Règlements et imputation'),
        ('PAYMENT_INCIDENTS', 'PAIEMENT', 'Incidents de paiement'),
        ('ACCOUNT_PLAN', 'COMPTA', 'Plan comptable'),
        ('JOURNALS', 'COMPTA', 'Journaux comptables'),
        ('ACCOUNTING_ENTRIES', 'COMPTA', 'Écritures comptables'),
        ('RECONCILIATION', 'COMPTA', 'Lettrage des comptes'),
        ('STATEMENTS', 'COMPTA', 'États comptables et éditions légales'),
        ('PROFILE', 'SECURITE', 'Mon profil')
),
actions (code, label) AS (
    VALUES
        ('LECTURE', 'Consulter'),
        ('CREATION', 'Créer'),
        ('MODIFICATION', 'Modifier'),
        ('VALIDATION', 'Valider'),
        ('ANNULATION', 'Annuler ou contre-passer'),
        ('EXPORT', 'Exporter')
)
INSERT INTO PERMISSION (CODE_PERMISSION, MODULE, ACTION, LIBELLE_PERMISSION)
SELECT features.code || '_' || actions.code,
       features.module,
       actions.code,
       actions.label || ' - ' || features.label
FROM features
CROSS JOIN actions
ON CONFLICT (CODE_PERMISSION) DO UPDATE
SET MODULE = EXCLUDED.MODULE,
    ACTION = EXCLUDED.ACTION,
    LIBELLE_PERMISSION = EXCLUDED.LIBELLE_PERMISSION;

WITH role_features (role_code, full_features, read_features) AS (
    VALUES
        ('ADMIN',
         ARRAY[
            'STRUCTURE','USERS_ROLES','FISCAL_PERIODS','NUMBERING','CURRENCIES','TAXES',
            'PAYMENT_METHODS','CLIENTS_SUPPLIERS','CATALOGUE','INVOICES','CREDIT_NOTES',
            'QUOTES','TREASURY_ACCOUNTS','PAYMENTS','PAYMENT_INCIDENTS','ACCOUNT_PLAN',
            'JOURNALS','ACCOUNTING_ENTRIES','RECONCILIATION','STATEMENTS','PROFILE'
         ]::text[],
         ARRAY['DASHBOARD','AUDIT']::text[]),
        ('CHEF_COMPTABLE',
         ARRAY[
            'STRUCTURE','FISCAL_PERIODS','NUMBERING','CURRENCIES','TAXES','PAYMENT_METHODS',
            'CLIENTS_SUPPLIERS','CATALOGUE','INVOICES','CREDIT_NOTES','QUOTES',
            'TREASURY_ACCOUNTS','PAYMENTS','PAYMENT_INCIDENTS','ACCOUNT_PLAN','JOURNALS',
            'ACCOUNTING_ENTRIES','RECONCILIATION','STATEMENTS'
         ]::text[],
         ARRAY['DASHBOARD','AUDIT','PROFILE']::text[]),
        ('COMPTABLE',
         ARRAY[
            'CURRENCIES','TAXES','PAYMENT_METHODS','CLIENTS_SUPPLIERS','CATALOGUE',
            'INVOICES','CREDIT_NOTES','ACCOUNT_PLAN','JOURNALS','ACCOUNTING_ENTRIES',
            'RECONCILIATION','STATEMENTS'
         ]::text[],
         ARRAY[
            'DASHBOARD','FISCAL_PERIODS','QUOTES','TREASURY_ACCOUNTS','PAYMENTS',
            'PAYMENT_INCIDENTS','PROFILE'
         ]::text[]),
        ('AGENT_FACTURATION',
         ARRAY[
            'TAXES','CLIENTS_SUPPLIERS','CATALOGUE','INVOICES','CREDIT_NOTES','QUOTES'
         ]::text[],
         ARRAY[
            'DASHBOARD','CURRENCIES','PAYMENT_METHODS','PAYMENTS','PAYMENT_INCIDENTS','PROFILE'
         ]::text[]),
        ('TRESORIER',
         ARRAY['TAXES','INVOICES','TREASURY_ACCOUNTS','PAYMENTS','PAYMENT_INCIDENTS']::text[],
         ARRAY[
            'DASHBOARD','CURRENCIES','PAYMENT_METHODS','CLIENTS_SUPPLIERS',
            'CREDIT_NOTES','RECONCILIATION','PROFILE'
         ]::text[]),
        ('DIRECTION',
         ARRAY['INVOICES']::text[],
         ARRAY[
            'DASHBOARD','STRUCTURE','FISCAL_PERIODS','CLIENTS_SUPPLIERS','CATALOGUE',
            'CREDIT_NOTES','QUOTES','TREASURY_ACCOUNTS','PAYMENTS','ACCOUNT_PLAN',
            'ACCOUNTING_ENTRIES','STATEMENTS','PROFILE'
         ]::text[]),
        ('AUDITEUR',
         ARRAY['TAXES','INVOICES']::text[],
         ARRAY[
            'DASHBOARD','STRUCTURE','USERS_ROLES','AUDIT','FISCAL_PERIODS','NUMBERING',
            'CURRENCIES','PAYMENT_METHODS','CLIENTS_SUPPLIERS','CATALOGUE','CREDIT_NOTES',
            'QUOTES','TREASURY_ACCOUNTS','PAYMENTS','PAYMENT_INCIDENTS','ACCOUNT_PLAN',
            'JOURNALS','ACCOUNTING_ENTRIES','RECONCILIATION','STATEMENTS','PROFILE'
         ]::text[])
),
granted_features AS (
    SELECT role_code, feature_code, 'FULL' AS access_level
    FROM role_features
    CROSS JOIN LATERAL unnest(full_features) AS feature(feature_code)
    UNION ALL
    SELECT role_code, feature_code, 'READ' AS access_level
    FROM role_features
    CROSS JOIN LATERAL unnest(read_features) AS feature(feature_code)
)
INSERT INTO ACCORDER (NUMERO_ROLE, NUMERO_PERMISSION)
SELECT r.NUMERO_ROLE, p.NUMERO_PERMISSION
FROM granted_features rf
JOIN ROLE r ON r.CODE_ROLE = rf.role_code
JOIN PERMISSION p
  ON left(p.CODE_PERMISSION, length(rf.feature_code) + 1) = rf.feature_code || '_'
WHERE (rf.access_level = 'FULL' OR p.ACTION = 'LECTURE')
  AND NOT (
      rf.role_code = 'COMPTABLE'
      AND rf.feature_code = 'ACCOUNTING_ENTRIES'
      AND p.ACTION = 'ANNULATION'
  )
ON CONFLICT (NUMERO_ROLE, NUMERO_PERMISSION) DO NOTHING;

COMMIT;
