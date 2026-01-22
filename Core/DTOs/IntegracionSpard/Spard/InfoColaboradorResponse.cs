
public class InfoColaboradorResponse
{
    public int ID { get; set; }
    public string IDENTIFICACION { get; set; }
    public string NOMBRES { get; set; }
    public string APELLIDOS { get; set; }
    public string GENERO { get; set; }
    public string RH { get; set; }
    public string FECHA_NACIMIENTO { get; set; }
    public int ID_NIVEL_EDUCATIVO { get; set; }
    public string ID_PROFESION { get; set; }
    public string ENTIDAD_PREGRADO { get; set; }
    public string ID_POSTGRADO { get; set; }
    public string TELEFONO_CELULAR { get; set; }
    public string CIUDAD_RESIDENCIA { get; set; }
    public string DIRECCION_RESIDENCIA { get; set; }
    public string TIENE_HIJOS { get; set; }
    public int ID_ESTADO_CIVIL { get; set; }
    public string NOMBRE_CONTACTO { get; set; }
    public string TELEFONO_CONTACTO { get; set; }
    public string FECHA_INGRESO { get; set; }
    public int ID_EMPRESA { get; set; }
    public string CIUDAD_TRABAJO { get; set; }
    public int ID_SEDE { get; set; }
    public int ID_GERENCIA { get; set; }
    public int ID_AREA { get; set; }
    public int ID_CARGO { get; set; }
    public int ID_TIPO_NOMINA { get; set; }
    public int ID_ROL { get; set; }
    public int ID_TIPO_DOTACION { get; set; }
    public int ID_NIVEL_DOTACION { get; set; }
    public string ENTIDAD_POSTGRADO { get; set; }
    public string CORREO_PERSONAL { get; set; }
    public string CORREO_CORPORATIVO { get; set; }
    public string FECHA_ACTUALIZACION { get; set; }
    public string ESTADO { get; set; }
    public int ID_TIPO_REGISTRO { get; set; }
    public string ARL { get; set; }
    public HIJOS[] HIJOS { get; set; }
}

public class HIJOS
{
    public int ID { get; set; }
    public int ID_COLABORADOR { get; set; }
    public string NOMBRE_COMPLETO { get; set; }
    public string EDAD { get; set; }
    public string FECHA_NACIMIENTO { get; set; }
    public string GENERO { get; set; }
    public string RH { get; set; }
    public string ANO_NACIMIENTO { get; set; }
    public string MES_NACIMIENTO { get; set; }
    public string DIA_NACIMIENTO { get; set; }
    public int ID_PARENTESCO { get; set; }
    public string DOCUMENTO { get; set; }
    public string ID_TP_DOCUMENTO { get; set; }
}
