-- Ejecutar como TALLER mediante Run Script (F5) durante una ventana de mantenimiento.
-- Oracle confirma DDL implícitamente. Antes de ejecutar, guarda el DDL original de
-- PKG_AGENDA BODY (DBMS_METADATA.GET_DDL('PACKAGE_BODY','PKG_AGENDA')) en un archivo local.
-- Si falla el CREATE TABLE, conserva el bloqueo del paquete y corrige el diagnóstico
-- antes de repetir. Si falla la restauración del cuerpo, ejecuta el DDL respaldado,
-- revisa USER_ERRORS y confirma estado VALID antes de reabrir recepción.
WHENEVER SQLERROR EXIT SQL.SQLCODE
SET DEFINE OFF
SET SERVEROUTPUT ON
DECLARE
  TYPE textos IS TABLE OF VARCHAR2(32767) INDEX BY PLS_INTEGER;
  esperado textos;
  nombres SYS.ODCIVARCHAR2LIST := SYS.ODCIVARCHAR2LIST('GUARDAR','MODIFICAR','CAMBIAR_ESTADO');
  cuerpo CLOB := 'CREATE OR REPLACE ';
  modificado CLOB;
  bloqueo CONSTANT VARCHAR2(120) := 'LOCK TABLE TALLER.AGENDA IN SHARE ROW EXCLUSIVE MODE;';
  punto CONSTANT VARCHAR2(40) := 'SAVEPOINT SP_AGENDA;';
  fragmento VARCHAR2(32767);
  inicio PLS_INTEGER;
  fin PLS_INTEGER;
  cantidad NUMBER;
  tabla_existe BOOLEAN;
  cambiar_paquete BOOLEAN := FALSE;
  cursor_previo SYS_REFCURSOR;
  error_original VARCHAR2(2048);

  FUNCTION canon(s VARCHAR2) RETURN VARCHAR2 IS
  BEGIN
    RETURN UPPER(REGEXP_REPLACE(s, '[[:space:]]+', ''));
  END;

  PROCEDURE exigir(ok BOOLEAN, detalle VARCHAR2) IS
  BEGIN
    IF ok IS NULL OR NOT ok THEN RAISE_APPLICATION_ERROR(-20271, detalle); END IF;
  END;

  PROCEDURE objeto_valido(nombre VARCHAR2, tipo VARCHAR2) IS
    n NUMBER;
  BEGIN
    SELECT COUNT(*) INTO n FROM USER_OBJECTS WHERE OBJECT_NAME=nombre AND OBJECT_TYPE=tipo AND STATUS='VALID';
    exigir(n=1, nombre || ' (' || tipo || ') debe existir y estar VALID.');
  END;

  PROCEDURE columna(nombre VARCHAR2, tipo VARCHAR2, nul VARCHAR2, ancho NUMBER DEFAULT NULL,
    unidad CHAR DEFAULT NULL, defecto VARCHAR2 DEFAULT NULL) IS
    n NUMBER;
    valor VARCHAR2(4000);
  BEGIN
    SELECT COUNT(*) INTO n FROM USER_TAB_COLUMNS
      WHERE TABLE_NAME='SOLICITUD_AGENDA' AND COLUMN_NAME=nombre AND DATA_TYPE=tipo AND NULLABLE=nul
      AND (ancho IS NULL OR (CHAR_LENGTH=ancho AND CHAR_USED=unidad))
      AND (tipo<>'NUMBER' OR (DATA_PRECISION IS NULL AND DATA_SCALE IS NULL));
    exigir(n=1, 'SOLICITUD_AGENDA.' || nombre || ' tiene una definición incompatible.');
    SELECT DATA_DEFAULT INTO valor FROM USER_TAB_COLUMNS WHERE TABLE_NAME='SOLICITUD_AGENDA' AND COLUMN_NAME=nombre;
    exigir(NVL(canon(valor),'#')=NVL(canon(defecto),'#'), 'Valor por defecto incompatible en SOLICITUD_AGENDA.' || nombre);
  END;

  PROCEDURE clave(tipo CHAR, campo VARCHAR2) IS
    n NUMBER;
  BEGIN
    SELECT COUNT(*) INTO n FROM USER_CONSTRAINTS C JOIN USER_CONS_COLUMNS K ON K.CONSTRAINT_NAME=C.CONSTRAINT_NAME
      WHERE C.TABLE_NAME='SOLICITUD_AGENDA' AND C.CONSTRAINT_TYPE=tipo AND C.STATUS='ENABLED' AND C.VALIDATED='VALIDATED'
        AND C.DEFERRABLE='NOT DEFERRABLE' AND C.DELETE_RULE IS NULL AND K.COLUMN_NAME=campo
        AND (SELECT COUNT(*) FROM USER_CONS_COLUMNS L WHERE L.CONSTRAINT_NAME=C.CONSTRAINT_NAME)=1;
    exigir(n=1, 'Falta la clave ' || tipo || ' compatible en SOLICITUD_AGENDA.' || campo);
  END;

  PROCEDURE regla(nombre VARCHAR2, expresion VARCHAR2) IS
    n NUMBER;
    normalizada VARCHAR2(4000) := canon(expresion);
  BEGIN
    SELECT COUNT(*) INTO n FROM USER_CONSTRAINTS C WHERE C.TABLE_NAME='SOLICITUD_AGENDA' AND C.CONSTRAINT_NAME=nombre
      AND C.CONSTRAINT_TYPE='C' AND C.STATUS='ENABLED' AND C.VALIDATED='VALIDATED'
      AND UPPER(REGEXP_REPLACE(C.SEARCH_CONDITION_VC,'[[:space:]]+',''))=normalizada;
    exigir(n=1, 'Restricción incompatible o ausente: ' || nombre);
  END;

  PROCEDURE verificar_tabla IS
    n NUMBER;
  BEGIN
    SELECT COUNT(*) INTO n FROM USER_TAB_COLUMNS WHERE TABLE_NAME='SOLICITUD_AGENDA';
    exigir(n=11, 'SOLICITUD_AGENDA debe tener las once columnas de esta migración.');
    columna('ID','VARCHAR2','N',32,'B');
    columna('CEDULA','CHAR','N',10,'B');
    columna('PLACA','VARCHAR2','N',6,'C');
    columna('SERVICIO','NUMBER','N');
    columna('FECHA','DATE','N');
    columna('ESTADO','VARCHAR2','N',16,'B','''RECIBIDA''');
    columna('ALTERNATIVA','DATE','Y');
    columna('TECNICO','CHAR','Y',10,'B');
    columna('AGENDA_ID','NUMBER','Y');
    columna('VERSION','NUMBER','N',defecto=>'0');
    columna('AVISO','VARCHAR2','Y',10,'B');
    clave('P','ID');
    clave('U','AGENDA_ID');
    SELECT COUNT(*) INTO n FROM USER_CONSTRAINTS C JOIN USER_CONS_COLUMNS K ON K.CONSTRAINT_NAME=C.CONSTRAINT_NAME
      JOIN USER_CONSTRAINTS P ON P.CONSTRAINT_NAME=C.R_CONSTRAINT_NAME AND C.R_OWNER=USER
      JOIN USER_CONS_COLUMNS L ON L.CONSTRAINT_NAME=P.CONSTRAINT_NAME AND L.POSITION=K.POSITION
      WHERE C.TABLE_NAME='SOLICITUD_AGENDA' AND C.CONSTRAINT_TYPE='R' AND C.STATUS='ENABLED' AND C.VALIDATED='VALIDATED'
      AND C.DEFERRABLE='NOT DEFERRABLE' AND C.DELETE_RULE='NO ACTION' AND K.COLUMN_NAME='CEDULA'
      AND P.TABLE_NAME='CLIENTE' AND L.COLUMN_NAME='CEDULA'
      AND (SELECT COUNT(*) FROM USER_CONS_COLUMNS X WHERE X.CONSTRAINT_NAME=C.CONSTRAINT_NAME)=1;
    exigir(n=1, 'SOLICITUD_AGENDA.CEDULA debe referenciar CLIENTE.CEDULA.');
    regla('SOL_AG_ESTADO',q'~ESTADO IN ('RECIBIDA','PROPUESTA','RECHAZADA','CONFIRMADA','CERRADA')~');
    regla('SOL_AG_AVISO',q'~AVISO IN ('PENDIENTE','ENVIADO','FALLO')~');
    regla('SOL_AG_PROPUESTA',q'~ESTADO <> 'PROPUESTA' OR (ALTERNATIVA IS NOT NULL AND TECNICO IS NOT NULL)~');
    regla('SOL_AG_CITA',q'~(ESTADO = 'CONFIRMADA' AND AGENDA_ID IS NOT NULL) OR (ESTADO <> 'CONFIRMADA' AND AGENDA_ID IS NULL)~');
  END;
BEGIN
  -- Prevalidación de solo lectura. No se ejecuta ningún DDL hasta completar esta fase.
  exigir(USER='TALLER', 'Conéctate como propietario TALLER.');
  objeto_valido('PKG_AGENDA','PACKAGE');
  objeto_valido('PKG_AGENDA','PACKAGE BODY');
  objeto_valido('FN_VALIDAR_DISPONIBILIDAD_EMPLEADO','FUNCTION');
  objeto_valido('SEQ_AGENDAID','SEQUENCE');
  SELECT COUNT(*) INTO cantidad FROM USER_CONSTRAINTS C JOIN USER_CONS_COLUMNS K ON K.CONSTRAINT_NAME=C.CONSTRAINT_NAME
    WHERE C.TABLE_NAME='CLIENTE' AND C.CONSTRAINT_TYPE IN ('P','U') AND C.STATUS='ENABLED'
    AND C.VALIDATED='VALIDATED' AND K.COLUMN_NAME='CEDULA'
    AND (SELECT COUNT(*) FROM USER_CONS_COLUMNS L WHERE L.CONSTRAINT_NAME=C.CONSTRAINT_NAME)=1;
  exigir(cantidad>0,'CLIENTE.CEDULA requiere una clave única habilitada y validada.');
  OPEN cursor_previo FOR SELECT A.AGENDAID,A.FECHA,A.ESTADO,A.VEHICULO_PLACA,A.EMPLEADO_CEDULA,A.ARTICULO_ARTICULOID,
      V.PLACA,V.CLIENTE_CEDULA,C.TELEGRAM_CHAT_ID,E.CEDULA,E.ACTIVO,E.CARGO_CARGOID,G.NOMBRECARGO,
      S.ARTICULOID,S.NOMBRE,S.DURACION,S.TIPO_ARTICULO_ID,T.NOMBRE,P.PRIMER_NOMBRE,P.PRIMER_APELLIDO
    FROM TALLER.AGENDA A,TALLER.VEHICULO V,TALLER.CLIENTE C,TALLER.EMPLEADO E,TALLER.CARGO G,
      TALLER.ARTICULO S,TALLER.TIPO_ARTICULO T,TALLER.PERSONA P WHERE 1=0;
  CLOSE cursor_previo;

  SELECT COUNT(*) INTO cantidad FROM USER_TABLES WHERE TABLE_NAME='SOLICITUD_AGENDA';
  tabla_existe := cantidad=1;
  IF tabla_existe THEN
    verificar_tabla;
  ELSE
    SELECT COUNT(*) INTO cantidad FROM USER_OBJECTS WHERE OBJECT_NAME='SOLICITUD_AGENDA';
    exigir(cantidad=0,'Existe un objeto SOLICITUD_AGENDA que no es la tabla esperada.');
    SELECT COUNT(*) INTO cantidad FROM USER_CONSTRAINTS
      WHERE CONSTRAINT_NAME IN ('SOL_AG_ESTADO','SOL_AG_AVISO','SOL_AG_PROPUESTA','SOL_AG_CITA');
    exigir(cantidad=0,'Los nombres de restricciones SOL_AG_* ya están ocupados.');
  END IF;

  esperado(1) := q'~PROCEDURE GUARDAR(
    p_id IN OUT NUMBER, p_fecha DATE, p_comentario VARCHAR2, p_placa VARCHAR2,
    p_empleado CHAR, p_estado VARCHAR2, p_articulo NUMBER) IS
  BEGIN
    SAVEPOINT SP_AGENDA;
    VALIDAR(NULL, p_fecha, p_placa, p_empleado, p_estado, p_articulo);
    SELECT TALLER.SEQ_AGENDAID.NEXTVAL INTO p_id FROM DUAL;
    INSERT INTO TALLER.AGENDA
      (AGENDAID, FECHA, COMENTARIO, VEHICULO_PLACA, EMPLEADO_CEDULA,
       ESTADO, ARTICULO_ARTICULOID)
    VALUES
      (p_id, p_fecha, p_comentario, p_placa, p_empleado, p_estado, p_articulo);
  EXCEPTION
    WHEN OTHERS THEN
      ROLLBACK TO SP_AGENDA;
      RAISE;
  END;~';
  esperado(2) := q'~PROCEDURE MODIFICAR(
    p_id NUMBER, p_fecha DATE, p_comentario VARCHAR2, p_placa VARCHAR2,
    p_empleado CHAR, p_estado VARCHAR2, p_articulo NUMBER) IS
  BEGIN
    SAVEPOINT SP_AGENDA;
    VALIDAR(p_id, p_fecha, p_placa, p_empleado, p_estado, p_articulo);
    UPDATE TALLER.AGENDA
       SET FECHA               = p_fecha,
           COMENTARIO          = p_comentario,
           VEHICULO_PLACA      = TRIM(p_placa),
           EMPLEADO_CEDULA     = TRIM(p_empleado),
           ESTADO              = p_estado,
           ARTICULO_ARTICULOID = p_articulo
     WHERE AGENDAID = p_id;
    IF SQL%ROWCOUNT = 0 THEN
      RAISE_APPLICATION_ERROR(-20001, 'No existe la cita.');
    END IF;
  EXCEPTION
    WHEN OTHERS THEN
      ROLLBACK TO SP_AGENDA;
      RAISE;
  END;~';
  esperado(3) := q'~PROCEDURE CAMBIAR_ESTADO(p_id NUMBER, p_estado VARCHAR2) IS
    v_total    NUMBER;
    v_fecha    DATE;
    v_placa    VARCHAR2(6);
    v_empleado CHAR(10);
    v_articulo NUMBER;
  BEGIN
    SAVEPOINT SP_AGENDA;
    SELECT COUNT(*) INTO v_total FROM TALLER.AGENDA WHERE AGENDAID = p_id;
    IF v_total = 0 THEN
      RAISE_APPLICATION_ERROR(-20001, 'No existe la cita.');
    END IF;
    SELECT FECHA, VEHICULO_PLACA, EMPLEADO_CEDULA, ARTICULO_ARTICULOID
      INTO v_fecha, v_placa, v_empleado, v_articulo
      FROM TALLER.AGENDA
     WHERE AGENDAID = p_id;
    VALIDAR(p_id, v_fecha, v_placa, v_empleado, p_estado, v_articulo);
    UPDATE TALLER.AGENDA SET ESTADO = p_estado WHERE AGENDAID = p_id;
  EXCEPTION
    WHEN OTHERS THEN
      ROLLBACK TO SP_AGENDA;
      RAISE;
  END;~';

  FOR linea IN (SELECT TEXT FROM USER_SOURCE WHERE NAME='PKG_AGENDA' AND TYPE='PACKAGE BODY' ORDER BY LINE) LOOP
    cuerpo := cuerpo || linea.TEXT;
  END LOOP;
  modificado := cuerpo;
  FOR i IN REVERSE 1..nombres.COUNT LOOP
    exigir(REGEXP_COUNT(cuerpo,'(^|[[:space:]])PROCEDURE[[:space:]]+' || nombres(i) || '[[:space:]]*\(',1,'i')=1,
      'No se identificó un cuerpo único de PKG_AGENDA.' || nombres(i));
    inicio := REGEXP_INSTR(cuerpo,'PROCEDURE[[:space:]]+' || nombres(i) || '[[:space:]]*\(',1,1,0,'i');
    fin := REGEXP_INSTR(cuerpo,'PROCEDURE[[:space:]]+',inicio+1,1,0,'i');
    exigir(fin>inicio AND fin-inicio<8000,'No se pudo delimitar PKG_AGENDA.' || nombres(i));
    fragmento := DBMS_LOB.SUBSTR(cuerpo,fin-inicio,inicio);
    exigir(canon(fragmento)=canon(esperado(i)) OR
      canon(fragmento)=canon(REPLACE(esperado(i),punto,punto || bloqueo)),
      'PKG_AGENDA.' || nombres(i) || ' difiere del cuerpo esperado. Compara USER_SOURCE antes de instalar.');
    IF canon(fragmento)=canon(esperado(i)) THEN
      cambiar_paquete := TRUE;
      modificado := REPLACE(modificado,fragmento,REPLACE(fragmento,punto,punto || CHR(10) || '    ' || bloqueo));
    END IF;
  END LOOP;
  exigir(REGEXP_COUNT(cuerpo,'PROCEDURE[[:space:]]+PRC_GUARDAR[[:space:]]*\([^)]*\)[[:space:]]+IS[[:space:]]+BEGIN[[:space:]]+GUARDAR[[:space:]]*\(',1,'i')=1
    AND REGEXP_COUNT(cuerpo,'PROCEDURE[[:space:]]+PRC_MODIFICAR[[:space:]]*\([^)]*\)[[:space:]]+IS[[:space:]]+BEGIN[[:space:]]+MODIFICAR[[:space:]]*\(',1,'i')=1
    AND REGEXP_COUNT(cuerpo,'PROCEDURE[[:space:]]+PRC_CAMBIAR_ESTADO[[:space:]]*\([^)]*\)[[:space:]]+IS[[:space:]]+BEGIN[[:space:]]+CAMBIAR_ESTADO[[:space:]]*\(',1,'i')=1,
    'Los procedimientos PRC_* no delegan en los cuerpos verificados de PKG_AGENDA.');

  IF cambiar_paquete THEN
    BEGIN
      EXECUTE IMMEDIATE modificado;
      objeto_valido('PKG_AGENDA','PACKAGE BODY');
    EXCEPTION WHEN OTHERS THEN
      error_original := SQLERRM;
      FOR err IN (SELECT LINE, POSITION, TEXT FROM USER_ERRORS WHERE NAME='PKG_AGENDA' AND TYPE='PACKAGE BODY' ORDER BY SEQUENCE) LOOP
        DBMS_OUTPUT.PUT_LINE(err.LINE || ':' || err.POSITION || ' ' || err.TEXT);
      END LOOP;
      BEGIN
        EXECUTE IMMEDIATE cuerpo;
        objeto_valido('PKG_AGENDA','PACKAGE BODY');
      EXCEPTION WHEN OTHERS THEN
        RAISE_APPLICATION_ERROR(-20272,'No se pudo restaurar PKG_AGENDA. Aplica el respaldo antes de reabrir: ' || SQLERRM);
      END;
      RAISE_APPLICATION_ERROR(-20273,'No se instaló el bloqueo. Se restauró PKG_AGENDA: ' || error_original);
    END;
  END IF;

  IF NOT tabla_existe THEN
    EXECUTE IMMEDIATE q'[
    CREATE TABLE TALLER.SOLICITUD_AGENDA (
      ID VARCHAR2(32 BYTE) PRIMARY KEY,
      CEDULA CHAR(10 BYTE) NOT NULL REFERENCES TALLER.CLIENTE(CEDULA),
      PLACA VARCHAR2(6 CHAR) NOT NULL,
      SERVICIO NUMBER NOT NULL,
      FECHA DATE NOT NULL,
      ESTADO VARCHAR2(16 BYTE) DEFAULT 'RECIBIDA' NOT NULL,
      ALTERNATIVA DATE,
      TECNICO CHAR(10 BYTE),
      AGENDA_ID NUMBER UNIQUE,
      VERSION NUMBER DEFAULT 0 NOT NULL,
      AVISO VARCHAR2(10 BYTE),
      CONSTRAINT SOL_AG_ESTADO CHECK (ESTADO IN ('RECIBIDA','PROPUESTA','RECHAZADA','CONFIRMADA','CERRADA')),
      CONSTRAINT SOL_AG_AVISO CHECK (AVISO IN ('PENDIENTE','ENVIADO','FALLO')),
      CONSTRAINT SOL_AG_PROPUESTA CHECK (ESTADO <> 'PROPUESTA' OR (ALTERNATIVA IS NOT NULL AND TECNICO IS NOT NULL)),
      CONSTRAINT SOL_AG_CITA CHECK ((ESTADO = 'CONFIRMADA' AND AGENDA_ID IS NOT NULL) OR
        (ESTADO <> 'CONFIRMADA' AND AGENDA_ID IS NULL))
    )]';
  END IF;
  verificar_tabla;
  objeto_valido('PKG_AGENDA','PACKAGE BODY');
  DBMS_OUTPUT.PUT_LINE('SOLICITUD_AGENDA compatible y PKG_AGENDA válido.');
END;
/
