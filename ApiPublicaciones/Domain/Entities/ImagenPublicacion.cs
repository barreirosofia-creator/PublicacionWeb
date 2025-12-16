namespace ApiPublicaciones.Domain.Entities
{
    public class ImagenPublicacion
    {

        public int Id { get; set; }
        public string Url { get; set; }

        public int PublicacionId { get; set; }
        public Publicacion Publicacion { get; set; } = null!;

        public ImagenPublicacion() { }
        public ImagenPublicacion(string url)
        {
            Url = url;
        }
    }


}
