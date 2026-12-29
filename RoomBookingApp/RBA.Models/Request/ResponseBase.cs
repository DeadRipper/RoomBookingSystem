using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace RBA.Models.Request
{
    public class ResponseBase
    {
        [JsonPropertyName("requestId")]
        public Guid RequestId { get; set; } = Guid.NewGuid();
    }
}