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
        public void FederationOptionsWithFacetsByIndexSendsIt()
        {
            var options = new MultiSearchFederationOptions
            {
                FacetsByIndex = new Dictionary<string, IEnumerable<string>>
                {
                    ["movies"] = new[] { "genres", "rating" }
                }
            };

            Assert.Equal("{\"offset\":0,\"limit\":0,\"facetsByIndex\":{\"movies\":[\"genres\",\"rating\"]}}", Serialize(options));
        }

        [Fact]
        public void FederationOptionsWithMergeFacetsSendsIt()
        {
            var options = new MultiSearchFederationOptions
            {
                MergeFacets = new MergeFacets { MaxValuesPerFacet = 10 }
            };

            Assert.Equal("{\"offset\":0,\"limit\":0,\"mergeFacets\":{\"maxValuesPerFacet\":10}}", Serialize(options));
        }

        [Fact]
        public void FederatedQueryDoesNotSendUnsetFederationOptionsAsNull()
        {
            var query = new FederatedMultiSearchQuery { Queries = new List<FederatedSearchQuery>() };
            query.FederationOptions.FacetsByIndex = new Dictionary<string, IEnumerable<string>> { ["movies"] = new[] { "genres" } };

            var json = Serialize(query);

            Assert.Equal("{\"queries\":[],\"federation\":{\"offset\":0,\"limit\":0,\"facetsByIndex\":{\"movies\":[\"genres\"]}}}", json);
        }

        [Fact]
        public void FederatedQueryKeepsTheEmptyFederationObject()
        {
            Assert.Equal("{\"federation\":{}}", Serialize(new FederatedMultiSearchQuery()));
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
