using System.Text.Json.Serialization;

namespace Meilisearch
{
    /// <summary>
    /// Options used to merge the facets of a federated multi-index search
    /// </summary>
    public class MergeFacets
    {
        /// <summary>
        /// Maximum number of facet values returned for each facet
        /// </summary>
        [JsonPropertyName("maxValuesPerFacet")]
        public int? MaxValuesPerFacet { get; set; }

        /// <summary>
        /// Whether the facet values are searchable
        /// </summary>
        [JsonPropertyName("facetSearch")]
        public bool? FacetSearch { get; set; }
    }
}
