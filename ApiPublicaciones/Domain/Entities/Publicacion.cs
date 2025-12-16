using ApiPublicaciones.Domain.ValueObjects;

namespace ApiPublicaciones.Domain.Entities
{
    public class Publicacion
    {

        public int Id { get; private set; }

        public string TipoPropiedad { get; private set; }
        public string TipoOperacion { get; private set; }
        public string Descripcion { get; private set; }

        public int Ambientes { get; private set; }
        public decimal MetrosCuadrados { get; private set; }
        public int Antiguedad { get; private set; }

        public Coordenadas? CoordenadasUbicacion { get; private set; }

        public List<ImagenPublicacion> Imagenes { get; private set; } = new();

        protected Publicacion() { }

        public Publicacion(
            string tipoPropiedad,
            string tipoOperacion,
            string descripcion,
            int ambientes,
            decimal metrosCuadrados,
            int antiguedad,
            Coordenadas? coordenadas = null)
        {
            TipoPropiedad = tipoPropiedad;
            TipoOperacion = tipoOperacion;
            Descripcion = descripcion;
            Ambientes = ambientes;
            MetrosCuadrados = metrosCuadrados;
            Antiguedad = antiguedad;
            CoordenadasUbicacion = coordenadas;
        }

        public void DefinirCoordenadas(Coordenadas coordenadas)
        {
            CoordenadasUbicacion = coordenadas;
        }

        public void AgregarImagen(string url)
        {
            Imagenes.Add(new ImagenPublicacion(url));
        }

        public void ReemplazarImagenes(List<string> urls)
        {
            Imagenes.Clear();
            foreach (var url in urls)
            {
                AgregarImagen(url);
            }
        }

        public void ActualizarDatos(
            string tipoPropiedad,
            string tipoOperacion,
            string descripcion,
            int ambientes,
            decimal metrosCuadrados,
            int antiguedad,
            Coordenadas? coordenadas = null,
            List<string>? imagenes = null)
        {
            TipoPropiedad = tipoPropiedad;
            TipoOperacion = tipoOperacion;
            Descripcion = descripcion;
            Ambientes = ambientes;
            MetrosCuadrados = metrosCuadrados;
            Antiguedad = antiguedad;

            if (coordenadas != null)
                CoordenadasUbicacion = coordenadas;

            if (imagenes != null)
                ReemplazarImagenes(imagenes);
        }
    }
}
