using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

using Meilisearch.Extensions;
using Meilisearch.QueryParameters;

namespace Meilisearch
{

    /// <summary>
    /// Meilisearch index to search and manage documents.
    /// </summary>
    public class TaskEndpoint
    {
        private HttpClient _http;

        /// <summary>
        /// Gets the tasks.
        /// </summary>
        /// <param name="query">Query parameters supports by the method.</param>
        /// <param name="cancellationToken">The cancellation token for this call.</param>
        /// <returns>Returns a list of the tasks.</returns>
        public async Task<TasksResults<IEnumerable<TaskResource>>> GetTasksAsync(TasksQuery query = default, CancellationToken cancellationToken = default)
        {
            var uri = query.ToQueryString(uri: "tasks");
            return await _http.GetFromJsonAsync<TasksResults<IEnumerable<TaskResource>>>(uri, cancellationToken: cancellationToken)
                .ConfigureAwait(false);
        }

        /// <summary>
        /// Cancel tasks given a specific query.
        /// </summary>
        /// <param name="query">Query parameters supports by the method.</param>
        /// <param name="cancellationToken">The cancellation token for this call.</param>
        /// <returns>Returns a list of the tasks.</returns>
        public async Task<TaskInfo> CancelTasksAsync(CancelTasksQuery query, CancellationToken cancellationToken = default)
        {
            var uri = query.ToQueryString(uri: "tasks/cancel");

            var response = await _http.PostAsync(uri, null, cancellationToken: cancellationToken).ConfigureAwait(false);

            return await response.Content.ReadFromJsonAsync<TaskInfo>(cancellationToken: cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Delete tasks given a specific query.
        /// </summary>
        /// <param name="query">Query parameters supports by the method.</param>
        /// <param name="cancellationToken">The cancellation token for this call.</param>
        /// <returns>Returns a list of the tasks.</returns>
        public async Task<TaskInfo> DeleteTasksAsync(DeleteTasksQuery query, CancellationToken cancellationToken = default)
        {
            var uri = query.ToQueryString(uri: "tasks");

            var response = await _http.DeleteAsync(uri, cancellationToken).ConfigureAwait(false);

            return await response.Content.ReadFromJsonAsync<TaskInfo>(cancellationToken: cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Gets one task.
        /// </summary>
        /// <param name="taskUid">Uid of the index.</param>
        /// <param name="cancellationToken">The cancellation token for this call.</param>
        /// <returns>Returns the task.</returns>
        public async Task<TaskResource> GetTaskAsync(int taskUid, CancellationToken cancellationToken = default)
        {
            return await _http.GetFromJsonAsync<TaskResource>($"tasks/{taskUid}", cancellationToken: cancellationToken)
                .ConfigureAwait(false);
        }

        /// <summary>
        /// Gets the documents sent with a task.
        /// Only <c>documentAdditionOrUpdate</c> tasks that are still <c>enqueued</c> or <c>processing</c> contain documents.
        /// Requires the <c>getTaskDocumentsRoute</c> experimental feature to be enabled.
        /// </summary>
        /// <param name="taskUid">Unique identifier of the task.</param>
        /// <param name="cancellationToken">The cancellation token for this call.</param>
        /// <typeparam name="T">Type of the documents.</typeparam>
        /// <returns>Returns the documents of the task.</returns>
        public async Task<IEnumerable<T>> GetTaskDocumentsAsync<T>(int taskUid, CancellationToken cancellationToken = default)
        {
            var response = await _http.GetAsync($"tasks/{taskUid}/documents", cancellationToken).ConfigureAwait(false);
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsByteArrayAsync().ConfigureAwait(false);
            return DeserializeDocuments<T>(content);
        }

        /// <summary>
        /// Gets the tasks from an index.
        /// </summary>
        /// <param name="indexUid">Uid of the index.</param>
        /// <param name="cancellationToken">The cancellation token for this call.</param>
        /// <returns>Returns a list of tasks of an index.</returns>
        public async Task<TasksResults<IEnumerable<TaskResource>>> GetIndexTasksAsync(string indexUid, CancellationToken cancellationToken = default)
        {
            return await _http.GetFromJsonAsync<TasksResults<IEnumerable<TaskResource>>>($"tasks?indexUid={indexUid}", cancellationToken: cancellationToken)
                .ConfigureAwait(false);
        }

        /// <summary>
        /// Waits until the asynchronous task was done.
        /// </summary>
        /// <param name="taskUid">Unique identifier of the asynchronous task.</param>
        /// <param name="timeoutMs">Timeout in millisecond.</param>
        /// <param name="intervalMs">Interval in millisecond between each check.</param>
        /// <param name="cancellationToken">The cancellation token for this call.</param>
        /// <returns>Returns the task info of finished task.</returns>
        public async Task<TaskResource> WaitForTaskAsync(
            int taskUid,
            double timeoutMs = 5000.0,
            int intervalMs = 50,
            CancellationToken cancellationToken = default)
        {
            var endingTime = DateTime.Now.AddMilliseconds(timeoutMs);

            while (DateTime.Now < endingTime)
            {
                var task = await GetTaskAsync(taskUid, cancellationToken).ConfigureAwait(false);

                if (task.Status != TaskInfoStatus.Enqueued && task.Status != TaskInfoStatus.Processing)
                {
                    return task;
                }

                await Task.Delay(intervalMs, cancellationToken).ConfigureAwait(false);
            }

            throw new MeilisearchTimeoutError("The task " + taskUid.ToString() + " timed out.");
        }

        private static readonly JsonSerializerOptions TaskDocumentsSerializerOptions =
            new JsonSerializerOptions(JsonSerializerDefaults.Web);

        private static List<T> DeserializeDocuments<T>(ReadOnlySpan<byte> content)
        {
            var documents = new List<T>();
            while (true)
            {
                var start = 0;
                while (start < content.Length && IsJsonWhitespace(content[start]))
                {
                    start++;
                }

                content = content.Slice(start);
                if (content.IsEmpty)
                {
                    return documents;
                }

                var reader = new Utf8JsonReader(content, isFinalBlock: true, state: default);
                documents.Add(JsonSerializer.Deserialize<T>(ref reader, TaskDocumentsSerializerOptions));
                content = content.Slice((int)reader.BytesConsumed);
            }
        }

        private static bool IsJsonWhitespace(byte value)
        {
            return value == (byte)' ' || value == (byte)'\n' || value == (byte)'\r' || value == (byte)'\t';
        }

        /// <summary>
        /// Initializes the Index with HTTP client. Only for internal usage.
        /// </summary>
        /// <param name="http">HttpRequest instance used.</param>
        /// <returns>The same object with the initialization.</returns>
        // internal Index WithHttpClient(HttpClient client)
        internal TaskEndpoint WithHttpClient(HttpClient http)
        {
            _http = http;
            return this;
        }
    }
}
