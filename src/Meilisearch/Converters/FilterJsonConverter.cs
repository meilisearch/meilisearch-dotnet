using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Meilisearch.Converters
{
    /// <summary>
    /// Reads and writes a <see cref="Filter"/> as a string or an array of strings and string arrays.
    /// </summary>
    internal sealed class FilterJsonConverter : JsonConverter<Filter>
    {
        public override Filter Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            return Filter.ReadFrom(ref reader);
        }

        public override void Write(Utf8JsonWriter writer, Filter value, JsonSerializerOptions options)
        {
            value.WriteTo(writer);
        }
    }
}
