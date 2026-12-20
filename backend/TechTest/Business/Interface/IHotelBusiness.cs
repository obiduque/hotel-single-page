using TechTest.Dto;

namespace TechTest.Business.Interface
{
    public interface IHotelBusiness
    {
        Task<Response> getHotels(HotelDto hotelDto);
        Task<Response> createHotel(HotelDto hotelDto);
        Task<Response> updateHotel(HotelDto hotelDto);
    }
}
