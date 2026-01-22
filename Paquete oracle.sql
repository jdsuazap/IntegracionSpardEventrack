create or replace PACKAGE BODY PORTAL_FUNCIONARIOS_EEP AS

PROCEDURE prc_obtener_campos_filtro(s_respuesta OUT CLOB)
IS
    TYPE t_filtro IS RECORD (
        ID NUMBER,
        DESCRIPCION VARCHAR2(4000),
        CAMPO VARCHAR2(4000),
        TABLA VARCHAR2(4000)
    );
    v_filtro t_filtro;
    v_temp VARCHAR2(4000);
    v_first BOOLEAN;
    v_cursor SYS_REFCURSOR;

    PROCEDURE append_cursor_data(p_cursor SYS_REFCURSOR, p_nombre VARCHAR2) IS
    BEGIN
        v_first := TRUE;
        DBMS_LOB.WRITEAPPEND(s_respuesta, LENGTH('"' || p_nombre || '":['), '"' || p_nombre || '":[');
        LOOP
            FETCH p_cursor INTO v_filtro;
            EXIT WHEN p_cursor%NOTFOUND;
            IF v_first THEN
                v_first := FALSE;
            ELSE
                DBMS_LOB.WRITEAPPEND(s_respuesta, 1, ',');
            END IF;
            v_temp := '{"ID":' || TO_CHAR(NVL(v_filtro.ID, 0)) ||
                      ',"DESCRIPCION":"' || REPLACE(NVL(v_filtro.DESCRIPCION, 'N/A'), '"', '\"') ||
                      '","CAMPO":"' || REPLACE(NVL(v_filtro.CAMPO, 'N/A'), '"', '\"') ||
                      '","TABLA":"' || REPLACE(NVL(v_filtro.TABLA, 'N/A'), '"', '\"') || '"}';
            DBMS_LOB.WRITEAPPEND(s_respuesta, LENGTH(v_temp), v_temp);
        END LOOP;
        CLOSE p_cursor;
        DBMS_LOB.WRITEAPPEND(s_respuesta, 1, ']');
    END append_cursor_data;

BEGIN
    DBMS_LOB.CREATETEMPORARY(s_respuesta, TRUE);
    DBMS_LOB.OPEN(s_respuesta, DBMS_LOB.LOB_READWRITE);
    DBMS_LOB.WRITEAPPEND(s_respuesta, LENGTH('{"Codigo": 0, "Mensaje": "Operación exitosa", "Datos": {'), '{"Codigo": 0, "Mensaje": "Operación exitosa", "Datos": {');

    OPEN v_cursor FOR SELECT NVL(VALOR_NUMERO, 0), NVL(VALOR_TEXTO, 'N/A'), CAMPO, 'EEP_T_EP_LISTAS_DESPLEGABLES' FROM EEP_T_EP_LISTAS_DESPLEGABLES WHERE CAMPO = 'ID_PARENTEZCO';
    append_cursor_data(v_cursor, 'Parentezco');
    DBMS_LOB.WRITEAPPEND(s_respuesta, 1, ',');

    OPEN v_cursor FOR SELECT NVL(VALOR_NUMERO, 0), NVL(VALOR_TEXTO, 'N/A'), CAMPO, 'EEP_T_EP_LISTAS_DESPLEGABLES' FROM EEP_T_EP_LISTAS_DESPLEGABLES WHERE CAMPO = 'ID_TIPO_IDENTIFICACION';
    append_cursor_data(v_cursor, 'TipoIdentificacion');
    DBMS_LOB.WRITEAPPEND(s_respuesta, 1, ',');
    
    OPEN v_cursor FOR SELECT NVL(VALOR_NUMERO, 0), NVL(VALOR_TEXTO, 'N/A'), CAMPO, 'EEP_T_EP_LISTAS_DESPLEGABLES' FROM EEP_T_EP_LISTAS_DESPLEGABLES WHERE CAMPO = 'ID_ESTADO_CIVIL';
    append_cursor_data(v_cursor, 'EstadoCivil');
    DBMS_LOB.WRITEAPPEND(s_respuesta, 1, ',');
    
    OPEN v_cursor FOR SELECT NVL(VALOR_NUMERO, 0), NVL(VALOR_TEXTO, 'N/A'), CAMPO, 'EEP_T_EP_LISTAS_DESPLEGABLES' FROM EEP_T_EP_LISTAS_DESPLEGABLES WHERE CAMPO = 'ID_TIPO_REGISTRO';
    append_cursor_data(v_cursor, 'TipoRegistro');
    DBMS_LOB.WRITEAPPEND(s_respuesta, 1, ',');
    
    OPEN v_cursor FOR SELECT NVL(VALOR_NUMERO, 0), NVL(VALOR_TEXTO, 'N/A'), CAMPO, 'EEP_T_EP_LISTAS_DESPLEGABLES' FROM EEP_T_EP_LISTAS_DESPLEGABLES WHERE CAMPO = 'ID_GERENCIA';
    append_cursor_data(v_cursor, 'Gerencias');
    DBMS_LOB.WRITEAPPEND(s_respuesta, 1, ',');
    
    OPEN v_cursor FOR SELECT NVL(VALOR_NUMERO, 0), NVL(VALOR_TEXTO, 'N/A'), CAMPO, 'EEP_T_EP_LISTAS_DESPLEGABLES' FROM EEP_T_EP_LISTAS_DESPLEGABLES WHERE CAMPO = 'ID_SEDE';
    append_cursor_data(v_cursor, 'Sedes');
    DBMS_LOB.WRITEAPPEND(s_respuesta, 1, ',');
    
    OPEN v_cursor FOR SELECT NVL(VALOR_NUMERO, 0), NVL(VALOR_TEXTO, 'N/A'), CAMPO, 'EEP_T_EP_LISTAS_DESPLEGABLES' FROM EEP_T_EP_LISTAS_DESPLEGABLES WHERE CAMPO = 'ID_NIVEL_DOTACION';
    append_cursor_data(v_cursor, 'NivelDotacion');
    DBMS_LOB.WRITEAPPEND(s_respuesta, 1, ',');
    
    OPEN v_cursor FOR SELECT NVL(VALOR_NUMERO, 0), NVL(VALOR_TEXTO, 'N/A'), CAMPO, 'EEP_T_EP_LISTAS_DESPLEGABLES' FROM EEP_T_EP_LISTAS_DESPLEGABLES WHERE CAMPO = 'ID_TIPO_NOMINA';
    append_cursor_data(v_cursor, 'TipoNomnina');
    DBMS_LOB.WRITEAPPEND(s_respuesta, 1, ',');
    
    OPEN v_cursor FOR SELECT NVL(VALOR_NUMERO, 0), NVL(VALOR_TEXTO, 'N/A'), CAMPO, 'EEP_T_EP_LISTAS_DESPLEGABLES' FROM EEP_T_EP_LISTAS_DESPLEGABLES WHERE CAMPO = 'ID_TIPO_DOTACION';
    append_cursor_data(v_cursor, 'TipoDotacion');
    DBMS_LOB.WRITEAPPEND(s_respuesta, 1, ',');
    
    OPEN v_cursor FOR SELECT NVL(VALOR_NUMERO, 0), NVL(VALOR_TEXTO, 'N/A'), CAMPO, 'EEP_T_EP_LISTAS_DESPLEGABLES' FROM EEP_T_EP_LISTAS_DESPLEGABLES WHERE CAMPO = 'ID_NIVEL_EDUCATIVO';
    append_cursor_data(v_cursor, 'NivelEducativo');
    DBMS_LOB.WRITEAPPEND(s_respuesta, 1, ',');
    
    OPEN v_cursor FOR SELECT NVL(VALOR_NUMERO, 0), NVL(VALOR_TEXTO, 'N/A'), CAMPO, 'EEP_T_EP_LISTAS_DESPLEGABLES' FROM EEP_T_EP_LISTAS_DESPLEGABLES WHERE CAMPO = 'ID_GENERO';
    append_cursor_data(v_cursor, 'Generos');
    DBMS_LOB.WRITEAPPEND(s_respuesta, 1, ',');
    
    OPEN v_cursor FOR SELECT NVL(VALOR_NUMERO, 0), NVL(VALOR_TEXTO, 'N/A'), CAMPO, 'EEP_T_EP_LISTAS_DESPLEGABLES' FROM EEP_T_EP_LISTAS_DESPLEGABLES WHERE CAMPO = 'TIENE_HIJOS';
    append_cursor_data(v_cursor, 'TieneHijos');
    DBMS_LOB.WRITEAPPEND(s_respuesta, 1, ',');
    
    OPEN v_cursor FOR SELECT NVL(VALOR_NUMERO, 0), NVL(VALOR_TEXTO, 'N/A'), CAMPO, 'EEP_T_EP_LISTAS_DESPLEGABLES' FROM EEP_T_EP_LISTAS_DESPLEGABLES WHERE CAMPO = 'ID_EMPRESA';
    append_cursor_data(v_cursor, 'Empresas');
    DBMS_LOB.WRITEAPPEND(s_respuesta, 1, ',');
    
    OPEN v_cursor FOR SELECT NVL(ID, 0), NVL(NOMBRE, 'N/A'), 'PROFESIÓN', 'EEP_T_EP_PROFESIONES' FROM EEP_T_EP_PROFESIONES;
    append_cursor_data(v_cursor, 'Profesiones');
    DBMS_LOB.WRITEAPPEND(s_respuesta, 1, ',');
    
    OPEN v_cursor FOR SELECT NVL(COD_AREA, 0), NVL(NOMBRE, 'N/A'), 'AREA', 'EEP_T_AREAS' FROM EEP_T_AREAS;
    append_cursor_data(v_cursor, 'Areas');
    DBMS_LOB.WRITEAPPEND(s_respuesta, 1, ',');
    
    OPEN v_cursor FOR SELECT NVL(COD, 0), NVL(DESCRIPCION, 'N/A'), 'ROL', 'EEP_T_ROLES' FROM EEP_T_ROLES;
    append_cursor_data(v_cursor, 'Roles');
    DBMS_LOB.WRITEAPPEND(s_respuesta, 1, ',');
    
    OPEN v_cursor FOR SELECT NVL(ID, 0), NVL(CARGO, 'N/A'), 'CARGO', 'EEP_T_EP_CARGO' FROM EEP_T_EP_CARGO;
    append_cursor_data(v_cursor, 'Cargos');
    
    DBMS_LOB.WRITEAPPEND(s_respuesta, LENGTH('}}'), '}}');
END prc_obtener_campos_filtro;


PROCEDURE prc_obtener_colaboradores(
    e_json CLOB,
    s_respuesta OUT CLOB
)
IS
    v_estado_busqueda VARCHAR2(4000);
    v_ciudad NUMBER;
    v_condicion VARCHAR2(4000);
    v_query VARCHAR2(4000);
    v_temp VARCHAR2(4000);
    v_first BOOLEAN := TRUE;

    -- Variables para almacenar los valores del cursor
    v_id NUMBER;
    v_identificacion VARCHAR2(100);
    v_nombres VARCHAR2(200);
    v_empresa VARCHAR2(200);
    v_gerencia VARCHAR2(200);
    v_telefono VARCHAR2(50);
    v_sede VARCHAR2(200);
    v_correo VARCHAR2(200);
    v_cargo VARCHAR2(200);
    v_estado NUMBER;
    v_estado_proceso VARCHAR2(200);

    TYPE t_cursor IS REF CURSOR;
    cur_colaboradores t_cursor;
BEGIN
    -- Extraer valores del JSON manualmente
    BEGIN
        SELECT REGEXP_SUBSTR(e_json, '"Estados":"([^"]+)"', 1, 1, NULL, 1) INTO v_estado_busqueda FROM DUAL;
        SELECT TO_NUMBER(REGEXP_SUBSTR(e_json, '"Ciudad":([0-9]+)', 1, 1, NULL, 1)) INTO v_ciudad FROM DUAL;
    EXCEPTION
        WHEN OTHERS THEN
            v_ciudad := NULL;
    END;

    -- Agregar comillas a los valores de estado para la consulta
    v_estado_busqueda := '''' || REPLACE(v_estado_busqueda, ',', ''',''') || '''';

    -- Construir condición adicional
    v_condicion := CASE 
        WHEN v_ciudad IS NOT NULL THEN ' AND US.CIUDAD_TRABAJO = ''' || TO_CHAR(v_ciudad) || '''' 
        ELSE '' 
    END;

    -- Construir la consulta dinámica
    v_query := 'SELECT 
            US.ID, 
            US.IDENTIFICACION, 
            US.NOMBRES, 
            EM.EMPRESA, 
            GER.NOMBRE AS GERENCIA, 
            US.TELEFONO_CELULAR, 
            SED.NOMBRE AS SEDE, 
            US.CORREO_CORPORATIVO, 
            CAR.CARGO, 
            US.ESTADO, 
            EST.DESCRIPCION AS ESTADO_PROCESO
        FROM EEP_T_EP_USUARIOS_2 US
        JOIN EEP_T_EMPRESAS EM ON US.ID_EMPRESA = EM.ID
        JOIN EEP_T_GERENCIAS GER ON US.ID_GERENCIA = GER.ID
        JOIN EEP_T_EP_CARGO CAR ON US.ID_CARGO = CAR.ID
        JOIN EEP_T_EP_SEDES SED ON US.ID_SEDE = SED.ID
        JOIN EEP_T_EP_ESTADOS_FLUJO EST ON US.ESTADO = EST.ID
        WHERE US.ESTADO IN (' || v_estado_busqueda || ')' || v_condicion ||
        ' ORDER BY US.ID DESC';
    
    -- Abrir cursor dinámico
    OPEN cur_colaboradores FOR v_query;

    DBMS_LOB.CREATETEMPORARY(s_respuesta, TRUE);
    DBMS_LOB.OPEN(s_respuesta, DBMS_LOB.LOB_READWRITE);

    -- Agregamos la estructura de ResponseDto con Codigo y Mensaje
    DBMS_LOB.WRITEAPPEND(s_respuesta, LENGTH('{"Codigo": 0, "Mensaje": "Operación exitosa", "Datos": {"ListadoColaboradores": ['), '{"Codigo": 0, "Mensaje": "Operación exitosa", "Datos": {"ListadoColaboradores": [');

    LOOP
        FETCH cur_colaboradores INTO 
            v_id, v_identificacion, v_nombres, v_empresa, v_gerencia, v_telefono, 
            v_sede, v_correo, v_cargo, v_estado, v_estado_proceso;
        EXIT WHEN cur_colaboradores%NOTFOUND;

        IF v_first THEN
            v_first := FALSE;
        ELSE
            DBMS_LOB.WRITEAPPEND(s_respuesta, 1, ',');
        END IF;

        v_temp := '{"ID":' || TO_CHAR(v_id) || 
                  ',"IDENTIFICACION":"' || v_identificacion || 
                  '","NOMBRES":"' || v_nombres || 
                  '","EMPRESA":"' || v_empresa || 
                  '","GERENCIA":"' || v_gerencia || 
                  '","TELEFONO_CELULAR":"' || v_telefono || 
                  '","SEDE":"' || v_sede || 
                  '","CORREO_CORPORATIVO":"' || v_correo || 
                  '","CARGO":"' || v_cargo || 
                  '","ESTADO":' || TO_CHAR(v_estado) || 
                  ',"ESTADO_PROCESO":"' || v_estado_proceso || '"}';

        DBMS_LOB.WRITEAPPEND(s_respuesta, LENGTH(v_temp), v_temp);
    END LOOP;

    CLOSE cur_colaboradores;

    DBMS_LOB.WRITEAPPEND(s_respuesta, LENGTH(']}}'), ']}}');
END prc_obtener_colaboradores;

    
PROCEDURE prc_validar_usuario_app (e_json IN CLOB, s_respuesta OUT CLOB) 
IS
    v_usuario_equipo VARCHAR2(200);
    v_rol VARCHAR2(200);
    v_cedula number;
BEGIN
    -- Extraer el valor de "p_usuario_equipo" del JSON, reemplazando doble barra invertida si existe
    BEGIN
        SELECT REGEXP_REPLACE(
                 REGEXP_SUBSTR(e_json, '"p_usuario_equipo"\s*:\s*"([^"]+)"', 1, 1, NULL, 1),
                 '\\\\', '\'
              ) 
        INTO v_usuario_equipo
        FROM DUAL;
    EXCEPTION
        WHEN OTHERS THEN
            v_usuario_equipo := NULL;
    END;
    
    -- Validar si se pudo extraer el usuario del JSON
    IF v_usuario_equipo IS NULL THEN
        s_respuesta := '{"Codigo":1,"Mensaje":"Error procesando JSON","Datos":{ "Rol":null }}';
        RETURN;
    END IF;

    -- Buscar el ROL del usuario basado en la CEDULA obtenida por el EQUIPO
    BEGIN
        SELECT ROL, to_number(IDENTIFICACION)
        INTO v_rol, v_cedula
        FROM EEP_T_EP_USERS
        WHERE IDENTIFICACION = (SELECT CEDULA 
                                FROM EEP_T_USUARIOS 
                                WHERE EQUIPO = v_usuario_equipo)
        AND ROWNUM = 1;
    EXCEPTION
        WHEN NO_DATA_FOUND THEN        
            s_respuesta := '{"Codigo":1,"Mensaje":"Usuario no encontrado","Datos":{ "Rol":null }}';
            RETURN;
        WHEN OTHERS THEN
            s_respuesta := '{"Codigo":1,"Mensaje":"Error en el procedimiento","Datos":{ "Rol":null }}';
            RETURN;
    END;

    -- Construir respuesta con el ROL dentro de "Datos"
    s_respuesta := '{"Codigo":0,"Mensaje":"Operación exitosa","Datos":{"Rol":"' || v_rol || '", "Cedula":"' || v_cedula || '"}}';
END prc_validar_usuario_app;



PROCEDURE prc_datos_login (e_json IN CLOB,s_respuesta OUT CLOB)
IS
    v_cedula           NUMBER;
    v_id               NUMBER;
    v_usuario          VARCHAR2(200);
    v_id_empresa       NUMBER;
    v_rol              VARCHAR2(200);
    v_estado           VARCHAR2(200);
    v_estado_proceso   VARCHAR2(200);
    v_identificacion   NUMBER;
    v_ciudad           NUMBER;
BEGIN
    -- Extraer la cédula del JSON usando REGEXP
    BEGIN
        SELECT TO_NUMBER(REGEXP_SUBSTR(e_json, '"p_cedula"\s*:\s*(\d+)', 1, 1, NULL, 1))
        INTO v_cedula
        FROM DUAL;
    EXCEPTION
        WHEN OTHERS THEN
            s_respuesta := '{"Codigo": 1, "Mensaje": "Error procesando JSON", "Datos": null}';
            RETURN;
    END;

    -- Validar si se pudo obtener la cédula
    IF v_cedula IS NULL THEN
        s_respuesta := '{"Codigo": 1, "Mensaje": "Cédula no proporcionada", "Datos": null}';
        RETURN;
    END IF;

    -- Intentamos obtener los datos del usuario
    BEGIN
        SELECT ID, USUARIO, ID_EMPRESA, ROL, ESTADO, ESTADO_PROCESO, IDENTIFICACION, CIUDAD
        INTO v_id, v_usuario, v_id_empresa, v_rol, v_estado, v_estado_proceso, v_identificacion, v_ciudad
        FROM EEP_T_EP_USERS
        WHERE IDENTIFICACION = v_cedula
        AND ROWNUM = 1;

    EXCEPTION
        WHEN NO_DATA_FOUND THEN
            s_respuesta := '{"Codigo": 1, "Mensaje": "Usuario no encontrado", "Datos": null}';
            RETURN;
        WHEN OTHERS THEN
            s_respuesta := '{"Codigo": 1, "Mensaje": "Error en el procedimiento", "Datos": null}';
            RETURN;
    END;

    -- Convertimos los datos en formato JSON
    s_respuesta := '{"Codigo": 0, "Mensaje": "Operación exitosa", "Datos": {' ||
                   '"Id": "' || v_id || '",' ||
                   '"Usuario": "' || v_usuario || '",' ||
                   '"Id_empresa": "' || v_id_empresa || '",' ||
                   '"Rol": "' || v_rol || '",' ||
                   '"Estado": "' || v_estado || '",' ||
                   '"Estado_Proceso": "' || v_estado_proceso || '",' ||
                   '"Identificacion": "' || v_identificacion || '",' ||
                   '"Ciudad": "' || v_ciudad || '"}}';
EXCEPTION
    WHEN OTHERS THEN
        s_respuesta := '{"Codigo": 1, "Mensaje": "Error inesperado", "Datos": null}';
END prc_datos_login;


PROCEDURE prc_filtrar_colaboradores(
        e_json IN CLOB,
        s_respuesta OUT CLOB
    ) AS
        v_sql       CLOB;
        v_response  CLOB;
        v_filtros   VARCHAR2(4000);
    BEGIN
        -- Inicializar el filtro con una condición siempre verdadera
        v_filtros := ' WHERE 1 = 1 ';

        -- Aplicar filtros desde JSON
        IF INSTR(e_json, '"empresa":') > 0 THEN
            v_filtros := v_filtros || ' AND U.ID_EMPRESA = ' || REGEXP_SUBSTR(e_json, '"empresa"\s*:\s*"(\d+)"', 1, 1, NULL, 1);
        END IF;
        IF INSTR(e_json, '"cargo":') > 0 THEN
            v_filtros := v_filtros || ' AND U.ID_CARGO = ' || REGEXP_SUBSTR(e_json, '"cargo"\s*:\s*"(\d+)"', 1, 1, NULL, 1);
        END IF;
        IF INSTR(e_json, '"gerencia":') > 0 THEN
            v_filtros := v_filtros || ' AND U.ID_GERENCIA = ' || REGEXP_SUBSTR(e_json, '"gerencia"\s*:\s*"(\d+)"', 1, 1, NULL, 1);
        END IF;
        IF INSTR(e_json, '"sede":') > 0 THEN
            v_filtros := v_filtros || ' AND U.ID_SEDE = ' || REGEXP_SUBSTR(e_json, '"sede"\s*:\s*"(\d+)"', 1, 1, NULL, 1);
        END IF;
        IF INSTR(e_json, '"genero":') > 0 THEN
            v_filtros := v_filtros || ' AND U.GENERO = ''' || REGEXP_SUBSTR(e_json, '"genero"\s*:\s*"(\d+)"', 1, 1, NULL, 1) || '''';
        END IF;
        IF INSTR(e_json, '"estado":') > 0 THEN
            v_filtros := v_filtros || ' AND U.ESTADO = ''' || REGEXP_SUBSTR(e_json, '"estado"\s*:\s*"(\w+)"', 1, 1, NULL, 1) || '''';
        END IF;
        IF INSTR(e_json, '"mesCumple":') > 0 THEN
            v_filtros := v_filtros || ' AND U.MES_NACIMIENTO = ' || REGEXP_SUBSTR(e_json, '"mesCumple"\s*:\s*"(\d+)"', 1, 1, NULL, 1);
        END IF;

        -- Construcción de la consulta SQL
       v_sql := 'SELECT ''{"Datos":{"ListadoColaboradores":['' || 
                    NVL(LISTAGG(
                        ''{"ID":"'' || u.ID || 
                        ''","IDENTIFICACION":"'' || u.IDENTIFICACION || 
                        ''","NOMBRES":"'' || u.NOMBRES || 
                        ''","APELLIDOS":"'' || u.APELLIDOS || 
                        ''","EMPRESA":"'' || e.EMPRESA || 
                        ''","GERENCIA":"'' || g.NOMBRE || 
                        ''","TELEFONO_CELULAR":"'' || u.TELEFONO_CELULAR || 
                        ''","CORREO_CORPORATIVO":"'' || u.CORREO_CORPORATIVO || 
                        ''","CARGO":"'' || c.CARGO || 
                        ''","ESTADO":"'' || u.ESTADO || 
                        ''","SEDE":"'' || s.NOMBRE || ''"}'', '','') 
                        WITHIN GROUP (ORDER BY u.ID), ''[]'') || 
                '']},"Codigo":0,"Mensaje":"Consulta exitosa","TotalRecords":'' || COUNT(*) || ''}'' 
                FROM EEP_T_EP_USUARIOS_2 u
                JOIN EEP_T_EMPRESAS e ON u.ID_EMPRESA = e.ID
                JOIN EEP_T_GERENCIAS g ON u.ID_GERENCIA = g.ID
                JOIN EEP_T_EP_CARGO c ON u.ID_CARGO = c.ID
                JOIN EEP_T_EP_SEDES s ON u.ID_SEDE = s.ID ' || v_filtros;
                
        -- Ejecutar la consulta dinámica
        EXECUTE IMMEDIATE v_sql INTO v_response;


        -- Manejar caso de no resultados
        IF v_response IS NULL THEN
            v_response := '{"ListadoColaboradores":[],"Codigo":1,"Mensaje":"No se encontraron resultados","TotalRecords":0}';
        END IF;

        -- Asignar la salida
        s_respuesta := v_response;

    EXCEPTION
        WHEN OTHERS THEN
            s_respuesta := '{"Codigo":1,"Mensaje":"Error: ' || SQLERRM || '","TotalRecords":0}';
    END prc_filtrar_colaboradores;

PROCEDURE prg_REGISTRAR_COLABORADOR (
    e_json IN CLOB,
    s_respuesta OUT CLOB
) AS
    -- Variables de colaborador
    v_ID NUMBER;
    v_IDENTIFICACION VARCHAR2(50);
    v_TIPO_IDENTIFICACION VARCHAR2(50);
    v_NOMBRES VARCHAR2(50);
    v_APELLIDOS VARCHAR2(50);
    v_GENERO VARCHAR2(1);
    v_RH VARCHAR2(3);
    v_FECHA_NACIMIENTO DATE;
    v_ID_NIVEL_EDUCATIVO NUMBER;
    v_ID_PROFESION VARCHAR2(50);
    v_ENTIDAD_PREGRADO VARCHAR2(50);
    v_ID_POSTGRADO VARCHAR2(50);
    v_TELEFONO_CELULAR VARCHAR2(11);
    v_CIUDAD_RESIDENCIA VARCHAR2(50);
    v_DIRECCION_RESIDENCIA VARCHAR2(100);
    v_TIENE_HIJOS VARCHAR2(1);
    v_ID_ESTADO_CIVIL NUMBER;
    v_NOMBRE_CONTACTO VARCHAR2(100);
    v_TELEFONO_CONTACTO VARCHAR2(11);
    v_FECHA_INGRESO DATE;
    v_ID_EMPRESA NUMBER;
    v_CIUDAD_TRABAJO VARCHAR2(50);
    v_ID_SEDE NUMBER;
    v_ID_GERENCIA NUMBER;
    v_ID_AREA NUMBER;
    v_ID_CARGO NUMBER;
    v_ID_TIPO_NOMINA NUMBER;
    v_ID_ROL NUMBER;
    v_ID_TIPO_DOTACION NUMBER;
    v_ID_NIVEL_DOTACION NUMBER;
    v_ENTIDAD_POSTGRADO VARCHAR2(50);
    v_CORREO_PERSONAL VARCHAR2(50);
    v_CORREO_CORPORATIVO VARCHAR2(50);
    v_FECHA_ACTUALIZACION DATE;
    v_ESTADO CHAR(1);
    v_ID_TIPO_REGISTRO NUMBER;
    v_ARL VARCHAR2(50);
    v_ANIO_NACIMIENTO NUMBER;
    v_DIA_NACIMIENTO NUMBER;
    v_MES_NACIMIENTO VARCHAR2(50);
    v_ANIO_INGRESO NUMBER;

    v_EXISTE NUMBER;
    v_NEW_ID NUMBER;
    v_MENSAJE CLOB;

    -- Variables para hijos
    v_JSON_HIJOS CLOB;
    v_HIJO_JSON CLOB;
    v_POS NUMBER := 1;
    v_END NUMBER;
    v_JSON_OBJ CLOB;
    v_HIJO_NOMBRE VARCHAR2(50);
    v_HIJO_EDAD VARCHAR2(2);
    v_HIJO_FECHA_NAC DATE;
    v_HIJO_GENERO VARCHAR2(10);
    v_HIJO_RH VARCHAR2(3);
    v_HIJO_ANIO VARCHAR2(4);
    v_HIJO_MES VARCHAR2(15);
    v_HIJO_DIA VARCHAR2(3);
    v_HIJO_ID_PARENTESCO NUMBER;
    v_HIJO_DOCUMENTO VARCHAR2(500);
    v_HIJO_TIPO_DOC VARCHAR2(10);

    FUNCTION EXTRACT_JSON_VALUE(p_json CLOB, p_key VARCHAR2) RETURN VARCHAR2 IS
        v_start NUMBER;
        v_end NUMBER;
        v_value VARCHAR2(4000);
    BEGIN
        v_start := INSTR(p_json, '"' || p_key || '":');
        IF v_start > 0 THEN
            v_start := v_start + LENGTH(p_key) + 3;
            IF SUBSTR(p_json, v_start, 1) = '"' THEN
                v_start := v_start + 1;
                v_end := INSTR(p_json, '"', v_start);
                v_value := SUBSTR(p_json, v_start, v_end - v_start);
            ELSE
                v_end := INSTR(p_json || ',', ',', v_start);
                v_value := TRIM(SUBSTR(p_json, v_start, v_end - v_start));
            END IF;
            RETURN v_value;
        END IF;
        RETURN NULL;
    END;

BEGIN    
    DBMS_LOB.CREATETEMPORARY(v_MENSAJE, TRUE);    
    
    -- Extraer datos principales
    v_IDENTIFICACION := EXTRACT_JSON_VALUE(e_json, 'IDENTIFICACION');
    v_TIPO_IDENTIFICACION := EXTRACT_JSON_VALUE(e_json, 'TIPO_IDENTIFICACION');
    v_NOMBRES := EXTRACT_JSON_VALUE(e_json, 'NOMBRES');
    v_APELLIDOS := EXTRACT_JSON_VALUE(e_json, 'APELLIDOS');
    v_GENERO := EXTRACT_JSON_VALUE(e_json, 'GENERO');
    v_RH := EXTRACT_JSON_VALUE(e_json, 'RH');
    v_FECHA_NACIMIENTO := TO_DATE(SUBSTR(EXTRACT_JSON_VALUE(e_json, 'FECHA_NACIMIENTO'), 1, 10), 'YYYY-MM-DD');
    v_ID_NIVEL_EDUCATIVO := TO_NUMBER(EXTRACT_JSON_VALUE(e_json, 'ID_NIVEL_EDUCATIVO'));
    v_ID_PROFESION := EXTRACT_JSON_VALUE(e_json, 'ID_PROFESION');
    v_ENTIDAD_PREGRADO := EXTRACT_JSON_VALUE(e_json, 'ENTIDAD_PREGRADO');
    v_ID_POSTGRADO := EXTRACT_JSON_VALUE(e_json, 'ID_POSTGRADO');
    v_TELEFONO_CELULAR := EXTRACT_JSON_VALUE(e_json, 'TELEFONO_CELULAR');
    v_CIUDAD_RESIDENCIA := EXTRACT_JSON_VALUE(e_json, 'CIUDAD_RESIDENCIA');
    v_DIRECCION_RESIDENCIA := EXTRACT_JSON_VALUE(e_json, 'DIRECCION_RESIDENCIA');
    v_TIENE_HIJOS := EXTRACT_JSON_VALUE(e_json, 'TIENE_HIJOS');
    v_ID_ESTADO_CIVIL := TO_NUMBER(EXTRACT_JSON_VALUE(e_json, 'ID_ESTADO_CIVIL'));
    v_NOMBRE_CONTACTO := EXTRACT_JSON_VALUE(e_json, 'NOMBRE_CONTACTO');
    v_TELEFONO_CONTACTO := EXTRACT_JSON_VALUE(e_json, 'TELEFONO_CONTACTO');
    v_FECHA_INGRESO := TO_DATE(SUBSTR(EXTRACT_JSON_VALUE(e_json, 'FECHA_INGRESO'), 1, 10), 'YYYY-MM-DD');
    v_ID_EMPRESA := TO_NUMBER(EXTRACT_JSON_VALUE(e_json, 'ID_EMPRESA'));
    v_CIUDAD_TRABAJO := EXTRACT_JSON_VALUE(e_json, 'CIUDAD_TRABAJO');
    v_ID_SEDE := TO_NUMBER(EXTRACT_JSON_VALUE(e_json, 'ID_SEDE'));
    v_ID_GERENCIA := TO_NUMBER(EXTRACT_JSON_VALUE(e_json, 'ID_GERENCIA'));
    v_ID_AREA := TO_NUMBER(EXTRACT_JSON_VALUE(e_json, 'ID_AREA'));
    v_ID_CARGO := TO_NUMBER(EXTRACT_JSON_VALUE(e_json, 'ID_CARGO'));
    v_ID_TIPO_NOMINA := TO_NUMBER(EXTRACT_JSON_VALUE(e_json, 'ID_TIPO_NOMINA'));
    v_ID_ROL := TO_NUMBER(EXTRACT_JSON_VALUE(e_json, 'ID_ROL'));
    v_ID_TIPO_DOTACION := TO_NUMBER(EXTRACT_JSON_VALUE(e_json, 'ID_TIPO_DOTACION'));
    v_ID_NIVEL_DOTACION := TO_NUMBER(EXTRACT_JSON_VALUE(e_json, 'ID_NIVEL_DOTACION'));
    v_ENTIDAD_POSTGRADO := EXTRACT_JSON_VALUE(e_json, 'ENTIDAD_POSTGRADO');
    v_CORREO_PERSONAL := EXTRACT_JSON_VALUE(e_json, 'CORREO_PERSONAL');
    v_CORREO_CORPORATIVO := EXTRACT_JSON_VALUE(e_json, 'CORREO_CORPORATIVO');   
    v_FECHA_ACTUALIZACION := TO_DATE(SUBSTR(EXTRACT_JSON_VALUE(e_json, 'FECHA_ACTUALIZACION'), 1, 10), 'YYYY-MM-DD');
    v_ESTADO := SUBSTR(EXTRACT_JSON_VALUE(e_json, 'ESTADO'), 1, 1);
    v_ID_TIPO_REGISTRO := TO_NUMBER(EXTRACT_JSON_VALUE(e_json, 'ID_TIPO_REGISTRO'));
    v_ARL := EXTRACT_JSON_VALUE(e_json, 'ARL');
    
    v_ANIO_NACIMIENTO := TO_NUMBER(TO_CHAR(v_FECHA_NACIMIENTO, 'YYYY'));
    v_DIA_NACIMIENTO := TO_NUMBER(TO_CHAR(v_FECHA_NACIMIENTO, 'DD'));
    v_MES_NACIMIENTO := TO_CHAR(v_FECHA_NACIMIENTO, 'MM');    
    v_ANIO_INGRESO := TO_NUMBER(TO_CHAR(v_FECHA_INGRESO, 'YYYY'));

    -- Verificar si ya existe
    SELECT COUNT(*) INTO v_EXISTE FROM EEP_T_EP_USUARIOS_2 WHERE IDENTIFICACION = v_IDENTIFICACION;
    IF v_EXISTE > 0 THEN
        v_MENSAJE := '{"Codigo":1,"Mensaje":"El colaborador ya existe","Datos":null}';
    ELSE
        -- Insertar colaborador
        INSERT INTO EEP_T_EP_USUARIOS_2 (
            TIPO_IDENTIFICACION, IDENTIFICACION, NOMBRES, APELLIDOS, GENERO, RH, FECHA_NACIMIENTO,
            ID_NIVEL_EDUCATIVO, ID_PROFESION, ENTIDAD_PREGRADO, ID_POSTGRADO, TELEFONO_CELULAR,
            CIUDAD_RESIDENCIA, DIRECCION_RESIDENCIA, TIENE_HIJOS, ID_ESTADO_CIVIL, NOMBRE_CONTACTO,
            TELEFONO_CONTACTO, FECHA_INGRESO, ID_EMPRESA, CIUDAD_TRABAJO, ID_SEDE, ID_GERENCIA,
            ID_AREA, ID_CARGO, ID_TIPO_NOMINA, ID_ROL, ID_TIPO_DOTACION, ID_NIVEL_DOTACION,
            ENTIDAD_POSTGRADO, CORREO_PERSONAL, FECHA_ACTUALIZACION, ESTADO, ID_TIPO_REGISTRO, ARL,
            ANIO_NACIMIENTO, DIA_NACIMIENTO, MES_NACIMIENTO, ANIO_INGRESO
        ) VALUES (
            v_TIPO_IDENTIFICACION, v_IDENTIFICACION, v_NOMBRES, v_APELLIDOS, v_GENERO, v_RH, v_FECHA_NACIMIENTO,
            v_ID_NIVEL_EDUCATIVO, v_ID_PROFESION, v_ENTIDAD_PREGRADO, v_ID_POSTGRADO, v_TELEFONO_CELULAR,
            v_CIUDAD_RESIDENCIA, v_DIRECCION_RESIDENCIA, v_TIENE_HIJOS, v_ID_ESTADO_CIVIL, v_NOMBRE_CONTACTO,
            v_TELEFONO_CONTACTO, v_FECHA_INGRESO, v_ID_EMPRESA, v_CIUDAD_TRABAJO, v_ID_SEDE, v_ID_GERENCIA,
            v_ID_AREA, v_ID_CARGO, v_ID_TIPO_NOMINA, v_ID_ROL, v_ID_TIPO_DOTACION, v_ID_NIVEL_DOTACION,
            v_ENTIDAD_POSTGRADO, v_CORREO_PERSONAL, v_FECHA_ACTUALIZACION, v_ESTADO, v_ID_TIPO_REGISTRO, v_ARL,
            v_ANIO_NACIMIENTO, v_DIA_NACIMIENTO, v_MES_NACIMIENTO, v_ANIO_INGRESO
        ) RETURNING ID INTO v_NEW_ID;

        -- Procesar hijos si existen
        v_JSON_HIJOS := SUBSTR(e_json, INSTR(e_json, '"HIJOS_COLABORADOR"'));

        WHILE v_POS > 0 LOOP
            v_POS := INSTR(v_JSON_HIJOS, '{', v_POS);
            v_END := INSTR(v_JSON_HIJOS, '}', v_POS);
            EXIT WHEN v_POS = 0 OR v_END = 0;

            v_JSON_OBJ := SUBSTR(v_JSON_HIJOS, v_POS, v_END - v_POS + 1);
            v_HIJO_NOMBRE := EXTRACT_JSON_VALUE(v_JSON_OBJ, 'NOMBRE_COMPLETO');
            v_HIJO_EDAD := EXTRACT_JSON_VALUE(v_JSON_OBJ, 'EDAD');
            v_HIJO_FECHA_NAC := TO_DATE(SUBSTR(EXTRACT_JSON_VALUE(v_JSON_OBJ, 'FECHA_NACIMIENTO'), 1, 10), 'YYYY-MM-DD');
            v_HIJO_GENERO := EXTRACT_JSON_VALUE(v_JSON_OBJ, 'GENERO');
            v_HIJO_RH := EXTRACT_JSON_VALUE(v_JSON_OBJ, 'RH');            
            v_HIJO_ANIO := TO_CHAR(v_HIJO_FECHA_NAC, 'YYYY');
            v_HIJO_MES  := TO_CHAR(v_HIJO_FECHA_NAC, 'MM');
            v_HIJO_DIA  := TO_CHAR(v_HIJO_FECHA_NAC, 'DD');
            v_HIJO_ID_PARENTESCO := TO_NUMBER(EXTRACT_JSON_VALUE(v_JSON_OBJ, 'ID_PARENTESCO'));
            v_HIJO_DOCUMENTO := EXTRACT_JSON_VALUE(v_JSON_OBJ, 'DOCUMENTO');            
            v_HIJO_TIPO_DOC := EXTRACT_JSON_VALUE(v_JSON_OBJ, 'ID_TP_DOCUMENTO');
            
            INSERT INTO EEP_T_EP_HIJOS_EMPLEADOS (
                ID_COLABORADOR, NOMBRE_COMPLETO, EDAD, FECHA_NACIMIENTO, GENERO, RH,
                ANO_NACIMIENTO, MES_NACIMIENTO, DIA_NACIMIENTO, ID_PARENTESCO,
                DOCUMENTO, ID_TP_DOCUMENTO
            ) VALUES (
                v_NEW_ID, v_HIJO_NOMBRE, v_HIJO_EDAD, v_HIJO_FECHA_NAC, v_HIJO_GENERO, v_HIJO_RH,
                v_HIJO_ANIO, v_HIJO_MES, v_HIJO_DIA, v_HIJO_ID_PARENTESCO,
                v_HIJO_DOCUMENTO, v_HIJO_TIPO_DOC
            );
            v_POS := v_END + 1;
        END LOOP;

        v_MENSAJE := '{"Codigo":0,"Mensaje":"Colaborador registrado","Datos":{"ID":' || v_NEW_ID || '}}';           
    END IF;

    DBMS_LOB.CREATETEMPORARY(s_respuesta, TRUE);
    DBMS_LOB.WRITEAPPEND(s_respuesta, LENGTH(v_MENSAJE), v_MENSAJE);
EXCEPTION
    WHEN OTHERS THEN
        v_MENSAJE := '{"Codigo":1,"Mensaje":"Error: ' || SQLERRM || '","Datos":null}';
        DBMS_LOB.CREATETEMPORARY(s_respuesta, TRUE);
        DBMS_LOB.WRITEAPPEND(s_respuesta, LENGTH(v_MENSAJE), v_MENSAJE);
END prg_REGISTRAR_COLABORADOR;



PROCEDURE prf_nombres_colaboradores(s_respuesta OUT CLOB) IS
    v_query VARCHAR2(4000);
    v_temp VARCHAR2(4000);
    v_first BOOLEAN := TRUE;

    -- Variables para almacenar los valores del cursor
    v_nombres VARCHAR2(200);
    
    TYPE t_cursor IS REF CURSOR;
    cur_colaboradores t_cursor;
BEGIN

    v_query := 'SELECT 
                    US.NOMBRES || '' '' || US.APELLIDOS
                FROM EEP_T_EP_USUARIOS_2 US     
                WHERE US.ESTADO < 8 ORDER BY US.ID DESC';

    -- Abrir cursor dinámico
    OPEN cur_colaboradores FOR v_query;

    DBMS_LOB.CREATETEMPORARY(s_respuesta, TRUE);
    DBMS_LOB.OPEN(s_respuesta, DBMS_LOB.LOB_READWRITE);

    -- Agregamos la estructura de ResponseDto con Codigo y Mensaje
    DBMS_LOB.WRITEAPPEND(s_respuesta, LENGTH('{"Codigo": 0, "Mensaje": "Operación exitosa", "Datos": {"Nombres_Colaboradores": ['), '{"Codigo": 0, "Mensaje": "Operación exitosa", "Datos": {"Nombres_Colaboradores": [');

    LOOP
        FETCH cur_colaboradores INTO 
           v_nombres;
        EXIT WHEN cur_colaboradores%NOTFOUND;

        IF v_first THEN
            v_first := FALSE;
        ELSE
            DBMS_LOB.WRITEAPPEND(s_respuesta, 1, ',');
        END IF;

        v_temp := '{"NOMBRES":"' || v_nombres || '"}';

        DBMS_LOB.WRITEAPPEND(s_respuesta, LENGTH(v_temp), v_temp);
    END LOOP;

    CLOSE cur_colaboradores;

    DBMS_LOB.WRITEAPPEND(s_respuesta, LENGTH(']}}'), ']}}');
END prf_nombres_colaboradores;

PROCEDURE prf_consultar_info_colaborador(
    e_json IN CLOB,
    s_respuesta OUT CLOB
) AS
    v_nombre VARCHAR2(200);
    v_cedula NUMBER;
    v_guia VARCHAR2(50);

    v_id NUMBER;
    v_identificacion VARCHAR2(50);
    v_apellidos VARCHAR2(200);
    v_nombres VARCHAR2(200);
    v_empresa VARCHAR2(200);
    v_gerencia VARCHAR2(200);
    v_telefono VARCHAR2(50);
    v_sede VARCHAR2(200);
    v_correo VARCHAR2(200);
    v_cargo VARCHAR2(200);
    v_estado VARCHAR2(10);

    v_sql VARCHAR2(1000);
    v_param VARCHAR2(200);

BEGIN
    -- Inicializar salida JSON
    DBMS_LOB.CREATETEMPORARY(s_respuesta, TRUE);

    -- Extraer valores desde el JSON de entrada
    v_nombre := REGEXP_SUBSTR(e_json, '"nombre"\s*:\s*"([^"]*)"', 1, 1, NULL, 1);
    v_cedula := TO_NUMBER(REGEXP_SUBSTR(e_json, '"cedula"\s*:\s*([0-9]+)', 1, 1, NULL, 1));
    v_guia := REGEXP_SUBSTR(e_json, '"guia"\s*:\s*"([^"]*)"', 1, 1, NULL, 1);

    -- Definir la consulta base
    v_sql := 'SELECT us.ID, us.IDENTIFICACION, us.NOMBRES, us.APELLIDOS, em.VALOR_TEXTO AS EMPRESA, 
                     ger.VALOR_TEXTO AS GERENCIA, us.TELEFONO_CELULAR, sed.VALOR_TEXTO AS SEDE, 
                     us.CORREO_CORPORATIVO, car.CARGO, us.ESTADO 
              FROM EEP_T_EP_USUARIOS_2 us
              JOIN EEP_T_EP_LISTAS_DESPLEGABLES em ON us.ID_EMPRESA = em.VALOR_NUMERO
              JOIN EEP_T_EP_CARGO car ON us.ID_CARGO = car.ID
              JOIN EEP_T_EP_LISTAS_DESPLEGABLES ger ON us.ID_GERENCIA = ger.VALOR_NUMERO
              JOIN EEP_T_EP_LISTAS_DESPLEGABLES sed ON us.ID_SEDE = sed.VALOR_NUMERO
              WHERE em.CAMPO = ''ID_EMPRESA'' 
                AND ger.CAMPO = ''ID_GERENCIA'' 
                AND sed.CAMPO = ''ID_SEDE'' 
                AND us.ESTADO != ''8'' ';

    -- Agregar la condición de búsqueda dinámica
    IF v_guia = 'cedula' THEN
        v_sql := v_sql || ' AND us.IDENTIFICACION = :1';
        v_param := TO_CHAR(v_cedula);
    ELSIF v_guia = 'nombre' THEN
       v_sql := v_sql || ' AND UPPER(us.NOMBRES || '' '' || us.APELLIDOS) LIKE :1';
       v_param := '%' || UPPER(v_nombre) || '%';
    END IF;

    -- Ejecutar la consulta de manera segura
    BEGIN
        EXECUTE IMMEDIATE v_sql 
            INTO v_id, v_identificacion, v_nombres, v_apellidos, v_empresa, v_gerencia, 
                 v_telefono, v_sede, v_correo, v_cargo, v_estado
            USING v_param;

        -- Construir la respuesta JSON con estructura ResponseDto
        s_respuesta := '{"Codigo": 200, "Mensaje": "Consulta exitosa", "TotalRecords": 1, "Datos": {'
                    || '"ID":' || v_id
                    || ',"IDENTIFICACION":"' || v_identificacion || '"'
                    || ',"NOMBRES":"' || v_nombres || '"'
                    || ',"APELLIDOS":"' || v_apellidos || '"'
                    || ',"EMPRESA":"' || v_empresa || '"'
                    || ',"GERENCIA":"' || v_gerencia || '"'
                    || ',"TELEFONO_CELULAR":"' || v_telefono || '"'
                    || ',"SEDE":"' || v_sede || '"'
                    || ',"CORREO_CORPORATIVO":"' || v_correo || '"'
                    || ',"CARGO":"' || v_cargo || '"'
                    || ',"ESTADO":"' || v_estado || '"}}';
        
    EXCEPTION
        WHEN NO_DATA_FOUND THEN
            s_respuesta := '{"Codigo": 404, "Mensaje": "No se encontraron registros", "TotalRecords": 0, "Datos": {}}';
    END;

EXCEPTION
    WHEN OTHERS THEN
        s_respuesta := '{"Codigo": 500, "Mensaje": "Error en el procedimiento", "TotalRecords": 0, "Datos": {}, "Error":"' || SQLERRM || '"}';
END prf_consultar_info_colaborador;

END PORTAL_FUNCIONARIOS_EEP;