namespace webapi.Data.Entities;

/// <summary>
/// Data entity object for the parsed cear.csv file
/// </summary>
public class ReadabilityStatistics {
    /// <summary>
    /// Data from the "Excerpt" column of the cear.csv file
    /// </summary>
    /// <warning>Do not change this variable name, it breaks the parsing</warning>
    public string Excerpt { get; set; }

    /// <summary>
    /// Data form the "LexileBand" column of the cear.csv file
    /// </summary>
    /// <warning>Do not change this variable name, it breaks the parsing</warning>
    public string LexileBand { get; set; }
}
