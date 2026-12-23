using System.Text.Json;
using System.Text.Json.Serialization;

using Meilisearch.Converters;

namespace Meilisearch
{
    /// <summary>
    /// Federation options in federated multi-index search
    /// </summary>
    public class MultiSearchFederationOptions
    {
        /// <summary>
        /// Number of documents to skip.
        /// When null, the value is not sent and Meilisearch uses its default offset.
        /// </summary>
        [JsonPropertyName("offset")]
        public int? Offset { get; set; }

        /// <summary>
        /// Maximum number of documents returned.
        /// When null, the value is not sent and Meilisearch uses its default limit.
        /// </summary>
        [JsonPropertyName("limit")]
        public int? Limit { get; set; }

        /// <summary>
        /// Attribute whose values must be unique across the returned documents.
        /// </summary>
        /// <remarks>Available ONLY with Meilisearch v1.40 and newer.</remarks>
        [JsonPropertyName("distinct")]
        public string Distinct { get; set; }
    }
}
