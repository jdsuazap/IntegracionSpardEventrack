using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.DTOs.Portal_Funcionarios.Colaboradores
{
    public class FuncionariosDTOAgregar
    {
        public int? ID { get; set; }

        [Display(Name = "Tipo de Identificación (*)")]
        [Required(ErrorMessage = "El campo Tipo de Identificación es requerido")]
        public int TIPO_IDENTIFICACION { get; set; }

        [Display(Name = "Número de Identificación (*)")]
        [Required(ErrorMessage = "El campo Número de Identificación es requerido")]
        [StringLength(50, ErrorMessage = "El campo Identificación no puede exceder los 50 caracteres")]
        public string IDENTIFICACION { get; set; }

        [Display(Name = "Nombres (*)")]
        [Required(ErrorMessage = "El campo Nombres es requerido")]
        [StringLength(50, ErrorMessage = "El campo Nombres no puede exceder los 50 caracteres")]
        public string NOMBRES { get; set; }

        [Display(Name = "Apellidos (*)")]
        [Required(ErrorMessage = "El campo Apellidos es requerido")]
        [StringLength(50, ErrorMessage = "El campo Apellidos no puede exceder los 50 caracteres")]
        public string APELLIDOS { get; set; }

        [Display(Name = "Género (*)")]
        [Required(ErrorMessage = "El campo Género es requerido")]
        public int GENERO { get; set; }

        [Display(Name = "RH (*)")]
        [Required(ErrorMessage = "El campo RH es requerido")]
        [StringLength(3, ErrorMessage = "El campo RH no puede exceder los 3 caracteres")]
        public string RH { get; set; }

        [Display(Name = "Fecha Nacimiento (*)")]
        [Required(ErrorMessage = "El campo Fecha Nacimiento es requerido")]
        [DataType(System.ComponentModel.DataAnnotations.DataType.Date)]
        public DateTime? FECHA_NACIMIENTO { get; set; }

        [Display(Name = "Nivel Educativo (*)")]
        [Required(ErrorMessage = "El campo Nivel Educativo es requerido")]
        public int ID_NIVEL_EDUCATIVO { get; set; }

        [Display(Name = "Profesión (*)")]
        [Required(ErrorMessage = "El campo Profesión es requerido")]
        public List<int?> ID_PROFESION { get; set; }

        [Display(Name = "Entidad Pregado")]
        [StringLength(50, ErrorMessage = "El campo Entidad Pregado no puede exceder los 50 caracteres")]
        public string ENTIDAD_PREGRADO { get; set; }

        [Display(Name = "Postgrado")]
        public List<int?> ID_POSTGRADO { get; set; }

        [Display(Name = "Teléfono Celular (*)")]
        [Required(ErrorMessage = "El campo Teléfono Celular es requerido")]
        [StringLength(11, ErrorMessage = "El campo Teléfono Celular no puede exceder los 11 caracteres")]
        public string TELEFONO_CELULAR { get; set; }

        [Display(Name = "Ciudad Residencia (*)")]
        [Required(ErrorMessage = "El campo Ciudad Residencia es requerido")]
        [StringLength(50, ErrorMessage = "El campo Ciudad Residencia no puede exceder los 50 caracteres")]
        public string CIUDAD_RESIDENCIA { get; set; }

        [Display(Name = "Dirección de Residencia (*)")]
        [Required(ErrorMessage = "El campo Dirección de Residencia es requerido")]
        [StringLength(100, ErrorMessage = "El campo Dirección Residencia no puede exceder los 100 caracteres")]
        public string DIRECCION_RESIDENCIA { get; set; }

        [Display(Name = "Tiene Hijos (*)")]
        [Required(ErrorMessage = "El campo Tiene Hijos es requerido")]
        //[StringLength(1, ErrorMessage = "El campo Tiene Hijos debe tener 1 carácter")]
        public int TIENE_HIJOS { get; set; }

        [Display(Name = "Estado Civil (*)")]
        [Required(ErrorMessage = "Error, debe seleccionar una opción")]
        public int ID_ESTADO_CIVIL { get; set; }

        [Display(Name = "Nombre del Contacto")]
        [Required(ErrorMessage = "El campo Nombre del Contacto es requerido")]
        [StringLength(100, ErrorMessage = "El campo Nombre Contacto no puede exceder los 100 caracteres")]
        public string NOMBRE_CONTACTO { get; set; }

        [Display(Name = "Teléfono del Contacto")]
        [Required(ErrorMessage = "El campo Teléfono del Contacto es requerido")]
        [StringLength(11, ErrorMessage = "El campo Teléfono Contacto no puede exceder los 11 caracteres")]
        public string TELEFONO_CONTACTO { get; set; }

        [Display(Name = "Fecha Ingreso (*)")]
        [Required(ErrorMessage = "El campo Fecha Ingreso es requerido")]
        [DataType(System.ComponentModel.DataAnnotations.DataType.Date)]
        public DateTime? FECHA_INGRESO { get; set; }

        [Display(Name = "Empresa (*)")]
        [Required(ErrorMessage = "El campo Empresa es requerido")]
        public int ID_EMPRESA { get; set; }

        [Display(Name = "Ciudad Trabajo (*)")]
        [StringLength(50, ErrorMessage = "El campo Ciudad Trabajo no puede exceder los 50 caracteres")]
        [Required(ErrorMessage = "El campo Ciudad Trabajo es requerido")]
        public string CIUDAD_TRABAJO { get; set; }

        [Display(Name = "Sede (*)")]
        [Required(ErrorMessage = "El campo Sede es requerido")]
        public int ID_SEDE { get; set; }

        [Display(Name = "Gerencia (*)")]
        [Required(ErrorMessage = "El campo Gerencia es requerido")]
        public int ID_GERENCIA { get; set; }

        //[Display(Name = "CCO (*)")]
        //[Required(ErrorMessage = "Error, debe seleccionar una opción")]
        //public string CCO { get; set; }

        [Display(Name = "Área (*)")]
        [Required(ErrorMessage = "El campo Área es requerido")]
        public int ID_AREA { get; set; }

        //[Display(Name = "Rubro")]
        //[Required(ErrorMessage = "Error, debe elejir una opción")]
        //public string RUBRO { get; set; }

        [Display(Name = "Cargo (*)")]
        [Required(ErrorMessage = "El campo Cargo es requerido")]
        public int ID_CARGO { get; set; }

        [Display(Name = "Tipo de nomina (*)")]
        [Required(ErrorMessage = "El campo Tipo de nomina es requerido")]
        public int ID_TIPO_NOMINA { get; set; }

        [Display(Name = "Rol Desempeñado (*)")]
        [Required(ErrorMessage = "El campo Rol Desempeñado es requerido")]
        public int ID_ROL { get; set; }

        [Display(Name = "Tipo de dotación (*)")]
        [Required(ErrorMessage = "El campo Tipo de dotación es requerido")]
        public int ID_TIPO_DOTACION { get; set; }

        [Display(Name = "Nivel de dotación (*)")]
        [Required(ErrorMessage = "El campo Nivel de dotación es requerido")]
        public int ID_NIVEL_DOTACION { get; set; }

        [Display(Name = "Entidad Postgrado")]
        [StringLength(50, ErrorMessage = "El campo Entidad Postgrado no puede exceder los 50 caracteres")]
        public string ENTIDAD_POSTGRADO { get; set; }

        [Display(Name = "Correo Personal")]
        [Required(ErrorMessage = "El campo Correo Personal es requerido")]
        [EmailAddress(ErrorMessage = "El formato del correo no es válido")]
        public string CORREO_PERSONAL { get; set; }

        [Display(Name = "Correo Corporativo")]
        [EmailAddress(ErrorMessage = "El formato del correo no es válido")]
        public string? CORREO_CORPORATIVO { get; set; }

        [Display(Name = "Paz y Salvo Activos")]
        [StringLength(2, ErrorMessage = "El campo Paz y Salvo Activos no puede exceder los 2 caracteres")]
        public string? PAZ_SALVO_ACTIVOS { get; set; }

        [Display(Name = "Entrega Tarjeta Ingreso")]
        [StringLength(2, ErrorMessage = "El campo Entrega Tarjeta Ingreso no puede exceder los 2 caracteres")]
        public string? ENTREGA_TARJETA_INGRESO { get; set; }

        [Display(Name = "Cambio Cargo")]
        [StringLength(1, ErrorMessage = "El campo Cambio Cargo debe tener 1 carácter")]
        public string? CAMBIO_CARGO { get; set; }

        [Display(Name = "Fecha Actualización")]
        [DataType(System.ComponentModel.DataAnnotations.DataType.Date)]
        public DateTime? FECHA_ACTUALIZACION { get; set; }

        [Display(Name = "Estado")]
        //[StringLength(1, ErrorMessage = "El campo Estado debe tener 1 carácter")]
        public int ESTADO { get; set; }

        [Display(Name = "Tipo de registro (*)")]
        [Required(ErrorMessage = "El campo Tipo de registro es requerido")]
        public int ID_TIPO_REGISTRO { get; set; }

        [Display(Name = "ARL (*)")]
        [Required(ErrorMessage = "Error, debe seleccionar una opción")]
        public string ARL { get; set; }

        public List<HijoFuncionario> HIJOS_COLABORADOR { get; set; }
    }

    public class HijoFuncionario
    {
        public int ID { get; set; }
        // [Required(ErrorMessage = "El campo ID_COLABORADOR es obligatorio.")]
        public int ID_COLABORADOR { get; set; }

        [Required(ErrorMessage = "El campo NOMBRE_COMPLETO es obligatorio.")]
        [StringLength(50, ErrorMessage = "El nombre completo no puede exceder de 50 caracteres.")]
        public string NOMBRE_COMPLETO { get; set; }

        [Required(ErrorMessage = "El campo EDAD es obligatorio.")]
        //[StringLength(2, ErrorMessage = "La edad no puede exceder de 2 caracteres.")]
        public int EDAD { get; set; }

        [Required(ErrorMessage = "El campo FECHA_NACIMIENTO es obligatorio.")]
        public DateTime FECHA_NACIMIENTO { get; set; }

        [Required(ErrorMessage = "El campo GENERO es obligatorio.")]
        //[StringLength(10, ErrorMessage = "El género no puede exceder de 10 caracteres.")]
        public int GENERO { get; set; }

        [Required(ErrorMessage = "El campo RH es obligatorio.")]
        [StringLength(3, ErrorMessage = "El RH no puede exceder de 3 caracteres.")]
        public string RH { get; set; }        

        [Required(ErrorMessage = "El campo ID_PARENTESCO es obligatorio.")]
        public int ID_PARENTESCO { get; set; }

        [Required(ErrorMessage = "El campo DOCUMENTO es obligatorio.")]
        [StringLength(500, ErrorMessage = "El documento no puede exceder de 500 caracteres.")]
        public string DOCUMENTO { get; set; }

        [Required(ErrorMessage = "El campo ID_TP_DOCUMENTO es obligatorio.")]
        public int ID_TP_DOCUMENTO { get; set; }
    }
}
