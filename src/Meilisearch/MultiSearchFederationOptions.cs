using System.Collections.Generic;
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
        /// Number of documents to skip
        /// </summary>
        [JsonPropertyName("offset")]
        public int Offset { get; set; }

        /// <summary>
        /// Maximum number of documents returned
        /// </summary>
        [JsonPropertyName("limit")]
        public int Limit { get; set; }

        /// <summary>
        /// Facets to return, per index uid, in the federated search results
        /// </summary>
        [JsonPropertyName("facetsByIndex")]
        public Dictionary<string, IEnumerable<string>> FacetsByIndex { get; set; }

        /// <summary>
        /// Options used to merge the facets of the federated search results
        /// </summary>
        [JsonPropertyName("mergeFacets")]
        public MergeFacets MergeFacets { get; set; }
    }
}
