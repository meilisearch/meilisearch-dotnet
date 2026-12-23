using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Meilisearch
{
    /// <summary>
    /// Wrapper for the stats of all indexes whose sizes are formatted by Meilisearch, such as "19.64 MiB".
    /// </summary>
    public class HumanReadableStats
    {
        public HumanReadableStats(string databaseSize, DateTime? lastUpdate, IReadOnlyDictionary<string, HumanReadableIndexStats> indexes, string usedDatabaseSize)
        {
            DatabaseSize = databaseSize;
            LastUpdate = lastUpdate;
            Indexes = indexes;
            UsedDatabaseSize = usedDatabaseSize;
        }

        /// <summary>
        /// Gets database size.
        /// </summary>
        [JsonPropertyName("databaseSize")]
        public string DatabaseSize { get; }

        /// <summary>
        /// Gets the total space used by the data stored in Meilisearch.
        /// </summary>
        [JsonPropertyName("usedDatabaseSize")]
        public string UsedDatabaseSize { get; }

        /// <summary>
        /// Gets last update timestamp.
        /// </summary>
        [JsonPropertyName("lastUpdate")]
        public DateTime? LastUpdate { get; }

        /// <summary>
        /// Gets index stats.
        /// </summary>
        [JsonPropertyName("indexes")]
        public IReadOnlyDictionary<string, HumanReadableIndexStats> Indexes { get; }
    }
}
