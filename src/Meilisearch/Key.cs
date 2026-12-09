using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Meilisearch
{
    /// <summary>
    /// Information regarding an API key for the Meilisearch server.
    /// </summary>
    public class Key
    {
        /// <summary>
        /// Gets or sets unique identifier of the API key.
        /// </summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        [JsonPropertyName("key")]
        public string KeyUid { get; set; }

        /// <summary>
        /// Gets or sets unique identifier of the API key.
        /// </summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        [JsonPropertyName("uid")]
        public string Uid { get; set; }

        /// <summary>
        /// Gets or sets the name of the API key.
        /// </summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        [JsonPropertyName("name")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the description of the API key.
        /// </summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        [JsonPropertyName("description")]
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets list of actions available for the API key.
        /// </summary>
        [JsonPropertyName("actions")]
        public IEnumerable<KeyAction> Actions { get; set; }

        /// <summary>
        /// Gets or sets the list of indexes the API key can access.
        /// </summary>
        [JsonPropertyName("indexes")]
        public IEnumerable<string> Indexes { get; set; }

        /// <summary>
        /// Gets or sets the date when the API key expires.
        /// </summary>
        [JsonPropertyName("expiresAt")]
        public DateTime? ExpiresAt { get; set; }

        /// <summary>
        /// Gets or sets the date when the API key was created.
        /// </summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        [JsonPropertyName("createdAt")]
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Gets or sets the date when the API key was updated.
        /// </summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        [JsonPropertyName("updatedAt")]
        public DateTime? UpdatedAt { get; set; }
    }

    [JsonConverter(typeof(KeyActionJsonConverter))]
    public enum KeyAction
    {
        /// <summary>
        /// Gives all actions to the key.
        /// </summary>
        All,
        /// <summary>
        /// Provides access to all get endpoints.
        /// </summary>
        AllGet,
        /// <summary>
        /// Provides access to chat completions endpoint.
        /// </summary>
        ChatCompletions,
        /// <summary>
        /// Provides access to both POST and GET search endpoints.
        /// </summary>
        Search,
        /// <summary>
        /// Provides access to all documents endpoints.
        /// </summary>
        DocumentsAll,
        /// <summary>
        /// Provides access to the add documents and update documents endpoints.
        /// </summary>
        DocumentsAdd,
        /// <summary>
        /// Provides access to the get one document and get documents endpoints.
        /// </summary>
        DocumentsGet,
        /// <summary>
        /// Provides access to the delete one document, delete all documents, and batch delete endpoints.
        /// </summary>
        DocumentsDelete,
        /// <summary>
        /// Provides access to all indexes endpoint.
        /// </summary>
        IndexesAll,
        /// <summary>
        /// Provides access to the create index endpoint.
        /// </summary>
        IndexesCreate,
        /// <summary>
        /// Provides access to the get one index and list all indexes endpoints.
        /// Non-authorized indexes will be omitted from the response.
        /// </summary>
        IndexesGet,
        /// <summary>
        /// Provides access to the update index endpoint.
        /// </summary>
        IndexesUpdate,
        /// <summary>
        /// Provides access to the delete index endpoint.
        /// </summary>
        IndexesDelete,
        /// <summary>
        /// Provides access to the get one task and get tasks endpoints.
        /// Tasks from non-authorized indexes will be omitted from the response.
        /// </summary>
        TasksGet,
        /// <summary>
        /// Allows canceling tasks in the tasks endpoint.
        /// </summary>
        TasksCancel,
        /// <summary>
        /// Allows deleting tasks in the tasks endpoint.
        /// </summary>
        TasksDelete,
        /// <summary>
        /// Provides access to all settings endpoints and equivalents for all subroutes.
        /// </summary>
        SettingsAll,
        /// <summary>
        /// Provides access to the get settings endpoint and equivalents for all subroutes.
        /// </summary>
        SettingsGet,
        /// <summary>
        /// Provides access to the update settings and reset settings endpoints and equivalents for all subroutes.
        /// </summary>
        SettingsUpdate,
        /// <summary>
        /// Provides access to the get stats of an index endpoint and the get stats of all indexes endpoint.
        /// For the latter, non-authorized indexes are omitted from the response.
        /// </summary>
        StatsGet,
        /// <summary>
        /// Provides access to the create dump endpoint. Not restricted by indexes.
        /// </summary>
        DumpsCreate,
        /// <summary>
        /// Provides access to the get Meilisearch version endpoint.
        /// </summary>
        Version,
        /// <summary>
        /// Not accepted by Meilisearch.
        /// </summary>
        [Obsolete("Meilisearch does not accept keys.*; use KeysGet, KeysCreate, KeysUpdate and KeysDelete instead.")]
        KeysAll,
        /// <summary>
        /// Provides access to the get all keys endpoint.
        /// </summary>
        KeysGet,
        /// <summary>
        /// Provides access to the create key endpoint.
        /// </summary>
        KeysCreate,
        /// <summary>
        /// Provides access to the update key endpoint.
        /// </summary>
        KeysUpdate,
        /// <summary>
        /// Provides access to the delete key endpoint.
        /// </summary>
        KeysDelete,
        /// <summary>
        /// Provides access to the swap indexes endpoint.
        /// </summary>
        IndexesSwap,
        /// <summary>
        /// Provides access to all tasks endpoints.
        /// </summary>
        TasksAll,
        /// <summary>
        /// Provides access to all stats endpoints.
        /// </summary>
        StatsAll,
        /// <summary>
        /// Provides access to all metrics endpoints.
        /// </summary>
        MetricsAll,
        /// <summary>
        /// Provides access to the get metrics endpoint.
        /// </summary>
        MetricsGet,
        /// <summary>
        /// Provides access to all dumps endpoints.
        /// </summary>
        DumpsAll,
        /// <summary>
        /// Provides access to all snapshots endpoints.
        /// </summary>
        SnapshotsAll,
        /// <summary>
        /// Provides access to the create snapshot endpoint.
        /// </summary>
        SnapshotsCreate,
        /// <summary>
        /// Provides access to the get experimental features endpoint.
        /// </summary>
        ExperimentalGet,
        /// <summary>
        /// Provides access to the update experimental features endpoint.
        /// </summary>
        ExperimentalUpdate,
        /// <summary>
        /// Provides access to the export endpoint.
        /// </summary>
        Export,
        /// <summary>
        /// Provides access to the get network endpoint.
        /// </summary>
        NetworkGet,
        /// <summary>
        /// Provides access to the update network endpoint.
        /// </summary>
        NetworkUpdate,
        /// <summary>
        /// Provides access to all chats endpoints.
        /// </summary>
        ChatsAll,
        /// <summary>
        /// Provides access to the get chat workspaces endpoints.
        /// </summary>
        ChatsGet,
        /// <summary>
        /// Provides access to the delete chat workspace endpoint.
        /// </summary>
        ChatsDelete,
        /// <summary>
        /// Provides access to all chat workspace settings endpoints.
        /// </summary>
        ChatsSettingsAll,
        /// <summary>
        /// Provides access to the get chat workspace settings endpoint.
        /// </summary>
        ChatsSettingsGet,
        /// <summary>
        /// Provides access to the update and reset chat workspace settings endpoints.
        /// </summary>
        ChatsSettingsUpdate,
        /// <summary>
        /// Provides access to the get webhooks endpoints.
        /// </summary>
        WebhooksGet,
        /// <summary>
        /// Provides access to the update webhook endpoint.
        /// </summary>
        WebhooksUpdate,
        /// <summary>
        /// Provides access to the delete webhook endpoint.
        /// </summary>
        WebhooksDelete,
        /// <summary>
        /// Provides access to the create webhook endpoint.
        /// </summary>
        WebhooksCreate,
        /// <summary>
        /// Provides access to all webhooks endpoints.
        /// </summary>
        WebhooksAll,
        /// <summary>
        /// Provides access to the compact index endpoint.
        /// </summary>
        IndexesCompact,
        /// <summary>
        /// Provides access to the list index fields endpoint.
        /// </summary>
        FieldsPost,
        /// <summary>
        /// Provides access to the compact task queue endpoint.
        /// </summary>
        TasksCompact,
        /// <summary>
        /// Provides access to the get dynamic search rules endpoints.
        /// </summary>
        DynamicSearchRulesGet,
        /// <summary>
        /// Provides access to the create dynamic search rule endpoint.
        /// </summary>
        DynamicSearchRulesCreate,
        /// <summary>
        /// Provides access to the update dynamic search rule endpoint.
        /// </summary>
        DynamicSearchRulesUpdate,
        /// <summary>
        /// Provides access to the delete dynamic search rule endpoint.
        /// </summary>
        DynamicSearchRulesDelete,
        /// <summary>
        /// Provides access to all dynamic search rules endpoints.
        /// </summary>
        DynamicSearchRulesAll
    }


    internal sealed class KeyActionJsonConverter : JsonConverter<KeyAction>
    {
        // Wire names indexed by KeyAction value, in enum declaration order.
        private static readonly string[] Names =
        {
            "*",
            "*.get",
            "chatCompletions",
            "search",
            "documents.*",
            "documents.add",
            "documents.get",
            "documents.delete",
            "indexes.*",
            "indexes.create",
            "indexes.get",
            "indexes.update",
            "indexes.delete",
            "tasks.get",
            "tasks.cancel",
            "tasks.delete",
            "settings.*",
            "settings.get",
            "settings.update",
            "stats.get",
            "dumps.create",
            "version",
            "keys.*",
            "keys.get",
            "keys.create",
            "keys.update",
            "keys.delete",
            "indexes.swap",
            "tasks.*",
            "stats.*",
            "metrics.*",
            "metrics.get",
            "dumps.*",
            "snapshots.*",
            "snapshots.create",
            "experimental.get",
            "experimental.update",
            "export",
            "network.get",
            "network.update",
            "chats.*",
            "chats.get",
            "chats.delete",
            "chatsSettings.*",
            "chatsSettings.get",
            "chatsSettings.update",
            "webhooks.get",
            "webhooks.update",
            "webhooks.delete",
            "webhooks.create",
            "webhooks.*",
            "indexes.compact",
            "fields.post",
            "tasks.compact",
            "dynamicSearchRules.get",
            "dynamicSearchRules.create",
            "dynamicSearchRules.update",
            "dynamicSearchRules.delete",
            "dynamicSearchRules.*",
        };

        private static readonly JsonEncodedText[] EncodedNames = Names.Select(name => JsonEncodedText.Encode(name)).ToArray();

        private static readonly byte[][] Utf8Names = Names.Select(name => Encoding.UTF8.GetBytes(name)).ToArray();

        public override KeyAction Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.String)
            {
                throw new JsonException($"Expected a string for KeyAction but found {reader.TokenType}.");
            }

            for (var i = 0; i < Utf8Names.Length; i++)
            {
                if (reader.ValueTextEquals(Utf8Names[i]))
                {
                    return (KeyAction)i;
                }
            }

            throw new JsonException($"Invalid KeyAction value: '{reader.GetString()}'.");
        }

        public override void Write(Utf8JsonWriter writer, KeyAction value, JsonSerializerOptions options)
        {
            var index = (int)value;
            if ((uint)index >= (uint)EncodedNames.Length)
            {
                throw new JsonException($"Invalid KeyAction value: '{value}'.");
            }

            writer.WriteStringValue(EncodedNames[index]);
        }
    }
}
