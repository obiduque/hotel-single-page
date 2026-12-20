namespace TechTest.Dto
{
    public class HotelDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Ciudad { get; set; }
        public string Pais { get; set; }
        public string? Direccion { get; set; }
        public string? Telefono { get; set; }
        public string? Email { get; set; }
        public decimal Calificacion { get; set; }
        public sbyte? Estrellas { get; set; }
        public decimal? PrecioNoche { get; set; }
        public string? Descripcion { get; set; }
        public bool? Activo { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? Imagen { get; set; }
        public string? ImagenTipo { get; set; }
        public HotelDto() { }
        public HotelDto(int Id, string Nombre, string Ciudad, 
            string Pais, string? Direccion, string? Telefono, 
            string? Email, decimal Calificacion, sbyte? Estrellas, 
            decimal? PrecioNoche, string? Descripcion,
            bool? Activo, DateTime? CreatedAt, DateTime? UpdatedAt,
            string? Imagen, string? ImagenTipo)
        {
            this.Id = Id;
            this.Nombre = Nombre;
            this.Ciudad = Ciudad;
            this.Pais = Pais;
            this.Direccion = Direccion;
            this.Telefono = Telefono;
            this.Email = Email;
            this.Calificacion = Calificacion;
            this.Estrellas = Estrellas;
            this.PrecioNoche = PrecioNoche;
            this.Descripcion = Descripcion;
            this.Activo = Activo;
            this.CreatedAt = CreatedAt;
            this.UpdatedAt = UpdatedAt;
            this.Imagen = Imagen;
            this.ImagenTipo = ImagenTipo;
        }
    }
}
