using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

using Meilisearch.Converters;

namespace Meilisearch
{
    /// <summary>
    /// Details of a task. Which properties are set depends on the task type; settings updates also fill the
    /// inherited <see cref="Settings"/> properties with the settings that were sent.
    /// </summary>
    public class TaskDetails : Settings
    {
        /// <summary>
        /// Gets or sets the number of documents sent in a document addition or update.
        /// </summary>
        [JsonPropertyName("receivedDocuments")]
        public long? ReceivedDocuments { get; set; }

        /// <summary>
        /// Gets or sets the number of documents indexed by a document addition or update.
        /// </summary>
        [JsonPropertyName("indexedDocuments")]
        public long? IndexedDocuments { get; set; }

        /// <summary>
        /// Gets or sets the number of documents modified by a document edition.
        /// </summary>
        [JsonPropertyName("editedDocuments")]
        public long? EditedDocuments { get; set; }

        /// <summary>
        /// Gets or sets the primary key given when creating or updating an index.
        /// </summary>
        [JsonPropertyName("primaryKey")]
        public string PrimaryKey { get; set; }

        /// <summary>
        /// Gets or sets the number of document ids sent in a document deletion.
        /// </summary>
        [JsonPropertyName("providedIds")]
        public long? ProvidedIds { get; set; }

        /// <summary>
        /// Gets or sets the number of documents removed by a document or index deletion.
        /// </summary>
        [JsonPropertyName("deletedDocuments")]
        public long? DeletedDocuments { get; set; }

        /// <summary>
        /// Gets or sets the number of tasks matched by a task cancelation or deletion.
        /// </summary>
        [JsonPropertyName("matchedTasks")]
        public long? MatchedTasks { get; set; }

        /// <summary>
        /// Gets or sets the number of tasks canceled by a task cancelation.
        /// </summary>
        [JsonPropertyName("canceledTasks")]
        public long? CanceledTasks { get; set; }

        /// <summary>
        /// Gets or sets the number of tasks deleted by a task deletion.
        /// </summary>
        [JsonPropertyName("deletedTasks")]
        public long? DeletedTasks { get; set; }

        /// <summary>
        /// Gets or sets the filter used to select documents or tasks.
        /// </summary>
        [JsonPropertyName("originalFilter")]
        public string OriginalFilter { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the dump created by a dump creation.
        /// </summary>
        [JsonPropertyName("dumpUid")]
        public string DumpUid { get; set; }

        /// <summary>
        /// Gets or sets the context given to the function of a document edition.
        /// </summary>
        [JsonPropertyName("context")]
        [JsonConverter(typeof(UntypedReadOnlyDictionaryJsonConverter))]
        public IReadOnlyDictionary<string, object> Context { get; set; }

        /// <summary>
        /// Gets or sets the function run by a document edition.
        /// </summary>
        [JsonPropertyName("function")]
        public string Function { get; set; }

        /// <summary>
        /// Gets or sets the swaps performed by an index swap.
        /// </summary>
        [JsonPropertyName("swaps")]
        public IReadOnlyList<IndexSwapDetails> Swaps { get; set; }

        /// <summary>
        /// Gets or sets the version Meilisearch was upgraded from.
        /// </summary>
        [JsonPropertyName("upgradeFrom")]
        public string UpgradeFrom { get; set; }

        /// <summary>
        /// Gets or sets the version Meilisearch was upgraded to.
        /// </summary>
        [JsonPropertyName("upgradeTo")]
        public string UpgradeTo { get; set; }

        /// <summary>
        /// Gets or sets the destination URL of an export.
        /// </summary>
        [JsonPropertyName("url")]
        public string Url { get; set; }

        /// <summary>
        /// Gets or sets the masked API key used by an export.
        /// </summary>
        [JsonPropertyName("apiKey")]
        public string ApiKey { get; set; }

        /// <summary>
        /// Gets or sets the maximum payload size of an export, for example <c>100 MB</c>.
        /// </summary>
        [JsonPropertyName("payloadSize")]
        public string PayloadSize { get; set; }

        /// <summary>
        /// Gets or sets the export settings keyed by index pattern.
        /// </summary>
        [JsonPropertyName("indexes")]
        public IReadOnlyDictionary<string, ExportIndexDetails> Indexes { get; set; }

        /// <summary>
        /// Gets or sets the index identifier before an index rename.
        /// </summary>
        [JsonPropertyName("oldIndexUid")]
        public string OldIndexUid { get; set; }

        /// <summary>
        /// Gets or sets the index identifier after an index rename.
        /// </summary>
        [JsonPropertyName("newIndexUid")]
        public string NewIndexUid { get; set; }

        /// <summary>
        /// Gets or sets the index size before a compaction, for example <c>1.5 GB</c>.
        /// </summary>
        [JsonPropertyName("preCompactionSize")]
        public string PreCompactionSize { get; set; }

        /// <summary>
        /// Gets or sets the index size after a compaction, for example <c>1.2 GB</c>.
        /// </summary>
        [JsonPropertyName("postCompactionSize")]
        public string PostCompactionSize { get; set; }

        /// <summary>
        /// Gets or sets the number of documents moved by a network topology change.
        /// </summary>
        [JsonPropertyName("movedDocuments")]
        public long? MovedDocuments { get; set; }

        /// <summary>
        /// Gets or sets additional information about the task.
        /// </summary>
        [JsonPropertyName("message")]
        public string Message { get; set; }

        /// <summary>
        /// Gets or sets the dynamic search rule sent in a rule update.
        /// </summary>
        [JsonPropertyName("rule")]
        public PatchDynamicSearchRule Rule { get; set; }

        /// <summary>
        /// Gets or sets the number of dynamic search rules created, updated or deleted.
        /// </summary>
        [JsonPropertyName("updatedRules")]
        public long? UpdatedRules { get; set; }

        /// <summary>
        /// Gets or sets details this version of the client does not map to a property.
        /// </summary>
        [JsonExtensionData]
        public Dictionary<string, JsonElement> AdditionalProperties { get; set; }
    }

    /// <summary>
    /// A swap performed by an index swap task.
    /// </summary>
    public class IndexSwapDetails
    {
        /// <summary>
        /// Gets or sets the two swapped indexes.
        /// </summary>
        [JsonPropertyName("indexes")]
        public IReadOnlyList<string> Indexes { get; set; }

        /// <summary>
        /// Gets or sets whether the first index was renamed to the second.
        /// </summary>
        [JsonPropertyName("rename")]
        public bool Rename { get; set; }
    }

    /// <summary>
    /// Export settings for the indexes matching a pattern.
    /// </summary>
    public class ExportIndexDetails
    {
        /// <summary>
        /// Gets or sets the filter selecting the exported documents, as sent to Meilisearch.
        /// </summary>
        [JsonPropertyName("filter")]
        public JsonElement? Filter { get; set; }

        /// <summary>
        /// Gets or sets whether the settings of the destination index are overridden.
        /// </summary>
        [JsonPropertyName("overrideSettings")]
        public bool OverrideSettings { get; set; }

        /// <summary>
        /// Gets or sets the number of documents matched for export.
        /// </summary>
        [JsonPropertyName("matchedDocuments")]
        public long? MatchedDocuments { get; set; }
    }
}
