namespace TechTest.Dto.Mapper
{
    using Riok.Mapperly.Abstractions;
    using TechTest.Data.Models;

    [Mapper]
    public static partial class HotelMapper
    {
        // DTO -> Entidad (crear)
        [MapperIgnoreTarget(nameof(TbHotel.CreatedAt))]
        public static partial TbHotel ToEntity(this HotelDto dto);

        // DTO -> Entidad existente (actualizar)
        [MapperIgnoreTarget(nameof(TbHotel.CreatedAt))]
        public static partial void UpdateEntity(this HotelDto dto, TbHotel entidad);
    }
}
