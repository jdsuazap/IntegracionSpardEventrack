set SERVEROUTPUT on;
DECLARE
    v_respuesta CLOB;
BEGIN
    -- Llamamos al procedimiento
    sia.PORTAL_FUNCIONARIOS_EEP.prc_obtener_campos_filtro(v_respuesta);
    
    -- Mostramos el resultado
    DBMS_OUTPUT.PUT_LINE(DBMS_LOB.SUBSTR(v_respuesta, 30000, 1));
END;


set SERVEROUTPUT on;
DECLARE
    v_json_input CLOB;
    v_json_output CLOB;
BEGIN
    -- Construir el JSON de entrada
    v_json_input := '{"nombre": "", "cedula": 101002737, "guia": "cedula"}';

    -- Llamar al procedimiento almacenado
    sia.PORTAL_FUNCIONARIOS_EEP.prf_consultar_info_colaborador(v_json_input, v_json_output);

    -- Mostrar el resultado en la consola
    DBMS_OUTPUT.PUT_LINE('Resultado JSON: ' || v_json_output);
END;

set SERVEROUTPUT on;
DECLARE
    v_json_input  CLOB;
    v_respuesta   CLOB;
BEGIN
    -- Crear JSON de entrada, por ejemplo con estados y ciudad
    v_json_input := '{"Estados":"1", "Ciudad":1}';

    -- Llamar al procedimiento
     sia.PORTAL_FUNCIONARIOS_EEP.prc_obtener_colaboradores(e_json=> v_json_input,s_respuesta => v_respuesta);

    -- Mostrar la respuesta generada
    DBMS_OUTPUT.PUT_LINE(DBMS_LOB.SUBSTR(v_respuesta, 4000, 1));
EXCEPTION
    WHEN OTHERS THEN
        DBMS_OUTPUT.PUT_LINE('Error al ejecutar el procedimiento: ' || SQLERRM);
END;


SET SERVEROUTPUT ON;
DECLARE
    v_json   CLOB;
    v_result CLOB;
BEGIN
    v_json := '{
        "ID":0,
        "TIPO_IDENTIFICACION":1,
        "IDENTIFICACION":"10057776553",
        "NOMBRES":"brandon Esneider2",
        "APELLIDOS":"Patiño Hincapie2",
        "GENERO":1,
        "RH":"O+",
        "FECHA_NACIMIENTO":"2000-03-22",
        "ID_NIVEL_EDUCATIVO":5,
        "ID_PROFESION":[48],
        "ENTIDAD_PREGRADO":"Remingtom",
        "ID_POSTGRADO":[50],
        "TELEFONO_CELULAR":"3145934382",
        "CIUDAD_RESIDENCIA":"PEREIRA",
        "DIRECCION_RESIDENCIA":"Manzana 19 Casa 17, Segundo piso",
        "TIENE_HIJOS":1,
        "ID_ESTADO_CIVIL":1,
        "NOMBRE_CONTACTO":"Yesica Alejandra Cardona",
        "TELEFONO_CONTACTO":"3215652617",
        "FECHA_INGRESO":"2025-04-03",
        "ID_EMPRESA":2,
        "CIUDAD_TRABAJO":"1",
        "ID_SEDE":7,
        "ID_GERENCIA":200,
        "ID_AREA":205,
        "ID_CARGO":1781,
        "ID_TIPO_NOMINA":8,
        "ID_ROL":7,
        "ID_TIPO_DOTACION":1,
        "ID_NIVEL_DOTACION":41,
        "ENTIDAD_POSTGRADO":"Remingtom",
        "CORREO_PERSONAL":"brandon3136074780@gmail.com",
        "CORREO_CORPORATIVO":"bpatinoh@eep.com.co",
        "PAZ_SALVO_ACTIVOS":null,
        "ENTREGA_TARJETA_INGRESO":null,
        "CAMBIO_CARGO":null,
        "FECHA_ACTUALIZACION":"2025-04-02",
        "ESTADO":1,
        "ID_TIPO_REGISTRO":1,
        "ARL":"Sura",
        "HIJOS_COLABORADOR":[
            {
                "ID":0,
                "ID_COLABORADOR":0,
                "NOMBRE_COMPLETO":"pepita",
                "EDAD":2,
                "FECHA_NACIMIENTO":"2023-04-02",
                "GENERO":2,
                "RH":"O-",
                "ANO_NACIMIENTO":2023,
                "MES_NACIMIENTO":"Abril",
                "DIA_NACIMIENTO":2,
                "ID_PARENTESCO":2,
                "DOCUMENTO":"7884565",
                "ID_TP_DOCUMENTO":"1"
            }
        ]
    }';

     sia.PORTAL_FUNCIONARIOS_EEP.prg_REGISTRAR_COLABORADOR(e_json => v_json, s_respuesta => v_result);

    DBMS_OUTPUT.PUT_LINE('Resultado: ' || v_result);
END;


SET SERVEROUTPUT ON;
DECLARE
    v_json_input CLOB;
    v_respuesta CLOB;
BEGIN
    DBMS_LOB.CREATETEMPORARY(v_json_input, TRUE);
    DBMS_LOB.WRITEAPPEND(v_json_input, LENGTH('{ "ID": 63 }'), '{ "ID": 63 }');

    sia.PORTAL_FUNCIONARIOS_EEP.prc_CONSULTAR_COLABORADOR(e_json=> v_json_input,s_respuesta => v_respuesta);
    DBMS_OUTPUT.PUT_LINE(DBMS_LOB.SUBSTR(v_respuesta, 4000, 1));
END;




