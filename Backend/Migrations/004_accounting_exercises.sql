BEGIN;

ALTER TABLE EXERCICE_COMPTABLE
    DROP CONSTRAINT IF EXISTS CK_EXERCICE_DATES,
    DROP CONSTRAINT IF EXISTS CK_EXERCICE_STATUT;

DROP TRIGGER IF EXISTS trg_periode_controle ON PERIODE_COMPTABLE;

UPDATE EXERCICE_COMPTABLE
SET STATUT_EXERCICE = 'CLOTURE'
WHERE STATUT_EXERCICE = 'EN_CLOTURE';

ALTER TABLE EXERCICE_COMPTABLE
    ADD CONSTRAINT CK_EXERCICE_DATES CHECK (DATE_CLOTURE >= DATE_OUVERTURE),
    ADD CONSTRAINT CK_EXERCICE_STATUT
        CHECK (STATUT_EXERCICE IN ('OUVERT', 'CLOTURE', 'VERROUILLE'));

DO $$
BEGIN
    IF EXISTS (
        SELECT 1
        FROM information_schema.columns
        WHERE table_schema = current_schema()
          AND table_name = 'exercice_comptable'
          AND column_name = 'date_verrouillage'
          AND data_type = 'timestamp without time zone') THEN
        ALTER TABLE EXERCICE_COMPTABLE
            ALTER COLUMN DATE_VERROUILLAGE TYPE timestamptz
            USING DATE_VERROUILLAGE AT TIME ZONE 'UTC';
    END IF;
END;
$$;

ALTER TABLE PERIODE_COMPTABLE
    DROP CONSTRAINT IF EXISTS CK_PERIODE_NUMERO,
    ADD CONSTRAINT CK_PERIODE_NUMERO CHECK (NUMERO_PERIODE > 0);

UPDATE PERIODE_COMPTABLE p
SET STATUT_PERIODE = 'FERMEE'
FROM EXERCICE_COMPTABLE e
WHERE e.NUMERO_EXERCICE = p.NUMERO_EXERCICE
  AND e.STATUT_EXERCICE IN ('CLOTURE', 'VERROUILLE');

CREATE UNIQUE INDEX IF NOT EXISTS UQ_EXERCICE_UNIQUE_OUVERT
    ON EXERCICE_COMPTABLE (STATUT_EXERCICE)
    WHERE STATUT_EXERCICE = 'OUVERT';

CREATE OR REPLACE FUNCTION fn_generer_periodes_exercice(p_exercice int4) RETURNS void AS $$
DECLARE
    v_ouverture date;
    v_cloture date;
    v_debut_mois date;
    v_nombre_periodes int;
    v_numero int;
    v_statut_exercice varchar(10);
BEGIN
    SELECT DATE_OUVERTURE, DATE_CLOTURE, STATUT_EXERCICE
      INTO v_ouverture, v_cloture, v_statut_exercice
      FROM EXERCICE_COMPTABLE
     WHERE NUMERO_EXERCICE = p_exercice;
    IF NOT FOUND THEN
        RAISE EXCEPTION 'Exercice comptable % introuvable', p_exercice;
    END IF;

    v_nombre_periodes :=
        (EXTRACT(YEAR FROM v_cloture)::int - EXTRACT(YEAR FROM v_ouverture)::int) * 12
        + EXTRACT(MONTH FROM v_cloture)::int - EXTRACT(MONTH FROM v_ouverture)::int + 1;
    IF v_nombre_periodes > 32767 THEN
        RAISE EXCEPTION 'La durée de l’exercice dépasse le nombre maximal de périodes';
    END IF;

    v_debut_mois := date_trunc('month', v_ouverture)::date;
    FOR v_numero IN 1..v_nombre_periodes LOOP
        INSERT INTO PERIODE_COMPTABLE
            (NUMERO_EXERCICE, NUMERO_PERIODE, DATE_DEBUT, DATE_FIN, STATUT_PERIODE)
        VALUES (
            p_exercice,
            v_numero,
            GREATEST(v_ouverture, (v_debut_mois + make_interval(months => v_numero - 1))::date),
            LEAST(
                v_cloture,
                (v_debut_mois + make_interval(months => v_numero) - interval '1 day')::date),
            CASE WHEN v_statut_exercice = 'OUVERT' THEN 'OUVERTE' ELSE 'FERMEE' END);
    END LOOP;
END;
$$ LANGUAGE plpgsql;

DO $$
DECLARE
    v_exercice int4;
BEGIN
    FOR v_exercice IN
        SELECT e.NUMERO_EXERCICE
        FROM EXERCICE_COMPTABLE e
        WHERE NOT EXISTS (
            SELECT 1 FROM PERIODE_COMPTABLE p
            WHERE p.NUMERO_EXERCICE = e.NUMERO_EXERCICE)
    LOOP
        PERFORM fn_generer_periodes_exercice(v_exercice);
    END LOOP;
END;
$$;

UPDATE PERIODE_COMPTABLE p
SET STATUT_PERIODE = 'FERMEE'
FROM EXERCICE_COMPTABLE e
WHERE e.NUMERO_EXERCICE = p.NUMERO_EXERCICE
  AND e.STATUT_EXERCICE IN ('CLOTURE', 'VERROUILLE');

CREATE OR REPLACE FUNCTION fn_verifier_periode_ouverte(p_exercice int4, p_date date) RETURNS void AS $$
DECLARE
    v_ex EXERCICE_COMPTABLE%ROWTYPE;
    v_statut varchar(10);
BEGIN
    SELECT * INTO v_ex
      FROM EXERCICE_COMPTABLE
     WHERE NUMERO_EXERCICE = p_exercice
     FOR UPDATE;
    IF NOT FOUND THEN
        RAISE EXCEPTION 'Exercice comptable % introuvable', p_exercice;
    END IF;
    IF v_ex.STATUT_EXERCICE <> 'OUVERT' THEN
        RAISE EXCEPTION 'Exercice % non ouvert : aucune saisie ni modification autorisée', v_ex.CODE_EXERCICE;
    END IF;
    IF p_date < v_ex.DATE_OUVERTURE OR p_date > v_ex.DATE_CLOTURE THEN
        RAISE EXCEPTION 'La date % est hors de l''exercice %', p_date, v_ex.CODE_EXERCICE;
    END IF;

    SELECT STATUT_PERIODE INTO v_statut
      FROM PERIODE_COMPTABLE
     WHERE NUMERO_EXERCICE = p_exercice AND p_date BETWEEN DATE_DEBUT AND DATE_FIN;
    IF NOT FOUND THEN
        RAISE EXCEPTION 'Aucune période comptable ne couvre la date %', p_date;
    END IF;
    IF v_statut <> 'OUVERTE' THEN
        RAISE EXCEPTION 'La période comptable de la date % est fermée', p_date;
    END IF;
END;
$$ LANGUAGE plpgsql;

CREATE OR REPLACE FUNCTION trg_exercice_garde() RETURNS trigger AS $$
DECLARE
    v_ecritures_provisoires bigint;
BEGIN
    IF TG_OP = 'DELETE' THEN
        IF OLD.STATUT_EXERCICE = 'VERROUILLE' THEN
            RAISE EXCEPTION 'Exercice % verrouillé : suppression interdite', OLD.CODE_EXERCICE;
        END IF;
        RETURN OLD;
    END IF;

    IF OLD.STATUT_EXERCICE = 'VERROUILLE' THEN
        RAISE EXCEPTION 'Exercice % verrouillé : modification interdite', OLD.CODE_EXERCICE;
    END IF;
    IF ROW(NEW.CODE_EXERCICE, NEW.DATE_OUVERTURE, NEW.DATE_CLOTURE)
       IS DISTINCT FROM ROW(OLD.CODE_EXERCICE, OLD.DATE_OUVERTURE, OLD.DATE_CLOTURE) THEN
        RAISE EXCEPTION 'Le code et les dates d’un exercice sont immuables après sa création';
    END IF;

    IF NEW.STATUT_EXERCICE IS DISTINCT FROM OLD.STATUT_EXERCICE THEN
        IF OLD.STATUT_EXERCICE = 'OUVERT' AND NEW.STATUT_EXERCICE = 'CLOTURE' THEN
            SELECT COUNT(*) INTO v_ecritures_provisoires
              FROM ECRITURE
             WHERE NUMERO_EXERCICE = OLD.NUMERO_EXERCICE
               AND STATUT_ECRITURE = 'PROVISOIRE';
            IF v_ecritures_provisoires > 0 THEN
                RAISE EXCEPTION 'Impossible de clôturer l’exercice : % écriture(s) provisoire(s) subsistent',
                    v_ecritures_provisoires;
            END IF;

            UPDATE PERIODE_COMPTABLE
               SET STATUT_PERIODE = 'FERMEE'
             WHERE NUMERO_EXERCICE = OLD.NUMERO_EXERCICE
               AND STATUT_PERIODE <> 'FERMEE';
        ELSIF OLD.STATUT_EXERCICE = 'CLOTURE' AND NEW.STATUT_EXERCICE = 'VERROUILLE' THEN
            NULL;
        ELSE
            RAISE EXCEPTION 'Transition de statut d’exercice non autorisée : % vers %',
                OLD.STATUT_EXERCICE, NEW.STATUT_EXERCICE;
        END IF;
    END IF;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE OR REPLACE FUNCTION trg_exercice_apres_insert() RETURNS trigger AS $$
BEGIN
    PERFORM fn_initialiser_sequences(NEW.NUMERO_EXERCICE);
    PERFORM fn_generer_periodes_exercice(NEW.NUMERO_EXERCICE);
    RETURN NULL;
END;
$$ LANGUAGE plpgsql;

CREATE OR REPLACE FUNCTION trg_periode_controle() RETURNS trigger AS $$
DECLARE
    v_ouverture date;
    v_cloture date;
    v_statut_exercice varchar(15);
BEGIN
    IF TG_OP = 'DELETE' THEN
        IF EXISTS (
            SELECT 1 FROM EXERCICE_COMPTABLE
            WHERE NUMERO_EXERCICE = OLD.NUMERO_EXERCICE) THEN
            RAISE EXCEPTION 'Une période ne peut pas être supprimée; modifiez son statut';
        END IF;
        RETURN OLD;
    END IF;

    SELECT DATE_OUVERTURE, DATE_CLOTURE, STATUT_EXERCICE
      INTO v_ouverture, v_cloture, v_statut_exercice
      FROM EXERCICE_COMPTABLE
     WHERE NUMERO_EXERCICE = NEW.NUMERO_EXERCICE
     FOR UPDATE;
    IF NOT FOUND THEN
        RAISE EXCEPTION 'Exercice comptable % introuvable', NEW.NUMERO_EXERCICE;
    END IF;
    IF v_statut_exercice <> 'OUVERT'
       AND NOT (
           TG_OP = 'INSERT'
           AND v_statut_exercice = 'CLOTURE'
           AND NEW.STATUT_PERIODE = 'FERMEE') THEN
        RAISE EXCEPTION 'Les périodes ne sont modifiables que dans un exercice ouvert';
    END IF;
    IF TG_OP = 'UPDATE' AND ROW(
            NEW.NUMERO_EXERCICE, NEW.NUMERO_PERIODE, NEW.DATE_DEBUT, NEW.DATE_FIN)
       IS DISTINCT FROM ROW(
            OLD.NUMERO_EXERCICE, OLD.NUMERO_PERIODE, OLD.DATE_DEBUT, OLD.DATE_FIN) THEN
        RAISE EXCEPTION 'Le numéro et les dates d’une période sont immuables';
    END IF;
    IF NEW.DATE_DEBUT < v_ouverture OR NEW.DATE_FIN > v_cloture THEN
        RAISE EXCEPTION 'La période doit être comprise dans les dates de son exercice';
    END IF;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

DROP TRIGGER IF EXISTS trg_exercice_garde ON EXERCICE_COMPTABLE;
CREATE TRIGGER trg_exercice_garde
    BEFORE UPDATE OR DELETE ON EXERCICE_COMPTABLE
    FOR EACH ROW EXECUTE FUNCTION trg_exercice_garde();

DROP TRIGGER IF EXISTS trg_exercice_apres_insert ON EXERCICE_COMPTABLE;
CREATE TRIGGER trg_exercice_apres_insert
    AFTER INSERT ON EXERCICE_COMPTABLE
    FOR EACH ROW EXECUTE FUNCTION trg_exercice_apres_insert();

DROP TRIGGER IF EXISTS trg_periode_controle ON PERIODE_COMPTABLE;
CREATE TRIGGER trg_periode_controle
    BEFORE INSERT OR UPDATE OR DELETE ON PERIODE_COMPTABLE
    FOR EACH ROW EXECUTE FUNCTION trg_periode_controle();

COMMIT;
