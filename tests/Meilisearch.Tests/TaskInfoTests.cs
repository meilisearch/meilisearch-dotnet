using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

using FluentAssertions;

using Meilisearch.QueryParameters;
using Meilisearch.Tests.Fixtures;

using Xunit;

namespace Meilisearch.Tests
{
    public abstract class TaskInfoTests<TFixture> : IAsyncLifetime where TFixture : IndexFixture
    {
        private readonly MeilisearchClient _client;
        private Index _index;
        private readonly TFixture _fixture;

        public TaskInfoTests(TFixture fixture)
        {
            _fixture = fixture;
            _client = fixture.DefaultClient;
        }

        public async Task InitializeAsync()
        {
            await _fixture.DeleteAllIndexes(); // Test context cleaned for each [Fact]
            _index = await _fixture.SetUpBasicIndex("BasicIndex-TaskInfoTests");
        }

        public Task DisposeAsync() => Task.CompletedTask;

        [Fact]
        public async Task GetMultipleTaskInfoFromClient()
        {
            await _index.AddDocumentsAsync(new[] { new Movie { Id = "1" } });
            var taskResponse = await _client.GetTasksAsync();
            var tasks = taskResponse.Results;
            tasks.Count().Should().BeGreaterOrEqualTo(1);
        }

        [Fact]
        public async Task GetMultipleTaskInfoFromIndex()
        {
            await _index.AddDocumentsAsync(new[] { new Movie { Id = "1" } });
            var taskResponse = await _index.GetTasksAsync();
            var tasks = taskResponse.Results.Where(t => t.IndexUid != _index.Uid);

            taskResponse.Results.Count().Should().BeGreaterOrEqualTo(1);
            Assert.Empty(tasks);
        }

        [Fact]
        public async Task GetMultipleTaskInfoWithLimitFromClient()
        {
            await _index.AddDocumentsAsync(new[] { new Movie { Id = "1" } });
            var tasks = await _client.GetTasksAsync(new TasksQuery { Limit = 1 });

            tasks.Results.Count().Should().BeGreaterOrEqualTo(1);
            Assert.Equal(1, tasks.Limit);
        }

        [Fact]
        public async Task GetMultipleTaskInfoWithQueryParameters()
        {
            await _index.AddDocumentsAsync(new[] { new Movie { Id = "1" } });
            var taskResponse = await _index.GetTasksAsync(new TasksQuery { Limit = 1, IndexUids = new List<string> { _index.Uid } });

            taskResponse.Results.Count().Should().BeGreaterOrEqualTo(1);
            taskResponse.Total.Should().BeGreaterThan(0);
        }

        [Fact]
        public async Task GetOneTaskInfo()
        {
            var task = await _index.AddDocumentsAsync(new[] { new Movie { Id = "2" } });
            var fetchedTask = await _index.GetTaskAsync(task.TaskUid);
            fetchedTask.Should().NotBeNull();
            fetchedTask.Uid.Should().BeGreaterOrEqualTo(0);
        }

        [Fact]
        public async Task DefaultWaitForTask()
        {
            var task = await _index.AddDocumentsAsync(new[] { new Movie { Id = "3" } });
            var finishedTask = await _index.WaitForTaskAsync(task.TaskUid);
            Assert.Equal(finishedTask.Uid, task.TaskUid);
            Assert.Equal(TaskInfoStatus.Succeeded, finishedTask.Status);
        }

        [Fact]
        public async Task CustomWaitForTask()
        {
            var task = await _index.AddDocumentsAsync(new[] { new Movie { Id = "4" } });
            var finishedTask = await _index.WaitForTaskAsync(task.TaskUid, 10000.0, 20);
            Assert.Equal(finishedTask.Uid, task.TaskUid);
            Assert.Equal(TaskInfoStatus.Succeeded, finishedTask.Status);
        }

        [Fact]
        public async Task WaitForTaskWithException()
        {
            var task = await _index.AddDocumentsAsync(new[] { new Movie { Id = "5" } });
            await Assert.ThrowsAsync<MeilisearchTimeoutError>(() => _index.WaitForTaskAsync(task.TaskUid, 0.0, 20));
        }

        [Fact]
        public async Task GetTaskDocumentsOfEnqueuedTask()
        {
            await EnableGetTaskDocumentsRoute();

            var movies = new[]
            {
                new Movie { Id = "10", Name = "Gladiator", Genre = "Action" },
                new Movie { Id = "11", Name = "Interstellar" },
            };
            var blockingIndex = _fixture.DefaultClient.Index("BlockingIndex-TaskInfoTests");
            List<Movie> documents = null;

            // A large addition on another index keeps the queue busy, so the next task stays enqueued.
            // If the task still finishes before its documents are fetched, retry with fresh tasks.
            for (var attempt = 0; attempt < 3 && documents == null; attempt++)
            {
                var blockingDocuments = Enumerable.Range(0, 50000)
                    .Select(i => new Movie { Id = i.ToString(), Name = new string('a', 100) });
                var blockingTask = await blockingIndex.AddDocumentsAsync(blockingDocuments);
                var task = await _index.AddDocumentsAsync(movies);

                try
                {
                    documents = (await _client.GetTaskDocumentsAsync<Movie>(task.TaskUid)).ToList();
                }
                catch (MeilisearchApiError ex) when (ex.Code == "task_file_not_found")
                {
                }

                await _client.WaitForTaskAsync(blockingTask.TaskUid, 60000.0);
                await _client.WaitForTaskAsync(task.TaskUid, 60000.0);
            }

            documents.Should().BeEquivalentTo(movies);
        }

        [Fact]
        public async Task GetTaskDocumentsOfFinishedTaskThrows()
        {
            await EnableGetTaskDocumentsRoute();

            var task = await _index.AddDocumentsAsync(new[] { new Movie { Id = "12" } });
            await _index.WaitForTaskAsync(task.TaskUid);

            var ex = await Assert.ThrowsAsync<MeilisearchApiError>(() => _client.GetTaskDocumentsAsync<Movie>(task.TaskUid));
            Assert.Equal("task_file_not_found", ex.Code);
        }

        private async Task EnableGetTaskDocumentsRoute()
        {
            using (var http = new HttpClient { BaseAddress = new Uri(_fixture.MeilisearchAddress().TrimEnd('/') + "/") })
            {
                http.DefaultRequestHeaders.Add("Authorization", "Bearer masterKey");
                var response = await http.PatchAsJsonAsync("experimental-features", new { getTaskDocumentsRoute = true });
                response.EnsureSuccessStatusCode();
            }
        }
    }
}
