namespace Meilisearch.QueryParameters
{
    /// <summary>
    /// A class that handles the creation of a query string for Stats.
    /// </summary>
    public class StatsQuery
    {
        /// <summary>
        /// Gets or sets whether the size of each internal database is returned for every index.
        /// </summary>
        /// <remarks>Available ONLY with Meilisearch v1.44 and newer.</remarks>
        public bool? ShowInternalDatabaseSizes { get; set; }
    }
}
