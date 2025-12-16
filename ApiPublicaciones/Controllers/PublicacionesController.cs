using ApiPublicaciones.Application.DTOs;
using ApiPublicaciones.Configuration;
using ApiPublicaciones.Domain.Entities;
using ApiPublicaciones.Domain.ValueObjects;
using ApiPublicaciones.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

[ApiController]
[Route("api/publicaciones")]
public class PublicacionesController : ControllerBase
{
    private readonly PublicacionesDbContext _context;
    private readonly string _baseUrl;

    public PublicacionesController(PublicacionesDbContext context, IOptions<ApiSettings> apiSettings)
    {
        _context = context;
        _baseUrl = apiSettings.Value.BaseUrl;
    }

    /// <summary>
    /// Crea una nueva publicación.
    /// </summary>
    /// <param name="dto">Datos de la publicación a crear.</param>
    /// <returns>Resultado de la operación.</returns>
    [HttpPost]
    public IActionResult Crear([FromBody] CrearPublicacionDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        Coordenadas? coordenadas = null;
        if (!string.IsNullOrWhiteSpace(dto.Coordenadas))
        {
            var partes = dto.Coordenadas.Split(',');
            if (partes.Length == 2 &&
                decimal.TryParse(partes[0], out var lat) &&
                decimal.TryParse(partes[1], out var lng))
            {
                coordenadas = new Coordenadas(lat, lng);
            }
        }

        var publicacion = new Publicacion(
            dto.TipoPropiedad,
            dto.TipoOperacion,
            dto.Descripcion,
            dto.Ambientes,
            dto.MetrosCuadrados,
            dto.Antiguedad,
            coordenadas
        );

        foreach (var img in dto.Imagenes)
        {
            publicacion.AgregarImagen(img);
        }

        _context.Publicaciones.Add(publicacion);
        _context.SaveChanges();

        return Ok();
    }

    /// <summary>
    /// Obtiene todas las publicaciones.
    /// </summary>
    /// <returns>Listado de publicaciones.</returns>
    [HttpGet]
    public IActionResult ObtenerTodas()
    {
        var publicaciones = _context.Publicaciones
            .Include(p => p.Imagenes)
            .Select(p => new PublicacionListadoDto
            {
                Id = p.Id,
                TipoPropiedad = p.TipoPropiedad,
                TipoOperacion = p.TipoOperacion,
                Descripcion = p.Descripcion,
                Ambientes = p.Ambientes,
                MetrosCuadrados = p.MetrosCuadrados,
                Antiguedad = p.Antiguedad,
                Coordenadas = p.CoordenadasUbicacion != null
                    ? $"{p.CoordenadasUbicacion.Latitud},{p.CoordenadasUbicacion.Longitud}"
                    : null,
                Imagenes = p.Imagenes.Select(i => i.Url).ToList()
            })
            .ToList();

        return Ok(publicaciones);
    }

    /// <summary>
    /// Obtiene una publicación por su Id.
    /// </summary>
    /// <param name="id">Id de la publicación.</param>
    /// <returns>Datos de la publicación.</returns>
    [HttpGet("{id}")]
    public IActionResult ObtenerPorId(int id)
    {
        var pub = _context.Publicaciones
            .Include(p => p.Imagenes)
            .Where(p => p.Id == id)
            .Select(p => new EditarPublicacionDto
            {
                Id = p.Id,
                TipoPropiedad = p.TipoPropiedad,
                TipoOperacion = p.TipoOperacion,
                Descripcion = p.Descripcion,
                Ambientes = p.Ambientes,
                MetrosCuadrados = p.MetrosCuadrados,
                Antiguedad = p.Antiguedad,
                Coordenadas = p.CoordenadasUbicacion != null
                    ? $"{p.CoordenadasUbicacion.Latitud},{p.CoordenadasUbicacion.Longitud}"
                    : null,
                Imagenes = p.Imagenes.Select(i => i.Url).ToList()
            })
            .FirstOrDefault();

        if (pub == null) return NotFound();

        return Ok(pub);
    }

    /// <summary>
    /// Actualiza una publicación existente.
    /// </summary>
    /// <param name="id">Id de la publicación a actualizar.</param>
    /// <param name="dto">Datos actualizados de la publicación.</param>
    /// <returns>NoContent si la actualización fue exitosa.</returns>
    [HttpPut("{id}")]
    public IActionResult Actualizar(int id, [FromBody] EditarPublicacionDto dto)
    {
        var pub = _context.Publicaciones
            .Include(p => p.Imagenes)
            .FirstOrDefault(p => p.Id == id);

        if (pub == null) return NotFound();

        Coordenadas? coords = null;
        if (!string.IsNullOrWhiteSpace(dto.Coordenadas))
        {
            var parts = dto.Coordenadas.Split(',');
            if (parts.Length == 2 &&
                decimal.TryParse(parts[0], out var lat) &&
                decimal.TryParse(parts[1], out var lon))
            {
                coords = new Coordenadas(lat, lon);
            }
        }

        pub.ActualizarDatos(
            dto.TipoPropiedad,
            dto.TipoOperacion,
            dto.Descripcion,
            dto.Ambientes,
            dto.MetrosCuadrados,
            dto.Antiguedad,
            coords,
            dto.Imagenes
        );

        _context.SaveChanges();

        return NoContent();
    }

    /// <summary>
    /// Elimina una publicación por su Id.
    /// </summary>
    /// <param name="id">Id de la publicación a eliminar.</param>
    /// <returns>NoContent si la eliminación fue exitosa.</returns>
    [HttpDelete("{id}")]
    public IActionResult Eliminar(int id)
    {
        var publicacion = _context.Publicaciones.FirstOrDefault(p => p.Id == id);
        if (publicacion == null)
            return NotFound();

        _context.Publicaciones.Remove(publicacion);
        _context.SaveChanges();

        return NoContent();
    }
}





