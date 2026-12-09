using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

using Meilisearch.Converters;
using Meilisearch.QueryParameters;

using Xunit;

namespace Meilisearch.Tests
{
    public class ConvertersTests
    {
        private static readonly JsonSerializerOptions RemoveNulls = Constants.JsonSerializerOptionsRemoveNulls;
        private static readonly JsonSerializerOptions WriteNulls = Constants.JsonSerializerOptionsWriteNulls;

        [Fact]
        public void OptionalWritesOnlyProvidedValues()
        {
            var patch = new PatchDynamicSearchRule { Description = "desc", Precedence = (ulong?)null };

            var json = JsonSerializer.Serialize(patch, RemoveNulls);

            Assert.Equal("{\"description\":\"desc\",\"precedence\":null}", json);
        }

        [Fact]
        public void OptionalReadsProvidedValues()
        {
            var patch = JsonSerializer.Deserialize<PatchDynamicSearchRule>("{\"description\":\"desc\",\"active\":true}", WriteNulls);

            Assert.True(patch.Description.HasValue);
            Assert.Equal("desc", patch.Description.Value);
            Assert.True(patch.Active.HasValue);
            Assert.True(patch.Active.Value);
            Assert.False(patch.Actions.HasValue);
            Assert.False(patch.Conditions.HasValue);
        }

        [Fact]
        public void OptionalEqualityDistinguishesUnsetFromDefault()
        {
            Assert.Equal(Optional<bool?>.None, default(Optional<bool?>));
            Assert.NotEqual(Optional<bool?>.None, (Optional<bool?>)(bool?)null);
            Assert.Equal((Optional<string>)"a", (Optional<string>)"a");
        }

        [Fact]
        public void FederationOptionsAlwaysWritten()
        {
            var empty = new FederatedMultiSearchQuery { Queries = new List<FederatedSearchQuery>() };
            var withLimit = new FederatedMultiSearchQuery { Queries = new List<FederatedSearchQuery>(), FederationOptions = new MultiSearchFederationOptions { Limit = 5 } };

            Assert.Equal("{\"queries\":[],\"federation\":{}}", JsonSerializer.Serialize(empty, RemoveNulls));
            Assert.Equal("{\"queries\":[],\"federation\":{\"offset\":0,\"limit\":5}}", JsonSerializer.Serialize(withLimit, RemoveNulls));
        }

        public static IEnumerable<object[]> UntypedValues()
        {
            yield return new object[] { "genre = action", "\"genre = action\"" };
            yield return new object[] { new[] { "a", "b" }, "[\"a\",\"b\"]" };
            yield return new object[] { new[] { new[] { "a", "b" }, new[] { "c" } }, "[[\"a\",\"b\"],[\"c\"]]" };
            yield return new object[] { new List<string> { "a" }.Select(x => x + "!"), "[\"a!\"]" };
            yield return new object[] { new Dictionary<string, object> { ["k"] = 1, ["n"] = new Dictionary<string, string> { ["x"] = "y" } }, "{\"k\":1,\"n\":{\"x\":\"y\"}}" };
            yield return new object[] { JsonDocument.Parse("{\"a\":[1,2.5,true,null]}").RootElement, "{\"a\":[1,2.5,true,null]}" };
            yield return new object[] { 42L, "42" };
            yield return new object[] { false, "false" };
        }

        [Theory]
        [MemberData(nameof(UntypedValues))]
        public void UntypedValuesSerialize(object value, string expected)
        {
            Assert.Equal(expected, WriteUntyped(value));
        }

        [Fact]
        public void UntypedRejectsUnsupportedTypes()
        {
            Assert.Throws<JsonException>(() => WriteUntyped(new Movie { Id = "1" }));
        }

        private static string WriteUntyped(object value)
        {
            using (var stream = new MemoryStream())
            {
                using (var writer = new Utf8JsonWriter(stream))
                {
                    UntypedJsonConverter.WriteValue(writer, value, RemoveNulls);
                }

                return Encoding.UTF8.GetString(stream.ToArray());
            }
        }

        [Fact]
        public void TaskDetailsReadTypedFieldsAndKeepUnknownOnes()
        {
            var json = "{\"taskUid\":1,\"indexUid\":\"movies\",\"status\":\"succeeded\",\"type\":\"documentAdditionOrUpdate\"," +
                       "\"details\":{\"receivedDocuments\":3,\"indexedDocuments\":null,\"nested\":{\"a\":\"b\"}},\"enqueuedAt\":\"2024-01-01T00:00:00Z\"}";

            var task = JsonSerializer.Deserialize<TaskInfo>(json, WriteNulls);

            Assert.Equal(TaskInfoStatus.Succeeded, task.Status);
            Assert.Equal(TaskInfoType.DocumentAdditionOrUpdate, task.Type);
            Assert.Equal(3, task.Details.ReceivedDocuments);
            Assert.Null(task.Details.IndexedDocuments);
            Assert.Equal("b", task.Details.AdditionalProperties["nested"].GetProperty("a").GetString());
        }

        [Fact]
        public void TaskDetailsReadSettingsSwapsExportsRulesAndContext()
        {
            var json = "{\"rankingRules\":[\"words\",\"typo\"],\"distinctAttribute\":\"sku\"," +
                       "\"swaps\":[{\"indexes\":[\"a\",\"b\"],\"rename\":true}]," +
                       "\"indexes\":{\"movies*\":{\"filter\":42,\"overrideSettings\":true,\"matchedDocuments\":7}}," +
                       "\"rule\":{\"description\":\"promo\",\"actions\":{\"scale\":[{\"filter\":[\"genre = SF\"],\"weight\":2.0}]}}," +
                       "\"context\":{\"limit\":5}}";

            var details = JsonSerializer.Deserialize<TaskDetails>(json, WriteNulls);

            Assert.Equal(new[] { "words", "typo" }, details.RankingRules);
            Assert.Equal("sku", details.DistinctAttribute);
            Assert.Equal(new[] { "a", "b" }, details.Swaps.Single().Indexes);
            Assert.True(details.Swaps.Single().Rename);
            Assert.Equal(42, details.Indexes["movies*"].Filter.Value.GetInt32());
            Assert.True(details.Indexes["movies*"].OverrideSettings);
            Assert.Equal(7, details.Indexes["movies*"].MatchedDocuments);
            Assert.Equal("promo", details.Rule.Description.Value);
            Assert.Equal("[\"genre = SF\"]", details.Rule.Actions.Value.Scale.Single().Filter.ToString());
            Assert.Equal(5, Assert.IsType<JsonElement>(details.Context["limit"]).GetInt32());
            Assert.Null(details.AdditionalProperties);
        }

        [Fact]
        public void EmbedderRequestTemplateRoundTrips()
        {
            var embedder = new Embedder
            {
                Source = EmbedderSource.Rest,
                Request = new Dictionary<string, object> { ["model"] = "m", ["input"] = new[] { "{{text}}", "{{..}}" } },
            };

            var json = JsonSerializer.Serialize(embedder, RemoveNulls);
            var back = JsonSerializer.Deserialize<Embedder>(json, WriteNulls);

            Assert.Contains("\"request\":{\"model\":\"m\",\"input\":[\"{{text}}\",\"{{..}}\"]}", json);
            Assert.Equal("m", Assert.IsType<JsonElement>(back.Request["model"]).GetString());
        }

        [Fact]
        public void TaskResourceReadsCompositeEmbedderSettings()
        {
            var json = "{\"uid\":1,\"indexUid\":\"movies\",\"status\":\"succeeded\",\"type\":\"settingsUpdate\"," +
                       "\"details\":{\"embedders\":{\"c\":{\"source\":\"composite\"," +
                       "\"searchEmbedder\":{\"source\":\"huggingFace\",\"model\":\"m\"}," +
                       "\"indexingEmbedder\":{\"source\":\"rest\",\"dimensions\":3}}}},\"enqueuedAt\":\"2024-01-01T00:00:00Z\"}";

            var task = JsonSerializer.Deserialize<TaskResource>(json, WriteNulls);

            var embedder = task.Details.Embedders["c"];
            Assert.Equal(EmbedderSource.Composite, embedder.Source);
            Assert.Equal(EmbedderSource.HuggingFace, embedder.SearchEmbedder.Source);
            Assert.Equal("m", embedder.SearchEmbedder.Model);
            Assert.Equal(EmbedderSource.Rest, embedder.IndexingEmbedder.Source);
            Assert.Equal(3, embedder.IndexingEmbedder.Dimensions);
        }

        [Fact]
        public void CompositeEmbedderWritesNestedEmbedders()
        {
            var embedder = new Embedder
            {
                Source = EmbedderSource.Composite,
                SearchEmbedder = new Embedder { Source = EmbedderSource.UserProvided, Dimensions = 3 },
                IndexingEmbedder = new Embedder { Source = EmbedderSource.UserProvided, Dimensions = 3 },
            };

            var json = JsonSerializer.Serialize(embedder, RemoveNulls);

            Assert.Equal("{\"source\":\"composite\",\"searchEmbedder\":{\"source\":\"userProvided\",\"dimensions\":3}," +
                         "\"indexingEmbedder\":{\"source\":\"userProvided\",\"dimensions\":3}}", json);
        }

        [Fact]
        public void DocumentPropertiesMayDifferOnlyByCase()
        {
            var document = new CaseVariantDocument { Lower = "a", Upper = "b" };

            Assert.Equal("{\"code\":\"a\",\"Code\":\"b\"}", JsonSerializer.Serialize(document, RemoveNulls));
            Assert.Equal("{\"code\":\"a\",\"Code\":\"b\"}", JsonSerializer.Serialize(document, WriteNulls));
        }

        private class CaseVariantDocument
        {
            [JsonPropertyName("code")]
            public string Lower { get; set; }

            [JsonPropertyName("Code")]
            public string Upper { get; set; }
        }

        [Fact]
        public void TenantTokenRulesSerializeWithoutReflection()
        {
            var dictionary = new TenantTokenRules(new Dictionary<string, object> { ["*"] = new Dictionary<string, object> { ["filter"] = "tag = Tale" } });
            var array = new TenantTokenRules(new[] { "books" });

            Assert.Equal("{\"*\":{\"filter\":\"tag = Tale\"}}", dictionary.ToJson());
            Assert.Equal("[\"books\"]", array.ToJson());
        }

        [Fact]
        public void TypedTenantTokenRulesWriteFiltersAndNulls()
        {
            var rules = new TenantTokenRules(new Dictionary<string, TenantTokenIndexRules>
            {
                ["books"] = new TenantTokenIndexRules { Filter = new[] { "tag = Tale", "year = 2000" } },
                ["movies"] = new TenantTokenIndexRules(),
                ["*"] = null,
            });

            Assert.Equal("{\"books\":{\"filter\":[\"tag = Tale\",\"year = 2000\"]},\"movies\":{},\"*\":null}", rules.ToJson());
        }

        [Fact]
        public void KeyActionsRoundTripDotCase()
        {
            var key = new Key { Actions = new[] { KeyAction.DocumentsAdd, KeyAction.All, KeyAction.IndexesGet } };

            var json = JsonSerializer.Serialize(key, RemoveNulls);
            var back = JsonSerializer.Deserialize<Key>(json, WriteNulls);

            Assert.Contains("\"actions\":[\"documents.add\",\"*\",\"indexes.get\"]", json);
            Assert.Equal(key.Actions, back.Actions);
            Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<Key>("{\"actions\":[\"documents.explode\"]}", WriteNulls));
        }

        public static TheoryData<KeyAction, string> KeyActionNames => new TheoryData<KeyAction, string>
        {
            { KeyAction.All, "*" },
            { KeyAction.AllGet, "*.get" },
            { KeyAction.ChatCompletions, "chatCompletions" },
            { KeyAction.Search, "search" },
            { KeyAction.DocumentsAll, "documents.*" },
            { KeyAction.DocumentsAdd, "documents.add" },
            { KeyAction.DocumentsGet, "documents.get" },
            { KeyAction.DocumentsDelete, "documents.delete" },
            { KeyAction.IndexesAll, "indexes.*" },
            { KeyAction.IndexesCreate, "indexes.create" },
            { KeyAction.IndexesGet, "indexes.get" },
            { KeyAction.IndexesUpdate, "indexes.update" },
            { KeyAction.IndexesDelete, "indexes.delete" },
            { KeyAction.TasksGet, "tasks.get" },
            { KeyAction.TasksCancel, "tasks.cancel" },
            { KeyAction.TasksDelete, "tasks.delete" },
            { KeyAction.SettingsAll, "settings.*" },
            { KeyAction.SettingsGet, "settings.get" },
            { KeyAction.SettingsUpdate, "settings.update" },
            { KeyAction.StatsGet, "stats.get" },
            { KeyAction.DumpsCreate, "dumps.create" },
            { KeyAction.Version, "version" },
#pragma warning disable CS0618 // KeysAll stays serializable for existing callers.
            { KeyAction.KeysAll, "keys.*" },
#pragma warning restore CS0618
            { KeyAction.KeysGet, "keys.get" },
            { KeyAction.KeysCreate, "keys.create" },
            { KeyAction.KeysUpdate, "keys.update" },
            { KeyAction.KeysDelete, "keys.delete" },
            { KeyAction.IndexesSwap, "indexes.swap" },
            { KeyAction.TasksAll, "tasks.*" },
            { KeyAction.StatsAll, "stats.*" },
            { KeyAction.MetricsAll, "metrics.*" },
            { KeyAction.MetricsGet, "metrics.get" },
            { KeyAction.DumpsAll, "dumps.*" },
            { KeyAction.SnapshotsAll, "snapshots.*" },
            { KeyAction.SnapshotsCreate, "snapshots.create" },
            { KeyAction.ExperimentalGet, "experimental.get" },
            { KeyAction.ExperimentalUpdate, "experimental.update" },
            { KeyAction.Export, "export" },
            { KeyAction.NetworkGet, "network.get" },
            { KeyAction.NetworkUpdate, "network.update" },
            { KeyAction.ChatsAll, "chats.*" },
            { KeyAction.ChatsGet, "chats.get" },
            { KeyAction.ChatsDelete, "chats.delete" },
            { KeyAction.ChatsSettingsAll, "chatsSettings.*" },
            { KeyAction.ChatsSettingsGet, "chatsSettings.get" },
            { KeyAction.ChatsSettingsUpdate, "chatsSettings.update" },
            { KeyAction.WebhooksGet, "webhooks.get" },
            { KeyAction.WebhooksUpdate, "webhooks.update" },
            { KeyAction.WebhooksDelete, "webhooks.delete" },
            { KeyAction.WebhooksCreate, "webhooks.create" },
            { KeyAction.WebhooksAll, "webhooks.*" },
            { KeyAction.IndexesCompact, "indexes.compact" },
            { KeyAction.FieldsPost, "fields.post" },
            { KeyAction.TasksCompact, "tasks.compact" },
            { KeyAction.DynamicSearchRulesGet, "dynamicSearchRules.get" },
            { KeyAction.DynamicSearchRulesCreate, "dynamicSearchRules.create" },
            { KeyAction.DynamicSearchRulesUpdate, "dynamicSearchRules.update" },
            { KeyAction.DynamicSearchRulesDelete, "dynamicSearchRules.delete" },
            { KeyAction.DynamicSearchRulesAll, "dynamicSearchRules.*" },
        };

        [Theory]
        [MemberData(nameof(KeyActionNames))]
        public void KeyActionUsesWireName(KeyAction action, string name)
        {
            var json = JsonSerializer.Serialize(action, RemoveNulls);

            Assert.Equal($"\"{name}\"", json);
            Assert.Equal(action, JsonSerializer.Deserialize<KeyAction>(json, WriteNulls));
        }

        [Fact]
        public void EveryKeyActionHasAWireName()
        {
            Assert.Equal(Enum.GetValues(typeof(KeyAction)).Length, KeyActionNames.Count());
        }

        [Fact]
        public void KeyActionReadsEscapedValuesAndRejectsInvalidInput()
        {
            Assert.Equal(KeyAction.DocumentsAdd, JsonSerializer.Deserialize<KeyAction>("\"documents\\u002eadd\"", WriteNulls));
            Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<KeyAction>("3", WriteNulls));
            Assert.Throws<JsonException>(() => JsonSerializer.Serialize((KeyAction)999, RemoveNulls));
        }

        [Fact]
        public void IndexAndTasksResultsUseExplicitPropertyNames()
        {
            var index = JsonSerializer.Deserialize<Index>("{\"uid\":\"movies\",\"primaryKey\":\"id\",\"createdAt\":\"2024-01-01T00:00:00Z\"}", WriteNulls);
            var tasks = JsonSerializer.Deserialize<TasksResults<IEnumerable<TaskResource>>>("{\"results\":[],\"limit\":20,\"from\":5,\"next\":null,\"total\":7}", WriteNulls);

            Assert.Equal("movies", index.Uid);
            Assert.Equal("id", index.PrimaryKey);
            Assert.Equal(new DateTimeOffset(2024, 1, 1, 0, 0, 0, TimeSpan.Zero), index.CreatedAt);
            Assert.Equal(5, tasks.From);
            Assert.Null(tasks.Next);
            Assert.Equal(7, tasks.Total);
            Assert.Equal("{\"uid\":\"movies\",\"primaryKey\":\"id\",\"createdAt\":\"2024-01-01T00:00:00+00:00\"}", JsonSerializer.Serialize(index, RemoveNulls));
        }
    }
}
