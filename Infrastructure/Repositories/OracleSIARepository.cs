using Core.DTOs.IntegracionSpard;
using Core.DTOs;
using Infrastructure.Data;
using Oracle.ManagedDataAccess.Client;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using Core.Interfaces.Spard;
using Microsoft.EntityFrameworkCore;

public class OracleSIARepository : IOracleSiaRepository
{
    private readonly DbAireContext _aireContext;

    public OracleSIARepository(DbAireContext aireContext)
    {
        _aireContext = aireContext;
    }

    public async Task<ResponseDto<ListadoElementosCircuitoResponseDTO>> GetTramosBJCircuitos()
    {
        var response = new ResponseDto<ListadoElementosCircuitoResponseDTO>();
        var listaSwitches = new List<ElementosCircuitoResponseDTO>();

        try
        {
            string connectionSia = _aireContext.Database.GetConnectionString();

            using (var conn = new OracleConnection(connectionSia))
            {
                await conn.OpenAsync();

                var command = new OracleCommand(@"select ROWNUM AS ID,
                        1084 AS CLASEELEMENTO, 
                        'TR-BJ' ||'-'||ROWNUM AS CODIGOELEMENTO, 
                        A.code || '-'|| CASE WHEN A.poblacion = 'R' THEN 'RURAL' WHEN A.poblacion = 'U' THEN 'URBANO' END AS MATRICULAELEMENTO,
                        0 AS POTENCIA,
                        'TRAMO' AS FASES,
                        0 AS ESNORMAL_FASEA,
                        1 AS ESNORMAL_FASEB,
                        1 AS ESNORMAL_FASEC,
                        0 AS ESREAL_FASEA,
                        1 AS ESREAL_FASEB,
                        1 AS ESREAL_FASEC,
                        A.LAT1 AS COORDENADAX,
                        A.LON1 AS COORDENADAY,
                        A.FPARENT AS CODIGOCIRCUITO,
                        B.DESCRIPTIO AS NOMBRECIRCUITO,
                        1 AS ESNORMAL_ELEMENTO,
                        1 AS ESREAL_ELEMENTO,
                        1 AS ES_ELEMENTO,
                        CASE WHEN A.CLASS = '0' THEN 'AÉREO' WHEN A.CLASS = '1' THEN 'SUBTERRÁNEO' END AS TIPO,
                        SYSDATE AS FECHAREGISTRO,
                        0 AS ISTRANSFORMADO,
                        A.LAT1 AS LATITUD,
                        A.LON1 AS LONGITUD,
                        'ABIERTO' AS ESTADO
                    from spard.lvlinsec@dbl_spard_new A
                    INNER JOIN SPARD.FEEDERS@dbl_spard_new B ON A.FPARENT = B.CODE
                    where A.fparent is not null
                        and a.aco = 0", conn);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        listaSwitches.Add(new ElementosCircuitoResponseDTO
                        {
                            CLASEELEMENTO = reader["CLASEELEMENTO"]?.ToString(),
                            CODIGOELEMENTO = reader["CODIGOELEMENTO"]?.ToString(),
                            MATRICULAELEMENTO = reader["MATRICULAELEMENTO"]?.ToString(),
                            POTENCIA = reader["POTENCIA"]?.ToString(),
                            FASES = reader["FASES"]?.ToString(),
                            ESNORMAL_FASEA = reader["ESNORMAL_FASEA"]?.ToString(),
                            ESNORMAL_FASEB = reader["ESNORMAL_FASEB"]?.ToString(),
                            ESNORMAL_FASEC = reader["ESNORMAL_FASEC"]?.ToString(),
                            ESREAL_FASEA = reader["ESREAL_FASEA"]?.ToString(),
                            ESREAL_FASEB = reader["ESREAL_FASEB"]?.ToString(),
                            ESREAL_FASEC = reader["ESREAL_FASEC"]?.ToString(),
                            COORDENADAX = reader["COORDENADAX"]?.ToString(),
                            COORDENADAY = reader["COORDENADAY"]?.ToString(),
                            CODIGOCIRCUITO = reader["CODIGOCIRCUITO"]?.ToString(),
                            NOMBRECIRCUITO = reader["NOMBRECIRCUITO"]?.ToString(),
                            ESNORMAL_ELEMENTO = reader["ESNORMAL_ELEMENTO"]?.ToString(),
                            ESREAL_ELEMENTO = reader["ESREAL_ELEMENTO"]?.ToString(),
                            ES_ELEMENTO = reader["ES_ELEMENTO"]?.ToString(),
                            TIPO = reader["TIPO"]?.ToString(),
                            FECHAREGISTRO = reader["FECHAREGISTRO"]?.ToString(),
                            ISTRANSFORMADO = reader["ISTRANSFORMADO"]?.ToString(),
                            LATITUD = reader["LATITUD"]?.ToString(),
                            LONGITUD = reader["LONGITUD"]?.ToString(),
                            ESTADO = reader["ESTADO"]?.ToString()
                        });
                    }
                }
            }

            var result = new ListadoElementosCircuitoResponseDTO
            {
                Switches = listaSwitches
            };

            response.Codigo = 0;
            response.Mensaje = "OK";
            response.TotalRecords = listaSwitches.Count;
            response.Datos = result;
        }
        catch (Exception ex)
        {
            response.Codigo = -1;
            response.Mensaje = $"Error: {ex.Message}";
            response.TotalRecords = 0;
            response.Datos = new ListadoElementosCircuitoResponseDTO { Switches = new List<ElementosCircuitoResponseDTO>() };
        }

        return response;
    }

    public async Task<ResponseDto<ListadoElementosCircuitoResponseDTO>> GetTransformadoresCircuitos()
    {
        var response = new ResponseDto<ListadoElementosCircuitoResponseDTO>();
        var listaSwitches = new List<ElementosCircuitoResponseDTO>();

        try
        {
            string connectionSia = _aireContext.Database.GetConnectionString();

            using (var conn = new OracleConnection(connectionSia))
            {
                await conn.OpenAsync();

                var command = new OracleCommand(@"select 
                        1116 AS CLASEELEMENTO, 
                        'TRAFO' ||'-'||ROWNUM AS CODIGOELEMENTO, 
                        A.uiA || '-'|| A.code || '-'|| CASE WHEN A.poblacion = 'R' THEN 'RURAL' WHEN A.poblacion = 'U' THEN 'URBANO' END AS MATRICULAELEMENTO,
                        REGEXP_SUBSTR(A.TRFTYPE, '\d+(\.\d+)?') AS POTENCIA,
                        'TRAFO' AS FASES,
                        1 AS ESNORMAL_FASEA,
                        1 AS ESNORMAL_FASEB,
                        0 AS ESNORMAL_FASEC,
                        1 AS ESREAL_FASEA,
                        1 AS ESREAL_FASEB,
                        0 AS ESREAL_FASEC,
                        A.LATITUD AS COORDENADAX,
                        A.LONGITUD AS COORDENADAY,
                        A.FPARENT AS CODIGOCIRCUITO,
                        B.DESCRIPTIO AS NOMBRECIRCUITO,
                        1 AS ESNORMAL_ELEMENTO,
                        1 AS ESREAL_ELEMENTO,
                        1 AS ES_ELEMENTO,
                        A.OWNER AS TIPO,
                        SYSDATE AS FECHAREGISTRO,
                        0 AS ISTRANSFORMADO,
                        A.LATITUD AS LATITUD,
                        A.LONGITUD AS LONGITUD,
                        'ABIERTO' AS ESTADO
                    from spard.transfor@dbl_spard_new A
                    INNER JOIN SPARD.FEEDERS@dbl_spard_new B ON A.FPARENT = B.CODE
                    where A.fparent is not null
                     and a.deleted = 0", conn);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        listaSwitches.Add(new ElementosCircuitoResponseDTO
                        {
                            CLASEELEMENTO = reader["CLASEELEMENTO"]?.ToString(),
                            CODIGOELEMENTO = reader["CODIGOELEMENTO"]?.ToString(),
                            MATRICULAELEMENTO = reader["MATRICULAELEMENTO"]?.ToString(),
                            POTENCIA = reader["POTENCIA"]?.ToString(),
                            FASES = reader["FASES"]?.ToString(),
                            ESNORMAL_FASEA = reader["ESNORMAL_FASEA"]?.ToString(),
                            ESNORMAL_FASEB = reader["ESNORMAL_FASEB"]?.ToString(),
                            ESNORMAL_FASEC = reader["ESNORMAL_FASEC"]?.ToString(),
                            ESREAL_FASEA = reader["ESREAL_FASEA"]?.ToString(),
                            ESREAL_FASEB = reader["ESREAL_FASEB"]?.ToString(),
                            ESREAL_FASEC = reader["ESREAL_FASEC"]?.ToString(),
                            COORDENADAX = reader["COORDENADAX"]?.ToString(),
                            COORDENADAY = reader["COORDENADAY"]?.ToString(),
                            CODIGOCIRCUITO = reader["CODIGOCIRCUITO"]?.ToString(),
                            NOMBRECIRCUITO = reader["NOMBRECIRCUITO"]?.ToString(),
                            ESNORMAL_ELEMENTO = reader["ESNORMAL_ELEMENTO"]?.ToString(),
                            ESREAL_ELEMENTO = reader["ESREAL_ELEMENTO"]?.ToString(),
                            ES_ELEMENTO = reader["ES_ELEMENTO"]?.ToString(),
                            TIPO = reader["TIPO"]?.ToString(),
                            FECHAREGISTRO = reader["FECHAREGISTRO"]?.ToString(),
                            ISTRANSFORMADO = reader["ISTRANSFORMADO"]?.ToString(),
                            LATITUD = reader["LATITUD"]?.ToString(),
                            LONGITUD = reader["LONGITUD"]?.ToString(),
                            ESTADO = reader["ESTADO"]?.ToString()
                        });
                    }
                }
            }

            var result = new ListadoElementosCircuitoResponseDTO
            {
                Switches = listaSwitches
            };

            response.Codigo = 0;
            response.Mensaje = "OK";
            response.TotalRecords = listaSwitches.Count;
            response.Datos = result;
        }
        catch (Exception ex)
        {
            response.Codigo = -1;
            response.Mensaje = $"Error: {ex.Message}";
            response.TotalRecords = 0;
            response.Datos = new ListadoElementosCircuitoResponseDTO { Switches = new List<ElementosCircuitoResponseDTO>() };
        }

        return response;
    }

    public async Task<ResponseDto<ListadoElementosCircuitoResponseDTO>> GetRecloserCircuito()
    {
        var response = new ResponseDto<ListadoElementosCircuitoResponseDTO>();
        var listaSwitches = new List<ElementosCircuitoResponseDTO>();

        try
        {
            string connectionSia = _aireContext.Database.GetConnectionString();

            using (var conn = new OracleConnection(connectionSia))
            {
                await conn.OpenAsync();

                var command = new OracleCommand(@"select 
                                1117 AS CLASEELEMENTO, 
                                'RE' ||'-'||ROWNUM AS CODIGOELEMENTO, 
                                A.code || '-'|| CASE WHEN A.poblacion = 'R' THEN 'RURAL' WHEN A.poblacion = 'U' THEN 'URBANO' END AS MATRICULAELEMENTO,
                                0 AS POTENCIA,
                                'REC' AS FASES,
                                0 AS ESNORMAL_FASEA,
                                1 AS ESNORMAL_FASEB,
                                1 AS ESNORMAL_FASEC,
                                0 AS ESREAL_FASEA,
                                1 AS ESREAL_FASEB,
                                1 AS ESREAL_FASEC,
                                A.X AS COORDENADAX,
                                A.Y AS COORDENADAY,
                                A.FPARENT AS CODIGOCIRCUITO,
                                B.DESCRIPTIO AS NOMBRECIRCUITO,
                                1 AS ESNORMAL_ELEMENTO,
                                1 AS ESREAL_ELEMENTO,
                                1 AS ES_ELEMENTO,
                                '3-A' AS TIPO,
                                SYSDATE AS FECHAREGISTRO,
                                0 AS ISTRANSFORMADO,
                                A.LATITUD AS LATITUD,
                                A.LONGITUD AS LONGITUD,
                                CASE WHEN A.STATE = 0 THEN 'ABIERTO' WHEN A.STATE = 7 THEN 'CERRADO' END AS ESTADO
                            from spard.recloser@dbl_spard_new A
                            INNER JOIN SPARD.FEEDERS@dbl_spard_new B ON A.FPARENT = B.CODE
                            where A.fparent is not null", conn);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        listaSwitches.Add(new ElementosCircuitoResponseDTO
                        {
                            CLASEELEMENTO = reader["CLASEELEMENTO"]?.ToString(),
                            CODIGOELEMENTO = reader["CODIGOELEMENTO"]?.ToString(),
                            MATRICULAELEMENTO = reader["MATRICULAELEMENTO"]?.ToString(),
                            POTENCIA = reader["POTENCIA"]?.ToString(),
                            FASES = reader["FASES"]?.ToString(),
                            ESNORMAL_FASEA = reader["ESNORMAL_FASEA"]?.ToString(),
                            ESNORMAL_FASEB = reader["ESNORMAL_FASEB"]?.ToString(),
                            ESNORMAL_FASEC = reader["ESNORMAL_FASEC"]?.ToString(),
                            ESREAL_FASEA = reader["ESREAL_FASEA"]?.ToString(),
                            ESREAL_FASEB = reader["ESREAL_FASEB"]?.ToString(),
                            ESREAL_FASEC = reader["ESREAL_FASEC"]?.ToString(),
                            COORDENADAX = reader["COORDENADAX"]?.ToString(),
                            COORDENADAY = reader["COORDENADAY"]?.ToString(),
                            CODIGOCIRCUITO = reader["CODIGOCIRCUITO"]?.ToString(),
                            NOMBRECIRCUITO = reader["NOMBRECIRCUITO"]?.ToString(),
                            ESNORMAL_ELEMENTO = reader["ESNORMAL_ELEMENTO"]?.ToString(),
                            ESREAL_ELEMENTO = reader["ESREAL_ELEMENTO"]?.ToString(),
                            ES_ELEMENTO = reader["ES_ELEMENTO"]?.ToString(),
                            TIPO = reader["TIPO"]?.ToString(),
                            FECHAREGISTRO = reader["FECHAREGISTRO"]?.ToString(),
                            ISTRANSFORMADO = reader["ISTRANSFORMADO"]?.ToString(),
                            LATITUD = reader["LATITUD"]?.ToString(),
                            LONGITUD = reader["LONGITUD"]?.ToString(),
                            ESTADO = reader["ESTADO"]?.ToString()
                        });
                    }
                }
            }

            var result = new ListadoElementosCircuitoResponseDTO
            {
                Switches = listaSwitches
            };

            response.Codigo = 0;
            response.Mensaje = "OK";
            response.TotalRecords = listaSwitches.Count;
            response.Datos = result;
        }
        catch (Exception ex)
        {
            response.Codigo = -1;
            response.Mensaje = $"Error: {ex.Message}";
            response.TotalRecords = 0;
            response.Datos = new ListadoElementosCircuitoResponseDTO { Switches = new List<ElementosCircuitoResponseDTO>() };
        }

        return response;
    }

    public async Task<ResponseDto<ListadoElementosCircuitoResponseDTO>> GetSwitchesCircuito()
    {
        var response = new ResponseDto<ListadoElementosCircuitoResponseDTO>();
        var listaSwitches = new List<ElementosCircuitoResponseDTO>();

        try
        {
            string connectionSia = _aireContext.Database.GetConnectionString();

            using (var conn = new OracleConnection(connectionSia))
            {
                await conn.OpenAsync();

                var command = new OracleCommand(@"select 
                                1118 AS CLASEELEMENTO, 
                                'SW' ||'-'||ROWNUM AS CODIGOELEMENTO, 
                                A.code || '-'|| CASE WHEN A.poblacion = 'R' THEN 'RURAL' WHEN A.poblacion = 'U' THEN 'URBANO' END AS MATRICULAELEMENTO,
                                0 AS POTENCIA,
                                'SW' AS FASES,
                                0 AS ESNORMAL_FASEA,
                                1 AS ESNORMAL_FASEB,
                                1 AS ESNORMAL_FASEC,
                                0 AS ESREAL_FASEA,
                                1 AS ESREAL_FASEB,
                                1 AS ESREAL_FASEC,
                                A.X AS COORDENADAX,
                                A.Y AS COORDENADAY,
                                A.FPARENT AS CODIGOCIRCUITO,
                                B.DESCRIPTIO AS NOMBRECIRCUITO,
                                1 AS ESNORMAL_ELEMENTO,
                                1 AS ESREAL_ELEMENTO,
                                1 AS ES_ELEMENTO,
                                '3-A' AS TIPO,
                                SYSDATE AS FECHAREGISTRO,
                                0 AS ISTRANSFORMADO,
                                A.LATITUD AS LATITUD,
                                A.LONGITUD AS LONGITUD,
                                CASE WHEN A.STATE = 0 THEN 'ABIERTO' WHEN A.STATE = 7 THEN 'CERRADO' END AS ESTADO
                            from spard.switches@dbl_spard_new A
                            INNER JOIN SPARD.FEEDERS@dbl_spard_new B ON A.FPARENT = B.CODE
                            where A.fparent is not null", conn);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        listaSwitches.Add(new ElementosCircuitoResponseDTO
                        {
                            CLASEELEMENTO = reader["CLASEELEMENTO"]?.ToString(),
                            CODIGOELEMENTO = reader["CODIGOELEMENTO"]?.ToString(),
                            MATRICULAELEMENTO = reader["MATRICULAELEMENTO"]?.ToString(),
                            POTENCIA = reader["POTENCIA"]?.ToString(),
                            FASES = reader["FASES"]?.ToString(),
                            ESNORMAL_FASEA = reader["ESNORMAL_FASEA"]?.ToString(),
                            ESNORMAL_FASEB = reader["ESNORMAL_FASEB"]?.ToString(),
                            ESNORMAL_FASEC = reader["ESNORMAL_FASEC"]?.ToString(),
                            ESREAL_FASEA = reader["ESREAL_FASEA"]?.ToString(),
                            ESREAL_FASEB = reader["ESREAL_FASEB"]?.ToString(),
                            ESREAL_FASEC = reader["ESREAL_FASEC"]?.ToString(),
                            COORDENADAX = reader["COORDENADAX"]?.ToString(),
                            COORDENADAY = reader["COORDENADAY"]?.ToString(),
                            CODIGOCIRCUITO = reader["CODIGOCIRCUITO"]?.ToString(),
                            NOMBRECIRCUITO = reader["NOMBRECIRCUITO"]?.ToString(),
                            ESNORMAL_ELEMENTO = reader["ESNORMAL_ELEMENTO"]?.ToString(),
                            ESREAL_ELEMENTO = reader["ESREAL_ELEMENTO"]?.ToString(),
                            ES_ELEMENTO = reader["ES_ELEMENTO"]?.ToString(),
                            TIPO = reader["TIPO"]?.ToString(),
                            FECHAREGISTRO = reader["FECHAREGISTRO"]?.ToString(),
                            ISTRANSFORMADO = reader["ISTRANSFORMADO"]?.ToString(),
                            LATITUD = reader["LATITUD"]?.ToString(),
                            LONGITUD = reader["LONGITUD"]?.ToString(),
                            ESTADO = reader["ESTADO"]?.ToString()
                        });
                    }
                }
            }

            var result = new ListadoElementosCircuitoResponseDTO
            {
                Switches = listaSwitches
            };

            response.Codigo = 0;
            response.Mensaje = "OK";
            response.TotalRecords = listaSwitches.Count;
            response.Datos = result;
        }
        catch (Exception ex)
        {
            response.Codigo = -1;
            response.Mensaje = $"Error: {ex.Message}";
            response.TotalRecords = 0;
            response.Datos = new ListadoElementosCircuitoResponseDTO { Switches = new List<ElementosCircuitoResponseDTO>() };
        }

        return response;
    }
}
