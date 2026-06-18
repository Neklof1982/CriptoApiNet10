namespace CriptoApiNet10.Domain
{
    public class Crypto
    {
        public string Id { get; }
        public string Symbol { get; }
        public string Name { get; }

        private decimal _priceUsd;
        public decimal PriceUsd => _priceUsd;

        public Crypto(string id, string symbol, string name, decimal priceUsd)
        {
            Id = id;
            Symbol = symbol;
            Name = name;
            _priceUsd = priceUsd;
        }

        /// <summary>
        /// Aplica una variación aleatoria al precio en USD de la criptomoneda dentro del rango especificado.
        /// </summary>
        /// <param name="minPercent"></param> Porcentaje mínimo de variación (por ejemplo, -0.05 para una disminución del 5%).
        /// <param name="maxPercent"></param> Porcentaje máximo de variación (por ejemplo, 0.05 para un aumento del 5%).
        /// <param name="random"></param> Instancia de Random para generar la variación aleatoria.
        public void ApplyRandomPriceVariation(decimal minPercent, decimal maxPercent, Random random)
        {
            // Validar que los porcentajes estén en el rango correcto
            var range = (double)(maxPercent - minPercent);
            var value = (decimal)(random.NextDouble() * range ) + minPercent;

            // Calcular el nuevo precio aplicando la variación
            var newPrice = _priceUsd * (1 + value);

            if (newPrice <= 0)
                return;

            _priceUsd = decimal.Round(newPrice, 2);
        }
    }
}
