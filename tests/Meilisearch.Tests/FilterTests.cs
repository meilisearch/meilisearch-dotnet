using System;
using System.Linq;
using System.Text.Json;

using Meilisearch.QueryParameters;

using Xunit;

namespace Meilisearch.Tests
{
    public class FilterTests
    {
        private static readonly JsonSerializerOptions RemoveNulls = Constants.JsonSerializerOptionsRemoveNulls;

        public static TheoryData<Filter, string> Shapes => new TheoryData<Filter, string>
        {
            { "genre = SF", "\"genre = SF\"" },
            { new[] { "genre = SF", "year = 2000" }, "[\"genre = SF\",\"year = 2000\"]" },
            { new[] { new[] { "genre = SF", "genre = Action" }, new[] { "year = 2000" } }, "[[\"genre = SF\",\"genre = Action\"],[\"year = 2000\"]]" },
            { new Filter { "year = 2000", { "genre = SF", "genre = Action" } }, "[\"year = 2000\",[\"genre = SF\",\"genre = Action\"]]" },
            { new Filter(), "[]" },
        };

        [Theory]
        [MemberData(nameof(Shapes))]
        public void WritesTheWireShape(Filter filter, string expected)
        {
            Assert.Equal($"{{\"filter\":{expected}}}", JsonSerializer.Serialize(new DeleteDocumentsQuery { Filter = filter }, RemoveNulls));
            Assert.Equal(expected, filter.ToString());
        }

        [Theory]
        [InlineData("\"genre = SF\"")]
        [InlineData("[\"genre = SF\"]")]
        [InlineData("[[\"genre = SF\"]]")]
        [InlineData("[\"year > 2000\",[\"genre = SF\",\"genre = Action\"],[]]")]
        [InlineData("[]")]
        public void RoundTripsEveryShape(string json)
        {
            var filter = JsonSerializer.Deserialize<Filter>(json, RemoveNulls);

            Assert.Equal(json, filter.ToString());
        }

        [Theory]
        [InlineData("42")]
        [InlineData("{\"genre\":\"SF\"}")]
        [InlineData("[42]")]
        [InlineData("[null]")]
        [InlineData("[[\"genre = SF\",42]]")]
        [InlineData("[[[\"genre = SF\"]]]")]
        public void RejectsShapesMeilisearchRejects(string json)
        {
            Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<Filter>(json, RemoveNulls));
        }

        [Fact]
        public void OmitsANullFilter()
        {
            Assert.Equal("{}", JsonSerializer.Serialize(new DeleteDocumentsQuery(), RemoveNulls));
        }

        [Fact]
        public void EnumeratesItemsAsGroups()
        {
            Filter expression = "genre = SF";
            var list = new Filter { "year > 2000", { "genre = SF", "genre = Action" } };

            Assert.Equal("genre = SF", expression.Expression);
            Assert.Equal(new[] { new[] { "genre = SF" } }, expression.Select(group => group.ToArray()));
            Assert.Null(list.Expression);
            Assert.Equal(new[] { new[] { "year > 2000" }, new[] { "genre = SF", "genre = Action" } }, list.Select(group => group.ToArray()));
        }

        [Fact]
        public void AddingToAnExpressionTurnsItIntoAList()
        {
            Filter filter = "genre = SF";
            filter.Add("year > 2000");

            Assert.Null(filter.Expression);
            Assert.Equal("[\"genre = SF\",\"year > 2000\"]", filter.ToString());
        }

        [Fact]
        public void GroupsAreCopiedWhenAdded()
        {
            var group = new[] { "genre = SF", "genre = Action" };
            var filter = new Filter { group };
            group[0] = "genre = Drama";

            Assert.Equal("[[\"genre = SF\",\"genre = Action\"]]", filter.ToString());
        }

        [Fact]
        public void RejectsNullArguments()
        {
            Assert.Throws<ArgumentNullException>(() => new Filter(null));
            Assert.Throws<ArgumentNullException>(() => new Filter().Add((string)null));
            Assert.Throws<ArgumentNullException>(() => new Filter().Add((string[])null));
            Assert.Throws<ArgumentException>(() => new Filter().Add("genre = SF", null));
            Assert.Null((Filter)(string)null);
            Assert.Null((Filter)(string[])null);
            Assert.Null((Filter)(string[][])null);
        }
    }
}
