using BondsData;
using Microsoft.AspNetCore.Mvc;

namespace BondPricer.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class BondsController : ControllerBase
    {
       

        private readonly ILogger<BondsController> _logger;
        private readonly IBondsDataService _bondDataService;

        public BondsController(ILogger<BondsController> logger, IBondsDataService bondDataService)
        {
            _logger = logger;
            _bondDataService = bondDataService;
        }

        [HttpGet("{isin}/prices")]
        public async Task<ActionResult<BondPriceDto>> GetBondPrices( string isin, [FromQuery] DateTime settlementDate)
        {
            var result = await _bondDataService.GetPricesAsync(isin, settlementDate);

            if (result is null)
                return NotFound($"Bond with ISIN '{isin}' not found.");

            return Ok(result);
        }
    }
}
