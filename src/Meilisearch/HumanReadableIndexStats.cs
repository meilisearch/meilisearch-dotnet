using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Meilisearch
{
    /// <summary>
    /// Wrapper for index stats whose sizes are formatted by Meilisearch, such as "19.64 MiB".
    /// </summary>
    public class HumanReadableIndexStats
    {
        public HumanReadableIndexStats(int numberOfDocuments, bool isIndexing, IReadOnlyDictionary<string, int> fieldDistribution, string rawDocumentDbSize, string avgDocumentSize, int numberOfEmbeddedDocuments, int numberOfEmbeddings, IReadOnlyDictionary<string, string> internalDatabaseSizes)
        {
            NumberOfDocuments = numberOfDocuments;
            IsIndexing = isIndexing;
            FieldDistribution = fieldDistribution;
            RawDocumentDbSize = rawDocumentDbSize;
            AvgDocumentSize = avgDocumentSize;
            NumberOfEmbeddedDocuments = numberOfEmbeddedDocuments;
            NumberOfEmbeddings = numberOfEmbeddings;
            InternalDatabaseSizes = internalDatabaseSizes;
        }

        /// <summary>
        /// Gets the total number of documents.
        /// </summary>
        [JsonPropertyName("numberOfDocuments")]
        public int NumberOfDocuments { get; }

        /// <summary>
        /// Gets a value indicating whether the index is currently indexing.
        /// </summary>
        [JsonPropertyName("isIndexing")]
        public bool IsIndexing { get; }

        /// <summary>
        /// Gets field distribution.
        /// </summary>
        [JsonPropertyName("fieldDistribution")]
        public IReadOnlyDictionary<string, int> FieldDistribution { get; }

        /// <summary>
        /// Gets the total size of the documents stored in Meilisearch.
        /// </summary>
        [JsonPropertyName("rawDocumentDbSize")]
        public string RawDocumentDbSize { get; }

        /// <summary>
        /// Gets the total size of the documents stored in Meilisearch divided by the number of documents.
        /// </summary>
        [JsonPropertyName("avgDocumentSize")]
        public string AvgDocumentSize { get; }

        /// <summary>
        /// Gets the number of documents in the index that contain at least one embedded representation.
        /// </summary>
        [JsonPropertyName("numberOfEmbeddedDocuments")]
        public int NumberOfEmbeddedDocuments { get; }

        /// <summary>
        /// Gets the total number of embeddings in the index.
        /// </summary>
        [JsonPropertyName("numberOfEmbeddings")]
        public int NumberOfEmbeddings { get; }

        /// <summary>
        /// Gets the size of each internal database, by name. The names can change between Meilisearch versions.
        /// Null unless requested with <see cref="QueryParameters.StatsQuery.ShowInternalDatabaseSizes"/>.
        /// </summary>
        [JsonPropertyName("internalDatabaseSizes")]
        public IReadOnlyDictionary<string, string> InternalDatabaseSizes { get; }
    }
}
