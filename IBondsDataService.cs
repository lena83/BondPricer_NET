using BondsData;

namespace BondPricer
{
    public interface IBondsDataService
    {
        public Task<List<Bond>> GetBondsAsync();
        Task<BondPriceDto?> GetPricesAsync(string isin, DateTime settlementDate);
    }
}