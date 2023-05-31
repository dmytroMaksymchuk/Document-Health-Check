namespace webapi.Data.Entities;

/// <summary>
/// Data transfer object for the parse mrc2 csv file
/// </summary>
public class Mrc2Model
{
    /// <summary>
    /// Data from the "fam" column in the mrc2.csv file
    /// </summary>
    public int Fam { get; set; }

    /// <summary>
    /// Data from the "aoa" column in the mrc2.csv file
    /// </summary>
    public int Aoa { get; set; }

    /// <summary>
    /// Data from the "word" column in the mrc2.csv file
    /// </summary>
    public string Word { get; set; }
}
