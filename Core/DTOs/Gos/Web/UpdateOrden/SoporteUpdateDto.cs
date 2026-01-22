namespace Core.DTOs.Gos.Web.UpdateOrden
{
	public class SoporteUpdateDto
	{
        public string? base64 { get; set; } = null;
        public string? codigo_tipo_soporte { get; set; } = null;
        public int? id_adjunto { get; set; }
        public string? accion { get; set; } = null;
        public int? id_ruta { get; set; }

        public string? nombre { get; set; } = null;
        public string? url { get; set; } = null;
        public string? formato { get; set; } = null;
        public string? peso { get; set; } = null;
    }
}