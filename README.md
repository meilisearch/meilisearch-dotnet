<p align="center">
  <img src="https://raw.githubusercontent.com/meilisearch/integration-guides/main/assets/logos/meilisearch_dotnet.svg" alt="Meilisearch-Dotnet" width="200" height="200" />
</p>

<h1 align="center">Meilisearch .NET</h1>

<h4 align="center">
  <a href="https://github.com/meilisearch/meilisearch">Meilisearch</a> |
  <a href="https://www.meilisearch.com/cloud?utm_campaign=oss&utm_source=github&utm_medium=meilisearch-dotnet&utm_content=nav">Meilisearch Cloud</a> |
  <a href="https://www.meilisearch.com/docs?utm_campaign=oss&utm_source=github&utm_medium=meilisearch-dotnet&utm_content=nav">Documentation</a> |
  <a href="https://discord.meilisearch.com">Discord</a> |
  <a href="https://www.meilisearch.com/roadmap">Roadmap</a> |
  <a href="https://www.meilisearch.com/?utm_campaign=oss&utm_source=github&utm_medium=meilisearch-dotnet&utm_content=nav">Website</a> |
  <a href="https://www.meilisearch.com/docs/faq?utm_campaign=oss&utm_source=github&utm_medium=meilisearch-dotnet&utm_content=nav">FAQ</a>
</h4>

<p align="center">
  <a href="https://www.nuget.org/packages/meilisearch"><img src="https://img.shields.io/nuget/v/meilisearch" alt="NuGet"></a>
  <a href="https://github.com/meilisearch/meilisearch-dotnet/actions"><img src="https://github.com/meilisearch/meilisearch-dotnet/workflows/Tests/badge.svg?branch=main" alt="GitHub Workflow Status"></a>
  <a href="https://github.com/meilisearch/meilisearch-dotnet/blob/main/LICENSE"><img src="https://img.shields.io/badge/license-MIT-informational" alt="License"></a>
</p>

<p align="center">⚡ The Meilisearch API client written for .NET</p>

**Meilisearch .NET** is the Meilisearch API client for C# developers.

[Meilisearch](https://www.meilisearch.com?utm_campaign=oss&utm_source=github&utm_medium=meilisearch-dotnet&utm_content=intro) is a search engine for fast, relevant full-text, semantic, and hybrid search. The easiest way to get started and run it in production is [Meilisearch Cloud](https://cloud.meilisearch.com/register?utm_campaign=oss&utm_source=github&utm_medium=meilisearch-dotnet&utm_content=intro): create a project and get your API credentials in minutes, with no servers to deploy, upgrade, or maintain. The engine is open source under the MIT license, so you can also self-host it.

## Table of Contents <!-- omit in TOC -->

- [📖 Documentation](#-documentation)
- [🔧 Installation](#-installation)
- [☁️ Get a Meilisearch instance](#️-get-a-meilisearch-instance)
- [🚀 Getting started](#-getting-started)
- [🤖 Compatibility with Meilisearch](#-compatibility-with-meilisearch)
- [🎬 Examples](#-examples)
  - [Indexes](#indexes)
  - [Documents](#documents)
  - [Get Task information](#get-task-information)
  - [Search](#search)
- [🧰 Use a Custom HTTP Client](#-use-a-custom-http-client)
- [🗜️ Request Compression](#️-request-compression)
- [⚙️ Contributing](#️-contributing)

## 📖 Documentation

- [Meilisearch documentation](https://www.meilisearch.com/docs/?utm_campaign=oss&utm_source=github&utm_medium=meilisearch-dotnet&utm_content=docs) — API reference, guides, [Cloud quick start](https://www.meilisearch.com/docs/getting_started/first_project?utm_campaign=oss&utm_source=github&utm_medium=meilisearch-dotnet&utm_content=docs), and [.NET SDK quick start](https://www.meilisearch.com/docs/getting_started/sdks/dotnet?utm_campaign=oss&utm_source=github&utm_medium=meilisearch-dotnet&utm_content=docs).
- [llms.txt](https://www.meilisearch.com/docs/llms.txt) — machine-readable docs index for LLMs and coding agents.

## 🔧 Installation

This package targets .NET Standard 2.0, .NET 8 and .NET 10.

Using the [.NET Core command-line interface (CLI) tools](https://docs.microsoft.com/en-us/dotnet/core/tools/):

```bash
dotnet add package MeiliSearch
```

or with the [Package Manager Console](https://docs.microsoft.com/en-us/nuget/tools/package-manager-console):

```bash
Install-Package MeiliSearch
```

## ☁️ Get a Meilisearch instance

Before using the client, you need a Meilisearch host URL and an API key:

- **Meilisearch Cloud (recommended):** Managed Meilisearch with no servers to deploy, upgrade, or maintain, plus monitoring, search analytics, and team management. [Start a 14-day trial](https://cloud.meilisearch.com/register?utm_campaign=oss&utm_source=github&utm_medium=meilisearch-dotnet&utm_content=get-started), create a project, and copy your project URL and API key from project settings.

  From the terminal, the [Meilisearch CLI](https://www.meilisearch.com/docs/getting_started/cli?utm_campaign=oss&utm_source=github&utm_medium=meilisearch-dotnet&utm_content=get-started) creates your account and a trial project in one command. It asks no questions, so an AI coding agent can run it for you:

  ```sh
  npm install -g @meilisearch/cli
  meili trial start
  ```

- **Self-hosted (MIT / Enterprise):** Run the open-source engine on your own infrastructure, or scale with Enterprise Edition. See the [local installation guide](https://www.meilisearch.com/docs/resources/self_hosting/getting_started/install_locally?utm_campaign=oss&utm_source=github&utm_medium=meilisearch-dotnet&utm_content=get-started).

Both options run the same engine and expose the same API, so this SDK works identically with either. To move a self-hosted instance to Meilisearch Cloud later, run `meili teleport` from the CLI. See [migrating to Meilisearch Cloud](https://www.meilisearch.com/docs/resources/migration/migrating_cloud?utm_campaign=oss&utm_source=github&utm_medium=meilisearch-dotnet&utm_content=get-started).

## 🚀 Getting started

#### Add Documents <!-- omit in toc -->

```c#
using System;
using System.Threading.Tasks;
using Meilisearch;

namespace GettingStarted
{
    class Program
    {
        public class Movie
        {
            public string Id { get; set; }
            public string Title { get; set; }
            public IEnumerable<string> Genres { get; set; }
        }

        static async Task Main(string[] args)
        {
            MeilisearchClient client = new MeilisearchClient("https://ms-url-example.meilisearch.io", "YOUR_API_KEY");

            // An index is where the documents are stored.
            var index = client.Index("movies");
            var documents = new Movie[] {
                new Movie { Id = "1", Title = "Carol", Genres = new string[] { "Romance", "Drama" }  },
                new Movie { Id = "2", Title = "Wonder Woman", Genres = new string[] { "Action", "Adventure" } },
                new Movie { Id = "3", Title = "Life of Pi", Genres = new string[] { "Adventure", "Drama" } },
                new Movie { Id = "4", Title = "Mad Max: Fury Road", Genres = new string[] { "Adventure", "Science Fiction"} },
                new Movie { Id = "5", Title = "Moana", Genres = new string[] { "Fantasy", "Action" } },
                new Movie { Id = "6", Title = "Philadelphia", Genres = new string[] { "Drama" } }
            };

            // If the index 'movies' does not exist, Meilisearch creates it when you first add the documents.
            var task = await index.AddDocumentsAsync<Movie>(documents); // # => { "uid": 0 }
        }
    }
}
```

With the `uid`, you can check the status (`enqueued`, `canceled`, `processing`, `succeeded` or `failed`) of your documents addition using the [task](https://www.meilisearch.com/docs/reference/api/tasks).

#### Basic Search <!-- omit in toc -->

```c#
//Meilisearch is typo-tolerant:
SearchResult<Movie> movies = await index.SearchAsync<Movie>("philadalphia");
foreach(var prop in movies.Hits) {
    Console.WriteLine (prop.Title);
}
```

JSON Output:

```json
{
    "hits": [
        {
            "id": 6,
            "title": "Philadelphia",
        }
    ],
    "offset": 0,
    "limit": 20,
    "processingTimeMs": 10,
    "query": "philadalphia"
}
```

#### Custom Search <!-- omit in toc -->

All the supported options are described in the [search parameters](https://www.meilisearch.com/docs/reference/api/search#search-parameters) section of the documentation.

```c#
var movies = await index.SearchAsync<Movie>(
    "car",
    new SearchQuery
    {
        AttributesToHighlight = new string[] { "title" },
    }
);

foreach(var prop in movies.Hits) {
    Console.WriteLine (prop.Title);
}
```

JSON Output:

```json
{
    "hits": [
        {
            "id": 1,
            "title": "Carol",
            "_formatted": {
                "id": 1,
                "title": "<em>Car</em>ol"
            }
        }
    ],
    "offset": 0,
    "limit": 20,
    "processingTimeMs": 10,
    "query": "car"
}
```

#### Custom Search With Filters <!-- omit in toc -->

If you want to enable filtering, you must add your attributes to the `FilterableAttributes` index setting.

```c#
TaskInfo task = await index.UpdateFilterableAttributesAsync(
    new string[] { "id", "genres" }
);
```

You only need to perform this operation once.

Note that MeiliSearch will rebuild your index whenever you update `FilterableAttributes`. Depending on the size of your dataset, this might take time. You can track the process using the [update status](https://www.meilisearch.com/docs/reference/api/tasks#status).

Then, you can perform the search:

```c#
var movies = await index.SearchAsync<Movie>(
    "wonder",
    new SearchQuery
    {
        Filter = "id > 1 AND genres = Action",
    }
);
```

JSON Output:

```json
{
  "hits": [
    {
      "id": 2,
      "title": "Wonder Woman",
      "genres": ["Action","Adventure"]
    }
  ],
  "offset": 0,
  "limit": 20,
  "estimatedTotalHits": 1,
  "processingTimeMs": 0,
  "query": "wonder"
}
```

`Filter` also accepts the array form, where every item must match and a nested group matches when any of its expressions does:

```c#
Filter = new[] { "id > 1", "genres = Action" },
Filter = new Filter { "id > 1", { "genres = Action", "genres = Adventure" } },
```

#### Search with Limit and Offset

You can paginate search results by making queries combining both [offset](https://www.meilisearch.com/docs/reference/api/search#offset) and [limit](https://www.meilisearch.com/docs/reference/api/search#limit).

```c#
var results = await index.SearchAsync<T>(query, new SearchQuery()
{
    Limit = 5,
    Offset = 0
});

if (results is SearchResult<T> limitedResults)
{
    var estimatedTotalHits = limitedResults.EstimatedTotalHits;
}
```

#### Search with defined number of results per page

To get paginated results with page numbers, the [HitsPerPage](https://www.meilisearch.com/docs/reference/api/search#number-of-results-per-page) and [Page](https://www.meilisearch.com/docs/reference/api/search#page) properties must be defined.

```c#
var results = await index.SearchAsync<T>(query, new SearchQuery()
{
    HitsPerPage = pageSize,
    Page = pageNumber,
});

if (results is PaginatedSearchResult<T> paginatedResults)
{
    var totalHits = paginatedResults.TotalHits;
    var totalPages = paginatedResults.TotalPages;
}
```

#### Search with sort

To get results sorted by attributes and preferred sorting order, the [Sort](https://www.meilisearch.com/docs/reference/api/search#sort) property must be defined.

```c#
var results = await index.SearchAsync<T>(query, new SearchQuery()
{
    Sort = new List<string> { "genre:asc", "name:desc" }
});
```

## 🤖 Compatibility with Meilisearch

This package guarantees compatibility with [version v1.x of Meilisearch](https://github.com/meilisearch/meilisearch/releases/latest), but some features may not be present. Please check the [issues](https://github.com/meilisearch/meilisearch-dotnet/issues?q=is%3Aissue+is%3Aopen+label%3A%22good+first+issue%22+label%3Aenhancement) for more info.

## 🎬 Examples

### Indexes

#### Create an index <!-- omit in toc -->

```c#
var index = await client.CreateIndexAsync("movies");
```

#### Create an index and give the primary-key <!-- omit in toc -->

```c#
var index = await client.CreateIndexAsync("movies", "id");
```

#### List all an index <!-- omit in toc -->

```c#
var indexes = await client.GetAllIndexesAsync();
```

#### Get an Index object <!-- omit in toc -->

```c#
var index = await client.GetIndexAsync("movies");
```

### Documents

#### Add or Update Documents <!-- omit in toc -->

```c#
var task = await index.AddDocumentsAsync(new Movie[] { new Movie { Id = "1", Title = "Carol" } } );
var task = await index.UpdateDocumentsAsync(new Movie[] { new Movie { Id = "1", Title = "Carol" } } );
```

The returned `task` is a `TaskInfo` that can access to `Uid` to get the status of the task.

#### Get Documents <!-- omit in toc -->

```c#
var documents = await index.GetDocumentsAsync<Movie>(new DocumentsQuery { Limit = 1 });
```

#### Get Document by Id <!-- omit in toc -->

```c#
var document = await index.GetDocumentAsync<Movie>("10");
```

#### Delete documents <!-- omit in toc -->

```c#
var task = await index.DeleteOneDocumentAsync("11");
```

#### Delete in Batch <!-- omit in toc -->

```c#
var task = await index.DeleteDocumentsAsync(new [] {"12","13","14"});
```

#### Delete all documents <!-- omit in toc -->

```c#
var task = await indextoDelete.DeleteAllDocumentsAsync();
```

### Get Task information

#### Get one Task By Uid <!-- omit in toc -->

```c#
TaskInfo task = await index.GetTaskAsync(1);
// Or
TaskInfo task = await client.GetTaskAsync(1);
```

#### Get All Tasks <!-- omit in toc -->

```c#
var task = await index.GetTasksAsync();
// Or
var task = await client.GetTasksAsync();
```

### Search

#### Basic Search <!-- omit in toc -->

```c#
var movies = await this.index.SearchAsync<Movie>("prince");
```

#### Custom Search <!-- omit in toc -->

```c#
var movies = await this.index.SearchAsync<Movie>("prince", new SearchQuery { Limit = 100 });
```

## 🧰 Use a Custom HTTP Client

You can replace the default client used in this package by the one you want.

For example:

```c#
var _httpClient = ClientFactory.Instance.CreateClient<MeilisearchClient>();
var client = new MeilisearchClient(_httpClient);
```

Where `ClientFactory` is declared [like this](/tests/Meilisearch.Tests/ClientFactory.cs).

## 🗜️ Request Compression

The SDK supports automatic HTTP request compression to reduce bandwidth usage and improve performance when sending large document payloads. This is especially beneficial for document upload operations.

### Supported Algorithms

- **Gzip** (recommended) - Widely supported, good compression ratio, works with .NET Standard 2.0+
- **Deflate** - Alternative to Gzip (requires .NET 8+ for ZLibStream support)
- **Brotli** - Best compression ratio (requires .NET 8+)

> **Note:** The package ships .NET Standard 2.0, .NET 8 and .NET 10 builds. Gzip is available in all of them. Deflate and Brotli are included in the .NET 8 and .NET 10 builds, so applications targeting .NET 8 or later get them automatically. On .NET Standard 2.0, only Gzip is available.

### Basic Usage

Enable compression by passing `CompressionOptions` when creating the client:

```c#
using Meilisearch;

// Enable Gzip compression with default settings (1400 byte threshold)
var client = new MeilisearchClient(
    "https://ms-url-example.meilisearch.io",
    "YOUR_API_KEY",
    CompressionOptions.Gzip());

// All document operations automatically use compression
var index = client.Index("movies");
await index.AddDocumentsAsync(largeDocumentCollection);
```

### Custom Configuration

You can customize compression behavior:

```c#
var compressionOptions = new CompressionOptions
{
    Algorithm = CompressionAlgorithm.Gzip,
    MinimumSizeBytes = 1024,  // Only compress payloads >= 1KB
    EnableResponseDecompression = true  // Request compressed responses from server
};

var client = new MeilisearchClient(
    "https://ms-url-example.meilisearch.io",
    "YOUR_API_KEY",
    compressionOptions);
```

> **Note:** Request compression and `EnableResponseDecompression` apply only when using the URL constructor, which creates the `HttpClient` itself. Passing `CompressionOptions` to the custom `HttpClient` constructor stores the options and does not compress requests or decompress responses. With your own `HttpClient`, add a `MeilisearchMessageHandler` configured with those options to the handler pipeline, and set `HttpClientHandler.AutomaticDecompression` for response decompression.

### When to Use Compression

Compression is beneficial when:
- Sending large document collections (hundreds to thousands of documents)
- Working with documents containing large text fields
- Operating on limited bandwidth connections
- Performing batch operations with significant payload sizes

The default threshold of 1400 bytes ensures compression only applies when beneficial, avoiding unnecessary overhead for small payloads.

### Performance Notes

- Compression adds minimal CPU overhead (typically <5ms for MB-sized payloads)
- Network transfer time reduction often exceeds compression overhead
- Most effective with text-heavy documents (JSON, CSV, NDJSON)
- The 1400-byte default threshold aligns with TCP packet sizes for optimal performance

## ⚙️ Contributing

Any new contribution is more than welcome in this project!

If you want to know more about the development workflow or want to contribute, please visit our [contributing guidelines](/CONTRIBUTING.md) for detailed instructions!

<hr>

**Meilisearch** provides and maintains many **SDKs and Integration tools** like this one. We want to provide everyone with an **amazing search experience for any kind of project**. If you want to contribute, make suggestions, or just know what's going on right now, visit us in the [integration-guides](https://github.com/meilisearch/integration-guides) repository.
