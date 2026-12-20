using System;
using System.Collections.Generic;

namespace TechTest.Data.Models;

public partial class TbHotel
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string Ciudad { get; set; } = null!;

    public string Pais { get; set; } = null!;

    public string? Direccion { get; set; }

    public string? Telefono { get; set; }

    public string? Email { get; set; }

    public decimal Calificacion { get; set; }

    public sbyte? Estrellas { get; set; }

    public decimal? PrecioNoche { get; set; }

    public string? Descripcion { get; set; }

    public string? Imagen { get; set; }

    public string? ImagenTipo { get; set; }

    public bool? Activo { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
