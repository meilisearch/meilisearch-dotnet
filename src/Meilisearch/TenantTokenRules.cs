using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

using Meilisearch.Converters;

namespace Meilisearch
{
    /// <summary>
    /// Wrapper class used to map all the supported types to be used in
    /// the `searchRules` claim in the Tenant Tokens.
    /// </summary>
    public class TenantTokenRules
    {
        private readonly object _rules;

        /// <summary>
        /// Initializes a new instance of the <see cref="TenantTokenRules"/> class based on a rules json object.        
        /// </summary>
        /// <param name="rules">
        /// 
        /// example:
        /// 
        /// {'*': {"filter": 'tag = Tale'}}
        /// 
        /// </param>
        public TenantTokenRules(IReadOnlyDictionary<string, object> rules)
        {
            _rules = rules;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TenantTokenRules"/> class from rules keyed by index uid or pattern.
        /// A null value gives access to the matching indexes without restrictions.
        /// </summary>
        /// <param name="rules">The rules, for example <c>{ ["books"] = new TenantTokenIndexRules { Filter = "tag = Tale" } }</c>.</param>
        public TenantTokenRules(IReadOnlyDictionary<string, TenantTokenIndexRules> rules)
        {
            _rules = rules;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TenantTokenRules"/> class based on a rules string array.        
        /// </summary>
        /// <param name="rules">
        /// 
        /// example:
        /// 
        /// ['books']
        /// 
        /// </param>
        public TenantTokenRules(string[] rules)
        {
            _rules = rules;
        }

        /// <summary>
        /// Accessor method used to retrieve the searchRules claim.
        /// </summary>
        /// <returns>A object with the supported type representing the `searchRules`.</returns>
        public object ToClaim()
        {
            return _rules;
        }

        /// <summary>
        /// Serializes the rules to JSON without reflection over their runtime types.
        /// </summary>
        internal string ToJson()
        {
            using (var stream = new MemoryStream())
            {
                using (var writer = new Utf8JsonWriter(stream))
                {
                    WriteTo(writer);
                }

                return Encoding.UTF8.GetString(stream.GetBuffer(), 0, (int)stream.Length);
            }
        }

        private void WriteTo(Utf8JsonWriter writer)
        {
            if (!(_rules is IReadOnlyDictionary<string, TenantTokenIndexRules> indexRules))
            {
                UntypedJsonConverter.WriteValue(writer, _rules, null);
                return;
            }

            writer.WriteStartObject();
            foreach (var pair in indexRules)
            {
                writer.WritePropertyName(pair.Key);
                if (pair.Value == null)
                {
                    writer.WriteNullValue();
                    continue;
                }

                writer.WriteStartObject();
                if (pair.Value.Filter != null)
                {
                    writer.WritePropertyName("filter");
                    pair.Value.Filter.WriteTo(writer);
                }

                writer.WriteEndObject();
            }

            writer.WriteEndObject();
        }
    }

    /// <summary>
    /// Search rules a tenant token applies to the indexes matching one uid or pattern.
    /// </summary>
    public class TenantTokenIndexRules
    {
        /// <summary>
        /// Gets or sets the filter applied to every search on the matching indexes.
        /// </summary>
        public Filter Filter { get; set; }
    }
}
