using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

using Meilisearch.Converters;

namespace Meilisearch
{
    /// <summary>
    /// A filter for search, documents and dynamic search rule requests. It is either a single expression,
    /// or a list of items that must all match, where each item is an expression or a group of expressions
    /// of which at least one must match.
    /// </summary>
    /// <example>
    /// <code>
    /// Filter = "genre = SF AND year > 2000";
    /// Filter = new[] { "genre = SF", "year > 2000" };
    /// Filter = new Filter { "year > 2000", { "genre = SF", "genre = Action" } };
    /// </code>
    /// </example>
    [JsonConverter(typeof(FilterJsonConverter))]
    public sealed class Filter : IEnumerable<IReadOnlyList<string>>
    {
        private static readonly JsonWriterOptions ReadableWriterOptions = new JsonWriterOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

        private readonly List<Item> _items = new List<Item>();
        private string _expression;

        /// <summary>
        /// Initializes an empty filter list. Add items with <see cref="Add(string)"/> and <see cref="Add(string[])"/>.
        /// </summary>
        public Filter()
        {
        }

        /// <summary>
        /// Initializes a filter made of a single expression.
        /// </summary>
        /// <param name="expression">The filter expression, for example <c>genre = SF AND year &gt; 2000</c>.</param>
        public Filter(string expression)
        {
            _expression = expression ?? throw new ArgumentNullException(nameof(expression));
        }

        /// <summary>
        /// Gets the expression when the filter is a single expression; otherwise null.
        /// </summary>
        public string Expression => _expression;

        /// <summary>
        /// Adds an expression that must match.
        /// </summary>
        /// <param name="expression">The filter expression.</param>
        public void Add(string expression)
        {
            if (expression == null)
            {
                throw new ArgumentNullException(nameof(expression));
            }

            MoveExpressionToItems();
            _items.Add(new Item(expression, null));
        }

        /// <summary>
        /// Adds a group of expressions of which at least one must match.
        /// </summary>
        /// <param name="anyOf">The expressions of the group.</param>
        public void Add(params string[] anyOf)
        {
            if (anyOf == null)
            {
                throw new ArgumentNullException(nameof(anyOf));
            }

            if (Array.IndexOf(anyOf, null) >= 0)
            {
                throw new ArgumentException("Filter expressions cannot be null.", nameof(anyOf));
            }

            AddGroup((string[])anyOf.Clone());
        }

        /// <summary>
        /// Converts a single expression to a filter.
        /// </summary>
        /// <param name="expression">The filter expression.</param>
        public static implicit operator Filter(string expression)
        {
            return expression == null ? null : new Filter(expression);
        }

        /// <summary>
        /// Converts expressions that must all match to a filter.
        /// </summary>
        /// <param name="allOf">The filter expressions.</param>
        public static implicit operator Filter(string[] allOf)
        {
            if (allOf == null)
            {
                return null;
            }

            var filter = new Filter();
            foreach (var expression in allOf)
            {
                filter.Add(expression);
            }

            return filter;
        }

        /// <summary>
        /// Converts groups that must all match, each needing at least one matching expression, to a filter.
        /// </summary>
        /// <param name="groups">The groups of filter expressions.</param>
        public static implicit operator Filter(string[][] groups)
        {
            if (groups == null)
            {
                return null;
            }

            var filter = new Filter();
            foreach (var group in groups)
            {
                filter.Add(group);
            }

            return filter;
        }

        /// <summary>
        /// Enumerates the items that must all match, each as the expressions of which at least one must match.
        /// A single expression is enumerated as one item.
        /// </summary>
        /// <returns>The items of the filter.</returns>
        public IEnumerator<IReadOnlyList<string>> GetEnumerator()
        {
            if (_expression != null)
            {
                yield return new[] { _expression };
                yield break;
            }

            foreach (var item in _items)
            {
                yield return item.Expression != null ? new[] { item.Expression } : Array.AsReadOnly(item.AnyOf);
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        /// <summary>
        /// Returns the JSON form of the filter without escaping characters such as <c>&gt;</c>, for display and logging.
        /// </summary>
        /// <returns>The filter as JSON.</returns>
        public override string ToString()
        {
            using (var stream = new MemoryStream())
            {
                using (var writer = new Utf8JsonWriter(stream, ReadableWriterOptions))
                {
                    WriteTo(writer);
                }

                return Encoding.UTF8.GetString(stream.GetBuffer(), 0, (int)stream.Length);
            }
        }

        internal void WriteTo(Utf8JsonWriter writer)
        {
            if (_expression != null)
            {
                writer.WriteStringValue(_expression);
                return;
            }

            writer.WriteStartArray();
            foreach (var item in _items)
            {
                if (item.Expression != null)
                {
                    writer.WriteStringValue(item.Expression);
                    continue;
                }

                writer.WriteStartArray();
                foreach (var expression in item.AnyOf)
                {
                    writer.WriteStringValue(expression);
                }

                writer.WriteEndArray();
            }

            writer.WriteEndArray();
        }

        internal static Filter ReadFrom(ref Utf8JsonReader reader)
        {
            if (reader.TokenType == JsonTokenType.String)
            {
                return new Filter(reader.GetString());
            }

            if (reader.TokenType != JsonTokenType.StartArray)
            {
                throw new JsonException($"Expected a string or an array for a filter but found {reader.TokenType}.");
            }

            var filter = new Filter();
            while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
            {
                if (reader.TokenType == JsonTokenType.String)
                {
                    filter.Add(reader.GetString());
                    continue;
                }

                if (reader.TokenType != JsonTokenType.StartArray)
                {
                    throw new JsonException($"Expected a string or an array in a filter but found {reader.TokenType}.");
                }

                var group = new List<string>();
                while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
                {
                    if (reader.TokenType != JsonTokenType.String)
                    {
                        throw new JsonException($"Expected a string in a filter group but found {reader.TokenType}.");
                    }

                    group.Add(reader.GetString());
                }

                filter.AddGroup(group.ToArray());
            }

            return filter;
        }

        private void AddGroup(string[] anyOf)
        {
            MoveExpressionToItems();
            _items.Add(new Item(null, anyOf));
        }

        private void MoveExpressionToItems()
        {
            if (_expression != null)
            {
                _items.Add(new Item(_expression, null));
                _expression = null;
            }
        }

        // An item is either a single expression (written as a string) or a group (written as an array).
        private readonly struct Item
        {
            public Item(string expression, string[] anyOf)
            {
                Expression = expression;
                AnyOf = anyOf;
            }

            public string Expression { get; }

            public string[] AnyOf { get; }
        }
    }
}
