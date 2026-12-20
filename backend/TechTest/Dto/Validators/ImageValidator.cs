namespace TechTest.Dto.Validators
{
    public record ImagenValidada(byte[] Bytes, string ContentType);

    public static class ImageValidator
    {
        public const int MaxBytes = 400 * 1024;

        public static async Task<(ImagenValidada? Imagen, string? Error)> ValidarAsync(IFormFile? archivo)
        {
            if (archivo is null || archivo.Length == 0)
                return (null, "Debe adjuntar una imagen.");

            if (archivo.Length > MaxBytes)
                return (null, "La imagen no puede superar 400 KB.");

            using var ms = new MemoryStream();
            await archivo.CopyToAsync(ms);
            var bytes = ms.ToArray();

            if (bytes.Length > MaxBytes)
                return (null, "La imagen no puede superar 400 KB.");

            var tipo = DetectarTipo(bytes);
            if (tipo is null)
                return (null, "Formato no permitido. Use JPG, PNG o WebP.");

            return (new ImagenValidada(bytes, tipo), null);
        }

        private static string? DetectarTipo(byte[] b)
        {
            // JPEG: FF D8 FF
            if (b.Length >= 3 && b[0] == 0xFF && b[1] == 0xD8 && b[2] == 0xFF)
                return "image/jpeg";

            // PNG: 89 50 4E 47 0D 0A 1A 0A
            if (b.Length >= 8 && b[0] == 0x89 && b[1] == 0x50 && b[2] == 0x4E && b[3] == 0x47
                              && b[4] == 0x0D && b[5] == 0x0A && b[6] == 0x1A && b[7] == 0x0A)
                return "image/png";

            // WebP: "RIFF" .... "WEBP"
            if (b.Length >= 12
                && b[0] == 'R' && b[1] == 'I' && b[2] == 'F' && b[3] == 'F'
                && b[8] == 'W' && b[9] == 'E' && b[10] == 'B' && b[11] == 'P')
                return "image/webp";

            return null;
        }
    }
}
