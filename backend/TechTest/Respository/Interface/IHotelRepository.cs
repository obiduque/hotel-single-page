using TechTest.Data.Models;
using TechTest.Dto;

namespace TechTest.Respository.Interface
{
    public interface IHotelRepository
    {
        Task<bool> createHotel(TbHotel hotel);
        Task updateHotel(TbHotel hotel);
        Task<IEnumerable<HotelDto?>> getHotels(string? nombre, decimal? calificacion);
    }
}
