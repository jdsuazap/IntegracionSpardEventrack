namespace Core.Options
{
    public class PathOptions
    {
        public int Codigo_Documento_Otros { get; set; }
        public string Path_FileServer_root { get; set; }
        public string Path_FileServer { get; set; }
        public string Path_FileServer_TempFiles { get; set; }
        public string Path_WebFileServer { get; set; }
        public string Folder_ArchivoPrincipal { get; set; }
        public string Folder_Archivos { get; set; }
        public string Folder_Archivos_Req { get; set; }
        
        public string Folder_Archivos_Op360 { get; set; }
        public string Folder_Archivos_Op360Incidencias { get; set; }

        public string Folder_Archivos_Contrato { get; set; }
        public string Folder_Archivos_Seguimientos_Contratos { get; set; }
        public string Folder_Archivos_Notificaciones_NoProrroga_Contratos { get; set; }
        public string Folder_Archivos_Terminacion { get; set; }
        public string Folder_Archivos_ParticipacionReq { get; set; }
        public string Folder_Archivos_Noticias { get; set; }
        public string Folder_Archivos_TipoMinuta { get; set; }
        public int IdPathFileServer { get; set; }
        public string Logo { get; set; }
    }
}