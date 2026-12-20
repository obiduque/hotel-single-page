using TechTest.Dto;
using TechTest.Respository.Interface;
using TechTest.Business.Interface;
using TechTest.Dto.Mapper;

namespace TechTest.Business
{
    public class HotelBusiness: IHotelBusiness
    {
        readonly IHotelRepository _hotelRepository;
        public HotelBusiness(IHotelRepository hotelRepository)
        {
            _hotelRepository = hotelRepository;
        }
        public async Task<Response> getHotels(HotelDto hotelDto)
        {
            var rsp = await _hotelRepository.getHotels(hotelDto.Nombre, hotelDto.Calificacion);
            return new Response(0, "Consulta exitosa", rsp);
        }
        public async Task<Response> createHotel(HotelDto hotelDto)
        {
            var res = await _hotelRepository.createHotel(hotelDto.ToEntity());
            return new Response(res ? 0 : 1, res ? "Hotel creado exitosamente" : "Error al crear el hotelDto", null);
        }
        public async Task<Response> updateHotel(HotelDto hotelDto)
        {
            await _hotelRepository.updateHotel(hotelDto.ToEntity());
            return new Response(0, "Hotel actualizado exitosamente", null);
        }
    }
}
