namespace webapi.Data.Entities;

/// <summary>
/// Data entity object for the parse mrc2 csv file
/// </summary>
public class WordStatistics
{
    /// <summary>
    /// Data from the "fam" column in the mrc2.csv file
    /// </summary>
    /// <warning>Do not change this variable name, it breaks the parsing</warning>
    public int fam { get; set; }

    /// <summary>
    /// Data from the "aoa" column in the mrc2.csv file
    /// </summary>
    /// <warning>Do not change this variable name, it breaks the parsing</warning>
    public int aoa { get; set; }

    /// <summary>
    /// Data from the "word" column in the mrc2.csv file
    /// </summary>
    /// <warning>Do not change this variable name, it breaks the parsing</warning>
    public string word { get; set; }
}
