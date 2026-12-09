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
                    UntypedJsonConverter.WriteValue(writer, _rules, null);
                }

                return Encoding.UTF8.GetString(stream.GetBuffer(), 0, (int)stream.Length);
            }
        }
    }
}
