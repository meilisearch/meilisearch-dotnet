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
        public void FederationWithOnlyDistinctDoesNotSendLimitAndOffset()
        {
            var query = new FederatedMultiSearchQuery
            {
                FederationOptions = new MultiSearchFederationOptions { Distinct = "genre" }
            };

            Assert.Equal("{\"federation\":{\"distinct\":\"genre\"}}", Serialize(query));
        }

        [Fact]
        public void FederationWithLimitAndOffsetSendsThem()
        {
            var query = new FederatedMultiSearchQuery
            {
                FederationOptions = new MultiSearchFederationOptions { Limit = 0, Offset = 0 }
            };

            Assert.Equal("{\"federation\":{\"offset\":0,\"limit\":0}}", Serialize(query));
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
