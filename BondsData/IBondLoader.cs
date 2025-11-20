using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BondsData
{
    public interface IBondLoader
    {
        public Task<List<Bond>> LoadBondsAsync();
    }
}
