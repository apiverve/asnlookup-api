using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.ASNLookup
{
    /// <summary>
    /// Query options for the ASN Lookup API
    /// </summary>
    public class ASNLookupQueryOptions
    {
        /// <summary>
        /// The ASN you want to get information about, such as AS15169, AS 15169, ASN15169 or 15169
        /// </summary>
        [JsonProperty("asn")]
        public string Asn { get; set; }
    }
}
