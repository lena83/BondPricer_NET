using CsvHelper;
using CsvHelper.Configuration;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BondsData
{
    public class CsvBondLoader : IBondLoader
    {
        public readonly string _filePath;
        
        public CsvBondLoader(string filePath) 
        {
            _filePath = filePath;
        }
        public async Task<List<Bond>> LoadBondsAsync()
        {
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = true,
            };
            using var reader = new StreamReader(_filePath);
            using var csv = new CsvReader(reader, config);

            csv.Context.RegisterClassMap<BondRecordMap>();
            var records = await csv.GetRecordsAsync<Bond>().ToListAsync();

            return records;
        }
    }
}
