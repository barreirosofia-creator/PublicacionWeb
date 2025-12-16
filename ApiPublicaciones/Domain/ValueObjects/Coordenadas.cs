
namespace ApiPublicaciones.Domain.ValueObjects
{
    public class Coordenadas
    {
        public decimal Latitud { get; private set; }
        public decimal Longitud { get; private set; }

        protected Coordenadas() { }

        public Coordenadas(decimal latitud, decimal longitud)
        {
            Latitud = latitud;
            Longitud = longitud;
        }
    }


}
