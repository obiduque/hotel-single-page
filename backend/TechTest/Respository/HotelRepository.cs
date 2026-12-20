using Microsoft.EntityFrameworkCore;
using TechTest.Data;
using TechTest.Data.Models;
using TechTest.Dto;
using TechTest.Respository.Interface;

namespace TechTest.Respository
{
    public class HotelRepository(MiDbContext context) : IHotelRepository
    {
        public async Task<bool> createHotel(TbHotel hotel)
        {
            try
            {
                await context.AddAsync(hotel);
                await context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine("No se pudo crear el hotel por una restricción en BD para el ID: {Id}", hotel.Id);
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error inesperado al crear el hotel. " + ex.Message);
                return false;
            }
        }

        public async Task updateHotel(TbHotel hotel)
        {
            try
            {
                context.Update(hotel);
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                Console.WriteLine("Conflicto de concurrencia al actualizar el hotel ID: {Id}", hotel.Id);
                return;
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine("Error de actualización en BD para el hotel ID: {Id} " + ex.Message, hotel.Id);
                return;
            }
        }
        public async Task<IEnumerable<HotelDto?>> getHotels(string? nombre, decimal? calificacion)
        {
            var query = context.TbHotels.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(nombre))
                query = query.Where(h => h.Nombre.Contains(nombre));

            if (calificacion.HasValue)
                query = query.Where(h => h.Calificacion >= calificacion.Value);

            return await query
            .OrderByDescending(h => h.Calificacion)
            .Select(h => new HotelDto
            {
                Id = h.Id,
                Nombre = h.Nombre,
                Ciudad = h.Ciudad,
                Pais = h.Pais,
                Direccion = h.Direccion,
                Telefono = h.Telefono,
                Email = h.Email,
                Calificacion = h.Calificacion,
                PrecioNoche = h.PrecioNoche,
                Descripcion = h.Descripcion,
                Activo = h.Activo,
                Imagen = h.Imagen,
                ImagenTipo = h.ImagenTipo
            })
            .ToListAsync();
        }
    }
}
