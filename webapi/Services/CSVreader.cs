using CsvHelper.Configuration;
using CsvHelper;
using System.Globalization;
using webapi.Exceptions;

namespace webapi.Services;

/// <summary>
/// Reader class for CSV files. By giving the correct DataModel for extracting from the columns
/// in the file, the specified rows can be read and put into an Enumerable.
/// </summary>
public class CSVreader
{
    /// <summary>
    /// Constructor for the CSV reader
    /// </summary>
    public CSVreader() { }

    /// <summary>
    /// Reads a CSV and gets the specified data form the given 
    /// </summary>
    /// <param name="filename">The filepath to the file that needs to be read</param>
    /// <typeparam name="T">DataType to read</typeparam>
    /// <returns>A list of the read datatypes</returns>
    /// <exception cref="ReadFeatureExtractionException">When the given file is not parseable, not found or the DataType is not valid</exception>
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