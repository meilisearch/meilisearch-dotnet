using System.Collections.Generic;
using System.Text.Json;

using Xunit;

namespace Meilisearch.Tests
{
    public class OptionalFieldsSerializationTests
    {
        private static string Serialize(object value) =>
            JsonSerializer.Serialize(value, Constants.JsonSerializerOptionsRemoveNulls);

        [Fact]
        public void SearchQuerySendsShowPerformanceDetailsWhenSet()
        {
            Assert.Contains("\"showPerformanceDetails\":true", Serialize(new SearchQuery { ShowPerformanceDetails = true }));
        }

        [Fact]
        public void SearchQueryOmitsShowPerformanceDetailsWhenUnset()
        {
            Assert.DoesNotContain("showPerformanceDetails", Serialize(new SearchQuery()));
        }

        [Fact]
        public void SimilarDocumentsQuerySendsShowPerformanceDetailsWhenSet()
        {
            Assert.Contains("\"showPerformanceDetails\":true", Serialize(new SimilarDocumentsQuery("1") { ShowPerformanceDetails = true }));
        }

        [Fact]
        public void SearchResultKeepsPerformanceDetailsRaw()
        {
            const string json = "{\"hits\":[],\"offset\":0,\"limit\":20,\"estimatedTotalHits\":0,\"facetDistribution\":{},\"processingTimeMs\":1,\"query\":\"q\",\"_matchesPosition\":{},\"facetStats\":{},\"indexUid\":\"movies\",\"performanceDetails\":{\"totalTimeMs\":1}}";

            var result = JsonSerializer.Deserialize<SearchResult<JsonDocument>>(json);

            Assert.NotNull(result.PerformanceDetails);
            Assert.Equal(1, result.PerformanceDetails.Value.GetProperty("totalTimeMs").GetInt32());
        }

        [Fact]
        public void FacetingWithoutMaxValuesPerFacetDoesNotSendIt()
        {
            var faceting = new Faceting
            {
                SortFacetValuesBy = new Dictionary<string, SortFacetValuesByType> { ["*"] = SortFacetValuesByType.Count }
            };

            Assert.Equal("{\"sortFacetValuesBy\":{\"*\":\"count\"}}", Serialize(faceting));
        }

        [Fact]
        public void FacetingWithMaxValuesPerFacetSendsIt()
        {
            Assert.Equal("{\"maxValuesPerFacet\":0}", Serialize(new Faceting { MaxValuesPerFacet = 0 }));
        }

        [Fact]
        public void EmbedderWithoutSourceDoesNotSendIt()
        {
            Assert.Equal("{\"binaryQuantized\":true}", Serialize(new Embedder { BinaryQuantized = true }));
        }

        [Fact]
        public void EmbedderWithSourceSendsIt()
        {
            var embedder = new Embedder { Source = EmbedderSource.UserProvided, Dimensions = 3 };

            Assert.Equal("{\"source\":\"userProvided\",\"dimensions\":3}", Serialize(embedder));
        }

        [Fact]
        public void EmbedderSourceIsDeserialized()
        {
            var embedder = JsonSerializer.Deserialize<Embedder>("{\"source\":\"huggingFace\"}");

            Assert.Equal(EmbedderSource.HuggingFace, embedder.Source);
        }

        [Fact]
        public void HybridSearchWithoutSemanticRatioDoesNotSendIt()
        {
            Assert.Equal("{\"embedder\":\"manual\"}", Serialize(new HybridSearch { Embedder = "manual" }));
        }

        [Fact]
        public void HybridSearchWithSemanticRatioSendsIt()
        {
            var hybrid = new HybridSearch { Embedder = "manual", SemanticRatio = 0 };

            Assert.Equal("{\"embedder\":\"manual\",\"semanticRatio\":0}", Serialize(hybrid));
        }
    }
}
