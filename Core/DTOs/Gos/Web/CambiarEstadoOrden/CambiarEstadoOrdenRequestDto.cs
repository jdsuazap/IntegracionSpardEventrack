namespace Core.DTOs.Gos.CambiarEstadoOrden
{
    public class CambiarEstadoOrdenRequestDto
	{
		public long id_orden { get; set; }
        public string estado { get; set; }
    }
}