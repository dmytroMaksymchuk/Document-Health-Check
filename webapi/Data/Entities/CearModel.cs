namespace webapi.Data.Entities
{
    /// <summary>
    /// Data transfer object for the parsed cear.csv file
    /// </summary>
    public class CearModel
    {
        /// <summary>
        /// Data from the "Excerpt" column of the cear.csv file
        /// </summary>
        public string Excerpt { get; set; }

        /// <summary>
        /// Data form the "LexileBand" column of the cear.csv file
        /// </summary>
        public string LexileBand { get; set; }
    }
}
