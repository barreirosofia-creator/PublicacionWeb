namespace ApiPublicaciones.Application.DTOs
{
    public class PublicacionListadoDto
    {
        public int Id { get; set; }
        public string TipoPropiedad { get; set; }
        public string TipoOperacion { get; set; }
        public string Descripcion { get; set; }
        public int Ambientes { get; set; }
        public decimal MetrosCuadrados { get; set; }
        public int Antiguedad { get; set; }

        public string? Coordenadas { get; set; }
        public List<string> Imagenes { get; set; } = new();
    }

}
