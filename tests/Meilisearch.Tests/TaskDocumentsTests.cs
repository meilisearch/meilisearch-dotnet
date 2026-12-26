using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

using FluentAssertions;

using Xunit;

namespace Meilisearch.Tests
{
    public class TaskDocumentsTests
    {
        [Theory]
        [InlineData("{\"id\":\"1\",\"name\":\"Carol\"}{\"id\":\"2\",\"name\":\"Wonder Woman\"}")]
        [InlineData("{\"id\":\"1\",\"name\":\"Carol\"}\n{\"id\":\"2\",\"name\":\"Wonder Woman\"}\n")]
        [InlineData("\r\n {\"id\":\"1\",\"name\":\"Carol\"}\r\n\t{\"id\":\"2\",\"name\":\"Wonder Woman\"} ")]
        public async Task GetTaskDocumentsParsesEveryDocument(string body)
        {
            var handler = new StubHandler(body);
            var client = new MeilisearchClient(new HttpClient(handler) { BaseAddress = new Uri("http://localhost:7700") });

            var documents = (await client.GetTaskDocumentsAsync<Movie>(42)).ToList();

            handler.RequestUri.AbsolutePath.Should().Be("/tasks/42/documents");
            documents.Select(d => d.Id).Should().Equal("1", "2");
            documents.Select(d => d.Name).Should().Equal("Carol", "Wonder Woman");
        }

        [Fact]
        public async Task GetTaskDocumentsReturnsEmptyListForEmptyBody()
        {
            var client = new MeilisearchClient(new HttpClient(new StubHandler(string.Empty)) { BaseAddress = new Uri("http://localhost:7700") });

            var documents = await client.GetTaskDocumentsAsync<Movie>(1);

            documents.Should().BeEmpty();
        }

        private sealed class StubHandler : HttpMessageHandler
        {
            private readonly string _body;

            public StubHandler(string body)
            {
                _body = body;
            }

            public Uri RequestUri { get; private set; }

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                RequestUri = request.RequestUri;
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(_body, Encoding.UTF8, "application/x-ndjson"),
                });
            }
        }
    }
}
