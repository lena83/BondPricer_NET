using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BondsData
{
    public class EfBondLoader : IBondLoader
    {
        private readonly BondsDbContext _db;

        public EfBondLoader(BondsDbContext db)
        {
            _db = db;
        }

        public async Task<List<Bond>> LoadBondsAsync()
        {
            return await _db.Bonds.AsNoTracking().ToListAsync();
        }
    }
}
