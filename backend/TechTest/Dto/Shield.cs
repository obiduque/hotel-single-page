namespace TechTest.Dto
{
    using Microsoft.IdentityModel.Tokens;
    using System.ComponentModel;
    using System.Globalization;
    using System.Net;
    using System.Net.Mail;
    using System.Text;
    using System.Text.RegularExpressions;
    using TechTest.Dto.Validators;

    public static class Shield
    {
        private const int MaxEntrada = 70_000;
        private static readonly TimeSpan Limite = TimeSpan.FromMilliseconds(250);
        private const RegexOptions Op = RegexOptions.Compiled | RegexOptions.CultureInvariant;

        private static readonly Regex ScriptStyle =
        new(@"<(script|style)\b[^>]*>.*?</\1\s*>", Op | RegexOptions.IgnoreCase | RegexOptions.Singleline, Limite);
        private static readonly Regex Etiquetas = new(@"<[^>]*>", Op, Limite);
        private static readonly Regex Espacios = new(@"\s+", Op, Limite);
        private static readonly Regex EspaciosLinea = new(@"[ \t]+", Op, Limite);
        private static readonly Regex SaltosMultiples = new(@"\n{3,}", Op, Limite);

        // Listas blancas (lo que sí se permite)
        private static readonly Regex NombreOk = new(@"^[\p{L}\p{N}][\p{L}\p{N} .,'’&()\-/#°]*$", Op, Limite);
        private static readonly Regex LugarOk = new(@"^\p{L}[\p{L} .,'’()\-]*$", Op, Limite);
        private static readonly Regex DireccionOk = new(@"^[\p{L}\p{N}][\p{L}\p{N} .,'’#°/()\-]*$", Op, Limite);
        private static void Sanitizar(HotelDto dto, bool esActualizacion)
        {
            dto.Nombre = Limpiar(dto.Nombre) ?? string.Empty;
            dto.Ciudad = Limpiar(dto.Ciudad) ?? string.Empty;
            dto.Pais = Limpiar(dto.Pais) ?? string.Empty;
            dto.Direccion = Limpiar(dto.Direccion);
            dto.Telefono = NormalizarTelefono(dto.Telefono);
            dto.Email = Limpiar(dto.Email)?.ToLowerInvariant();
            dto.Descripcion = Limpiar(dto.Descripcion, permitirSaltos: true);

            dto.CreatedAt = null;
            dto.UpdatedAt = DateTime.Now;

            if (!esActualizacion)
            {
                dto.Id = 0;
                dto.Activo = true;
            }
        }
        private static string? Limpiar(string? valor, bool permitirSaltos = false)
        {
            if (valor is null) return null;
            if (valor.Length > MaxEntrada) valor = valor[..MaxEntrada];

            valor = WebUtility.HtmlDecode(valor);        // atrapa &lt;script&gt; y similares
            valor = ScriptStyle.Replace(valor, " ");     // elimina bloques <script> y <style> con su contenido
            valor = Etiquetas.Replace(valor, string.Empty);
            valor = valor.Replace("<", string.Empty).Replace(">", string.Empty);
            valor = QuitarCaracteresInvalidos(valor, permitirSaltos);
            valor = valor.Normalize(NormalizationForm.FormC);

            if (permitirSaltos)
            {
                valor = valor.Replace("\r\n", "\n").Replace('\r', '\n');
                valor = EspaciosLinea.Replace(valor, " ");
                valor = string.Join("\n", valor.Split('\n').Select(l => l.Trim()));
                valor = SaltosMultiples.Replace(valor, "\n\n");
            }
            else
            {
                valor = Espacios.Replace(valor, " ");
            }

            valor = valor.Trim();
            return valor.Length == 0 ? null : valor;
        }
        private static string QuitarCaracteresInvalidos(string valor, bool permitirSaltos)
        {
            var sb = new StringBuilder(valor.Length);

            for (int i = 0; i < valor.Length; i++)
            {
                char c = valor[i];

                // Pares sustitutos válidos (emojis, caracteres raros): se conservan; los sueltos se descartan
                if (char.IsHighSurrogate(c) && i + 1 < valor.Length && char.IsLowSurrogate(valor[i + 1]))
                {
                    sb.Append(c).Append(valor[++i]);
                    continue;
                }
                if (char.IsSurrogate(c)) continue;

                if (c is '\n' or '\r' or '\t')
                {
                    sb.Append(permitirSaltos || c == '\t' ? (c == '\t' ? ' ' : c) : ' ');
                    continue;
                }

                switch (char.GetUnicodeCategory(c))
                {
                    case UnicodeCategory.Control:             // NUL, ESC, etc.
                    case UnicodeCategory.Format:              // ancho cero, marcas bidireccionales
                    case UnicodeCategory.PrivateUse:
                    case UnicodeCategory.OtherNotAssigned:
                        continue;
                    case UnicodeCategory.LineSeparator:
                    case UnicodeCategory.ParagraphSeparator:
                        sb.Append(' ');
                        continue;
                    default:
                        sb.Append(c);
                        break;
                }
            }

            return sb.ToString();
        }
        private static string? NormalizarTelefono(string? raw)
        {
            var limpio = Limpiar(raw);
            if (limpio is null) return null;

            var digitos = new string(limpio.Where(char.IsAsciiDigit).ToArray());
            var conMas = limpio.TrimStart('(', ' ').StartsWith('+');
            return (conMas ? "+" : string.Empty) + digitos;
        }
        public static ResultadoValidacion<HotelDto> Procesar(HotelDto? dto, bool esActualizacion = false)
        {
            var r = new ResultadoValidacion<HotelDto> { Valor = dto };

            if (dto is null)
            {
                r.Agregar("hotel", "El cuerpo de la solicitud es obligatorio.");
                return r;
            }

            Sanitizar(dto, esActualizacion);
            return r;
        }
    }
}
