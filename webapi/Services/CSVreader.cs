using CsvHelper.Configuration;
using CsvHelper;
using System.Globalization;
using webapi.Data.Entities;
using webapi.Exceptions;

namespace webapi.Services
{
    public class CSVreader
    {
        public CSVreader() { }

        public virtual IEnumerable<T> ReadCSV<T>(string filename)
        {
            try
            {
                using var streamReader = new StreamReader(filename);
                var config = new CsvConfiguration(CultureInfo.InvariantCulture) { Delimiter = ";", Mode = CsvMode.NoEscape, MissingFieldFound = null };
                List<T> records;
                using (var csvReader = new CsvReader(streamReader, config))
                {
                    records = csvReader.GetRecords<T>().ToList();
                }

                return records;
            }
            catch (Exception e)
            {
                throw new ReadFeatureExtractionException("Could not read the file", e);
            }
        }
    }
}
