using System.Text.Json.Serialization;

namespace Meilisearch
{
    /// <summary>
    /// Search query for federated multi-index search
    /// </summary>
    public class FederatedSearchQuery : SearchQueryBase
    {
        /// <summary>
        /// Federated search options
        /// </summary>
        [JsonPropertyName("federationOptions")]
        public MultiSearchFederationOptions FederationOptions { get; set; }

        /// <summary>
        /// Gets or sets rankingScoreThreshold, a number between 0.0 and 1.0.
        /// </summary>
        /// <remarks>
        /// Federated search accepts the same per-query search parameters as a regular search, but this one was only
        /// available on <see cref="SearchQuery"/>, so a federated query could not set it.
        /// </remarks>
        [JsonPropertyName("rankingScoreThreshold")]
        public decimal? RankingScoreThreshold { get; set; }
    }
}
