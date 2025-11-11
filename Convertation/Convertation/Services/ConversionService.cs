using Convertation.Data;
using Convertation.Models;

namespace Convertation.Services
{
    public class ConversionService : IConversionService
    {
        private readonly FileDbContext _db;

        // Все курсы — сколько RUB в 1 единице валюты
        public static readonly Dictionary<string, decimal> StaticRates = new(StringComparer.OrdinalIgnoreCase)
        {
            { "RUB", 1.00m },     
            { "USD", 97.50m },    
            { "EUR", 106.26m },   
            { "GBP", 125.78m },   
            { "JPY", 0.65m },     
            { "CNY", 13.58m },   
            { "INR", 1.16m },     
            { "CAD", 70.14m },    
            { "AUD", 64.14m },    
            { "CHF", 113.22m },   
            { "BYN", 29.73m }     
        };

        public ConversionService(FileDbContext db)
        {
            _db = db;
        }

        public async Task<Conversion> ConvertAsync(ConversionRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.FromCurrency) ||
                string.IsNullOrWhiteSpace(request.ToCurrency) ||
                request.Amount <= 0)
            {
                throw new ArgumentException("Invalid conversion request.");
            }

            var from = request.FromCurrency.ToUpper();
            var to = request.ToCurrency.ToUpper();

            if (!StaticRates.TryGetValue(from, out decimal fromRate))
                throw new ArgumentException($"Currency '{from}' is not supported.");

            if (!StaticRates.TryGetValue(to, out decimal toRate))
                throw new ArgumentException($"Currency '{to}' is not supported.");


            decimal exchangeRate = fromRate / toRate;
            decimal result = request.Amount * exchangeRate;

            var conversion = new Conversion
            {
                Id = await _db.GetNextIdAsync(),
                FromCurrency = from,
                ToCurrency = to,
                Amount = request.Amount,
                Result = Math.Round(result, 6),
                ExchangeRate = Math.Round(exchangeRate, 6),
                Timestamp = DateTime.UtcNow
            };

            await _db.AddAsync(conversion);
            return conversion;
        }

        public Task<IEnumerable<Conversion>> GetAllAsync() =>
            Task.FromResult(_db.Conversions.AsEnumerable());

        public Task<Conversion?> GetByIdAsync(int id) =>
            Task.FromResult(_db.Conversions.FirstOrDefault(c => c.Id == id));
    }
}
