using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using TechTest.Business.Interface;
using TechTest.Dto;

namespace TechTest.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HotelController : ControllerBase
    {
        readonly IHotelBusiness _hotelBusiness;
        public HotelController(IHotelBusiness hotelBusiness)
        {
            _hotelBusiness = hotelBusiness;
        }
        [HttpPost]
        public async Task<ActionResult<Response>> CreateHotel(HotelDto hotelDto)
        {
            var resultado = Shield.Procesar(hotelDto);
            if (!resultado.EsValido)
                return BadRequest(new Response(1, "Datos inválidos", resultado.Errores));
            return Ok(await _hotelBusiness.createHotel(resultado.Valor!));
        }
        [HttpGet]
        public async Task<ActionResult<Response>> GetHotels(
            [FromQuery] string? nombre, [FromQuery] decimal? calificacion)
        {
            var rqt = new HotelDto
            {
                Nombre = nombre ?? "",
                Calificacion = calificacion ?? 0.0m
            };
            var resultado = Shield.Procesar(rqt);
            if (!resultado.EsValido)
                return BadRequest(new Response(1, "Datos inválidos", resultado.Errores));
            return Ok(await _hotelBusiness.getHotels(resultado.Valor!));
        }
        [HttpPut]
        public async Task<ActionResult<Response>> PutHotel(HotelDto hotelDto)
        {
            var resultado = Shield.Procesar(hotelDto, true);
            if (!resultado.EsValido)
                return BadRequest(new Response(1, "Datos inválidos", resultado.Errores));
            return Ok(await _hotelBusiness.updateHotel(resultado.Valor!));
        }
    }
}
