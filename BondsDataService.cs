using BondsData;
using System.Linq;
using Bp = BondsData.BondPricer;

namespace BondPricer
{
    public class BondsDataService : IBondsDataService
    {
        private readonly IBondLoader _bondLoader;
        private readonly Lazy<Task<List<Bond>>> _bondsLazy;
        public BondsDataService(IBondLoader bondLoader)
        {
            _bondLoader = bondLoader;
            _bondsLazy = new Lazy<Task<List<Bond>>>(() => _bondLoader.LoadBondsAsync());
        }

        public Task<List<Bond>> GetBondsAsync() => _bondsLazy.Value;

        public async Task<BondPriceDto?> GetPricesAsync(string isin, DateTime settlementDate)
        {
            var bonds = await GetBondsAsync();

            if (bonds == null)
            {
                return null;
            }

            var bond = bonds.FirstOrDefault(b => b.Isin == isin);

            BondsScheduler scheduler = new BondsScheduler(bond);
            var paymentSchedule = scheduler.BuildSchedule(); // or injected schedule service
            Bp bp = new Bp(bond, settlementDate);
            var dirty = bp.DirtyPrice();
            var accrued = bp.AccruedInterest();
            var clean = dirty - accrued;

            var dto = new BondPriceDto
            {
                Isin = isin,
                SettlementDate = settlementDate,
                CleanPrice = clean,
                DirtyPrice = dirty,
                AccruedInterest = accrued
            };

            return dto;


        }
    }

}
