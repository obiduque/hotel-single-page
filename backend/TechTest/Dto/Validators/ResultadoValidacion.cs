namespace TechTest.Dto.Validators
{
    public class ResultadoValidacion<T>
    {
        private readonly Dictionary<string, List<string>> _errores = new();

        public T? Valor { get; init; }
        public bool EsValido => _errores.Count == 0;

        public IDictionary<string, string[]> Errores =>
            _errores.ToDictionary(e => e.Key, e => e.Value.ToArray());

        public void Agregar(string campo, string mensaje)
        {
            if (!_errores.TryGetValue(campo, out var lista))
                _errores[campo] = lista = new List<string>();
            lista.Add(mensaje);
        }
    }
}
